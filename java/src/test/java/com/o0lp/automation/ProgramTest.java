package com.o0lp.automation;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertFalse;
import static org.junit.jupiter.api.Assertions.assertThrows;
import static org.junit.jupiter.api.Assertions.assertTrue;

import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.OptionalInt;
import java.util.concurrent.atomic.AtomicReference;
import org.junit.jupiter.api.Test;
import org.junit.jupiter.api.condition.DisabledOnOs;
import org.junit.jupiter.api.condition.OS;
import org.junit.jupiter.api.io.TempDir;

/** Runs small programs, which are in Sample. */
class ProgramTest {
    /** What the tests start. */
    static final class Sample {
        private Sample() {}

        public static void main(String[] args) throws Exception {
            switch (args[0]) {
                case "write" -> {
                    System.out.print("out " + System.getenv("NAME") + " " + System.getenv("PATH"));
                    System.err.print("err");
                    System.exit(Integer.parseInt(args[1]));
                }
                case "bytes" -> {
                    System.out.write("é".repeat(5).getBytes(StandardCharsets.ISO_8859_1));
                    System.out.flush();
                }
                case "result" -> Files.writeString(Path.of("numbers.json"), args[1]);
                case "parent" -> {
                    var child = new ProcessBuilder(command("sleep")).inheritIO().start();
                    Files.writeString(Path.of(args[1]), String.valueOf(child.pid()));
                    if (args.length < 3) child.waitFor();
                }
                default -> Thread.sleep(30_000);
            }
        }
    }

    @TempDir
    Path folder;

    private static List<String> command(String... args) {
        var command = new ArrayList<>(List.of(
                Path.of(System.getProperty("java.home"), "bin", "java").toString(),
                "-cp",
                System.getProperty("java.class.path"),
                Sample.class.getName()));
        command.addAll(List.of(args));
        return command;
    }

    @Test
    void keepsWhatAProgramWrites() throws Exception {
        var result = Program.run(
                command("write", "3"), it -> it.variable("NAME", "Ann").variable("PATH", null));
        assertEquals("out Ann null", result.output());
        assertTrue(result.error().endsWith("err"));
        assertEquals(OptionalInt.of(3), result.exitCode());
        assertFalse(result.succeeded() || result.timedOut());
        var test = result.toTestResult("Game", "Self-test");
        assertEquals("The program exited with code 3.", test.message());
        assertTrue(test.details().startsWith("out Ann null\n"));
        assertEquals(Outcome.FAILED, test.outcome());

        result = Program.run(
                command("bytes"), it -> it.charset(StandardCharsets.ISO_8859_1).maxOutputCharacters(2));
        assertEquals("éé", result.output());
        assertEquals(Outcome.PASSED, result.toTestResult("Game", "Self-test").outcome());
    }

    @Test
    void stopsAProgramAndWhatItStarted() throws Exception {
        var file = folder.resolve("pid");
        var result = Program.run(command("parent", file.toString()), it -> it.timeout(Duration.ofSeconds(3)));
        assertTrue(result.timedOut());
        assertTrue(result.describe().startsWith("was stopped at its time limit after 3"), result.describe());
        var child = Long.parseLong(Files.readString(file));
        for (var count = 0; count < 50 && isRunning(child); count++) Thread.sleep(20);
        assertFalse(isRunning(child));
    }

    /** A container can keep the entry of a process that has ended. */
    private static boolean isRunning(long process) {
        try {
            if (Files.readString(Path.of("/proc", String.valueOf(process), "stat"))
                    .contains(") Z ")) return false;
        } catch (IOException e) {
            // There is no entry on Windows and Mac, and on Linux it can go away while it is read.
        }
        return ProcessHandle.of(process).filter(ProcessHandle::isAlive).isPresent();
    }

