package com.o0lp.automation;

import java.io.IOException;
import java.io.InputStream;
import java.io.InputStreamReader;
import java.nio.charset.Charset;
import java.nio.file.Files;
import java.time.Duration;
import java.util.List;
import java.util.OptionalInt;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;
import java.util.concurrent.TimeUnit;
import java.util.function.Consumer;

/** Starts programs, waits for them with a time limit, and keeps what they write. */
public final class Program {
    static final boolean IS_WINDOWS = System.getProperty("os.name").startsWith("Windows");

    private static final long OUTPUT_GRACE = 2000;
    private static final long LOOK_AGAIN = 200;

    private Program() {}

    /**
     * Runs a program for up to five minutes.
     *
     * @param command the program and its arguments
     * @return what happened
     * @throws IOException when the program can't be started
     * @throws InterruptedException when this thread is interrupted. The program is stopped then.
     */
    public static ProgramResult run(String... command) throws IOException, InterruptedException {
        return run(List.of(command), it -> {});
    }

    /**
     * Runs a program until it exits or reaches its time limit.
     *
     * <p>A failed or stopped program is a result, not an exception. At the time limit, the program and the processes that
     * it started are stopped, and no other copy of it.
     *
     * @param command the program and its arguments
     * @param change sets the options, such as {@code it -> it.timeout(Duration.ofMinutes(10))}
     * @return what happened
     * @throws IOException when the program can't be started
     * @throws InterruptedException when this thread is interrupted. The program is stopped then.
     */
    public static ProgramResult run(List<String> command, Consumer<ProgramOptions> change)
            throws IOException, InterruptedException {
        var options = new ProgramOptions();
        change.accept(options);
        var directory = options.directory.toAbsolutePath();
        var resultFile = options.resultFile == null ? null : directory.resolve(options.resultFile);
        if (resultFile != null) {
            Files.createDirectories(resultFile.getParent());
            Files.deleteIfExists(resultFile);
        }
        var builder = new ProcessBuilder(command).directory(directory.toFile());
        options.variables.forEach((name, value) -> {
            if (value == null) builder.environment().remove(name);
            else builder.environment().put(name, value);
        });
        var start = System.nanoTime();
        var process = builder.start();
        var tree = new ProcessTree(process);
        // Also when somebody stops this program with Ctrl+C.
        var hook = new Thread(tree::stop);
        Runtime.getRuntime().addShutdownHook(hook);
        try {
            process.getOutputStream().close();
            var output = new Tail(process.getInputStream(), options.charset, options.maxOutputCharacters);
            var error = new Tail(process.getErrorStream(), options.charset, options.maxOutputCharacters);
            var hasEnded = tree.waitFor(options.timeout);
            var duration = Duration.ofNanos(System.nanoTime() - start);
            if (!hasEnded) tree.stop();
            var exitCode = hasEnded ? OptionalInt.of(process.exitValue()) : OptionalInt.empty();
            // A process that the program left behind can hold the output open for ever, so don't wait for its end.
            var limit = System.nanoTime() + TimeUnit.MILLISECONDS.toNanos(OUTPUT_GRACE);
            return new ProgramResult(exitCode, output.end(limit), error.end(limit), duration, resultFile);
        } catch (InterruptedException | IOException | RuntimeException error) {
            tree.stop();
            throw error;
        } finally {
            try {
                Runtime.getRuntime().removeShutdownHook(hook);
            } catch (IllegalStateException error) {
                // This program is stopping, and the hook does its work.
            }
        }
    }

    /** A program and what it started. */
    private static final class ProcessTree {
        private final Process process;
        /** A process whose parent has ended belongs to nobody, so it has to be known before that. */
        private final Set<ProcessHandle> children = ConcurrentHashMap.newKeySet();

        ProcessTree(Process process) {
            this.process = process;
        }

        boolean waitFor(Duration timeout) throws InterruptedException {
            var start = System.nanoTime();
            while (true) {
                process.descendants().forEach(children::add);
                var left = timeout.minusNanos(System.nanoTime() - start);
                if (left.isNegative()) return !process.isAlive();
                var wait =
                        left.compareTo(Duration.ofMillis(LOOK_AGAIN)) < 0 ? left.toNanos() + 1 : LOOK_AGAIN * 1_000_000;
                if (process.waitFor(wait, TimeUnit.NANOSECONDS)) return true;
            }
        }

        void stop() {
            process.descendants().forEach(children::add);
            process.destroyForcibly();
            children.forEach(it -> {
                // What it started since.
                it.descendants().forEach(ProcessHandle::destroyForcibly);
                it.destroyForcibly();
            });
        }
    }

    /** Keeps the end of a stream. */
    private static final class Tail {
        private final StringBuilder text = new StringBuilder();
        private final int limit;
        private final Thread thread;

        Tail(InputStream stream, Charset charset, int limit) {
            this.limit = limit;
            thread = new Thread(() -> read(stream, charset), "output of a program");
            thread.setDaemon(true);
            thread.start();
        }

        private void read(InputStream stream, Charset charset) {
            try (var reader = new InputStreamReader(stream, charset)) {
                var buffer = new char[8192];
                for (var count = reader.read(buffer); count >= 0; count = reader.read(buffer)) add(buffer, count);
            } catch (IOException error) {
                // The rest is lost, and the exit code still says how it ended.
            }
        }

        private synchronized void add(char[] buffer, int count) {
            text.append(buffer, 0, count);
            // Not each time, because that moves the whole text.
            if (text.length() > 2L * limit + buffer.length) text.delete(0, text.length() - limit);
        }

        String end(long limitTime) throws InterruptedException {
            var left = TimeUnit.NANOSECONDS.toMillis(limitTime - System.nanoTime());
            thread.join(Math.max(1, left));
            synchronized (this) {
                return text.substring(Math.max(0, text.length() - limit));
            }
        }
    }
}
