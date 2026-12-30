package com.o0lp.automation;

import com.google.gson.Gson;
import com.google.gson.JsonParseException;
import com.google.gson.JsonSyntaxException;
import com.google.gson.reflect.TypeToken;
import java.io.IOException;
import java.io.UncheckedIOException;
import java.lang.reflect.Type;
import java.nio.file.Files;
import java.nio.file.Path;
import java.time.Duration;
import java.util.Map;
import java.util.OptionalInt;

/**
 * What happened when a program ran.
 *
 * @param exitCode the code with which it ended, or nothing when it was stopped at its time limit
 * @param output what it wrote
 * @param error what it wrote about errors
 * @param duration how long it ran
 * @param resultFile the file in {@link ProgramOptions#resultFile}, or null
 */
public record ProgramResult(OptionalInt exitCode, String output, String error, Duration duration, Path resultFile) {
    private static final Map<Integer, String> SIGNALS =
            Map.of(4, "SIGILL", 6, "SIGABRT", 7, "SIGBUS", 8, "SIGFPE", 9, "SIGKILL", 11, "SIGSEGV", 15, "SIGTERM");
    private static final int MAX_TAIL = 4000;

    /**
     * Whether the program was stopped at its time limit.
     *
     * @return true when it was
     */
    public boolean timedOut() {
        return exitCode.isEmpty();
    }

    /**
     * Whether the program finished in time with exit code 0.
     *
     * @return true when it did
     */
    public boolean succeeded() {
        return exitCode.equals(OptionalInt.of(0));
    }

    /**
     * Reads the JSON file that the program wrote.
     *
     * @return the names and values in it. Numbers are doubles.
     * @throws IllegalStateException when the file is missing or damaged
     */
    public Map<String, Object> readResultFile() {
        return read(new TypeToken<Map<String, Object>>() {}.getType());
    }

    /**
     * Reads the JSON file that the program wrote.
     *
     * @param <T> what the file has
     * @param type a class, which Gson fills
     * @return the object
     * @throws IllegalStateException when the file is missing or damaged
     */
    public <T> T readResultFile(Class<T> type) {
        return read(type);
    }

    private <T> T read(Type type) {
        if (resultFile == null)
            throw new IllegalStateException("Give resultFile in the options to read a result file.");
        if (!Files.exists(resultFile))
            throw new IllegalStateException(
                    "The program did not write its result file '%s' (%s).".formatted(resultFile, describe()));
        try {
            var text = Files.readString(resultFile);
            T value = new Gson().fromJson(text.startsWith("\uFEFF") ? text.substring(1) : text, type);
            if (value == null) throw new JsonSyntaxException("It is empty.");
            return value;
        } catch (JsonParseException error) {
            throw new IllegalStateException(
                    "The result file '%s' is not valid (%s): %s".formatted(resultFile, describe(), error), error);
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
    }

    /**
     * Turns the run into a result, which passes only when the program finished in time with code 0.
     *
     * @param suite the group of the result
     * @param name its name
     * @return the result
     */
    public TestResult toTestResult(String suite, String name) {
        if (succeeded()) return TestResult.passed(suite, name).withDuration(duration);
        return TestResult.failed(suite, name, "The program %s.".formatted(describe()))
                .withDuration(duration)
                .withDetails(outputTail());
    }

    String describe() {
        if (timedOut()) return "was stopped at its time limit after " + seconds();
        var code = exitCode.getAsInt();
        // Java adds 128 to the number of a signal, as shells do.
        var signal = Program.IS_WINDOWS ? null : SIGNALS.get(code - 128);
        return signal == null ? "exited with code " + code : "was ended by " + signal;
    }

    private String seconds() {
        return Texts.formatSeconds(duration).replace(".0 s", " s");
    }

    private String outputTail() {
        var text = (output.strip() + "\n" + error.strip()).strip();
        return text.length() <= MAX_TAIL ? text : "..." + text.substring(text.length() - MAX_TAIL);
    }
}