    @Test
    void doesNotWaitForAProcessThatIsLeftBehind() throws Exception {
        var file = folder.resolve("pid");
        var result = Program.run(command("parent", file.toString(), "leave"), it -> {});
        assertTrue(result.succeeded());
        assertTrue(result.duration().compareTo(Duration.ofSeconds(20)) < 0);
        ProcessHandle.of(Long.parseLong(Files.readString(file))).ifPresent(ProcessHandle::destroyForcibly);
    }

    @Test
    @DisabledOnOs(OS.WINDOWS)
    void saysWhichSignalEndedAProgram() throws Exception {
        assertEquals(
                "was ended by SIGSEGV", Program.run("sh", "-c", "kill -SEGV $$").describe());
    }

    @Test
    void readsTheResultFile() throws Exception {
        var file = Files.writeString(folder.resolve("numbers.json"), "{\"old\": 1}");
        var result =
                Program.run(command("write", "0"), it -> it.directory(folder).resultFile(Path.of("numbers.json")));
        assertFalse(Files.exists(file));
        var error = assertThrows(IllegalStateException.class, result::readResultFile);
        assertTrue(error.getMessage().endsWith("numbers.json' (exited with code 0)."), error.getMessage());

        // The quotes would need another form on the command line of Windows.
        for (var text : List.of("{'Frame time': 12.5, 'Name': 'x'}", "\uFEFF{'Frame time': 12.5}")) {
            Files.writeString(file, text);
            var numbers = new ProgramResult(OptionalInt.of(0), "", "", Duration.ZERO, file).readResultFile();
            var results = Budget.check(
                    "Speed", List.of(Budget.atMost("Frame time", 16.6, "ms"), Budget.atLeast("Name", 1, "")), numbers);
            assertEquals(
                    "12.5 ms. The budget is at most 16.6 ms.", results.get(0).message());
            assertEquals(Outcome.PASSED, results.get(0).outcome());
            assertEquals(Outcome.FAILED, results.get(1).outcome());
        }
        for (var text : List.of("", "{oops", "[1]")) {
            Files.writeString(file, text);
            var broken = new ProgramResult(OptionalInt.of(0), "", "", Duration.ZERO, file);
            assertThrows(IllegalStateException.class, broken::readResultFile, text);
        }
        assertEquals(
                Map.of("a", 1.0),
                new ProgramResult(OptionalInt.of(0), "", "", Duration.ZERO, Files.writeString(file, "{\"a\": 1}"))
                        .readResultFile(Map.class));
    }

    @Test
    void stopsWithItsThread() throws Exception {
        var error = new AtomicReference<Throwable>();
        var thread = new Thread(() -> {
            try {
                Program.run(command("sleep"), it -> {});
            } catch (Throwable thrown) {
                error.set(thrown);
            }
        });
        thread.start();
        Thread.sleep(300);
        thread.interrupt();
        thread.join(5000);
        assertEquals(InterruptedException.class, error.get().getClass());
    }

    @Test
    void refusesWhatCanNotWork() {
        assertThrows(IOException.class, () -> Program.run("no-such-program"));
        assertThrows(IllegalArgumentException.class, () -> Program.run(List.of("x"), it -> it.timeout(Duration.ZERO)));
        assertThrows(IllegalArgumentException.class, () -> Program.run(List.of("x"), it -> it.maxOutputCharacters(0)));
        assertThrows(IllegalStateException.class, () -> CurrentTest.evidence("Pages", "/"));
        assertThrows(IllegalArgumentException.class, () -> new CoverageEvidence().add("Pages", " "));
    }

    @Test
    void refusesDamagedEvidence() throws IOException {
        Files.writeString(folder.resolve("a.evidence.json"), "{\"Test\": \"x\"}");
        assertThrows(IllegalStateException.class, () -> CoverageEvidence.readPassed(folder, List.of()));
        CoverageEvidence.clear(folder);
        assertEquals(List.of(), CoverageEvidence.readPassed(folder, List.of()).names("Pages"));
        assertEquals(
                List.of(),
                CoverageEvidence.readPassed(folder.resolve("none"), List.of()).names("Pages"));
    }
}
