package com.o0lp.automation;

import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.nio.file.Path;
import java.time.Duration;
import java.util.HashMap;
import java.util.Map;

/** How a program runs. See {@link Program#run(java.util.List, java.util.function.Consumer)}. */
public final class ProgramOptions {
    Duration timeout = Duration.ofMinutes(5);
    Path directory = Path.of("");
    final Map<String, String> variables = new HashMap<>();
    Path resultFile;
    Charset charset = StandardCharsets.UTF_8;
    int maxOutputCharacters = 1_000_000;

    ProgramOptions() {}

    /**
     * Sets the time after which the program is stopped.
     *
     * @param timeout five minutes by default
     * @return these options
     */
    public ProgramOptions timeout(Duration timeout) {
        if (timeout.isNegative() || timeout.isZero())
            throw new IllegalArgumentException("The timeout has to be more than 0, not %s.".formatted(timeout));
        this.timeout = timeout;
        return this;
    }

    /**
     * Sets the folder in which the program starts.
     *
     * @param directory the current one by default
     * @return these options
     */
    public ProgramOptions directory(Path directory) {
        this.directory = directory;
        return this;
    }

    /**
     * Sets an environment variable of the program.
     *
     * @param name the name
     * @param value the value, or null to take the variable away
     * @return these options
     */
    public ProgramOptions variable(String name, String value) {
        variables.put(name, value);
        return this;
    }

    /**
     * Says which JSON file the program writes. It is deleted first, so that the file of an earlier run is never read as
     * the result of this one.
     *
     * @param resultFile the file, from the folder of the program
     * @return these options
     */
    public ProgramOptions resultFile(Path resultFile) {
        this.resultFile = resultFile;
        return this;
    }

    /**
     * Sets how the program writes its output.
     *
     * @param charset UTF-8 by default
     * @return these options
     */
    public ProgramOptions charset(Charset charset) {
        this.charset = charset;
        return this;
    }

    /**
     * Sets how much of the output is kept. When a program writes more, that is its end.
     *
     * @param maxOutputCharacters a million by default
     * @return these options
     */
    public ProgramOptions maxOutputCharacters(int maxOutputCharacters) {
        if (maxOutputCharacters < 1) throw new IllegalArgumentException("Keep at least one character of the output.");
        this.maxOutputCharacters = maxOutputCharacters;
        return this;
    }
}
