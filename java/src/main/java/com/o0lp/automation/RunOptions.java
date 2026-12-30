package com.o0lp.automation;

import java.nio.file.Path;
import java.time.Duration;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Which tests run, and how. See {@link TestRunner#run(Path, java.util.function.Consumer)}. */
public final class RunOptions {
    final List<String> packages = new ArrayList<>();
    final List<String> classes = new ArrayList<>();
    final List<String> tags = new ArrayList<>();
    final Map<String, String> parameters = new HashMap<>();
    final Map<String, String> variables = new HashMap<>();
    final List<String> javaArguments = new ArrayList<>();
    int retries;
    Duration timeout = Duration.ofMinutes(30);
    Path directory = Path.of("");

    RunOptions() {}

    /**
     * Runs the tests of packages, and of the packages in them. Without packages and classes, all tests of the project
     * run.
     *
     * @param packages such as {@code shop.cart}
     * @return these options
     */
    public RunOptions packages(String... packages) {
        this.packages.addAll(List.of(packages));
        return this;
    }

    /**
     * Runs the tests of classes.
     *
     * @param classes the classes
     * @return these options
     */
    public RunOptions classes(Class<?>... classes) {
        for (var type : classes) this.classes.add(type.getName());
        return this;
    }

    /**
     * Runs only tests with one of these tags.
     *
     * @param tags names, or expressions of JUnit such as {@code smoke & !slow}
     * @return these options
     */
    public RunOptions tags(String... tags) {
        this.tags.addAll(List.of(tags));
        return this;
    }

    /**
     * Sets how often a failed test runs again.
     *
     * @param retries 0 by default
     * @return these options
     */
    public RunOptions retries(int retries) {
        if (retries < 0) throw new IllegalArgumentException("The number of retries can't be negative.");
        this.retries = retries;
        return this;
    }

    /**
     * Sets the time after which the test process is stopped.
     *
     * @param timeout 30 minutes by default, for each run
     * @return these options
     */
    public RunOptions timeout(Duration timeout) {
        if (timeout.isNegative() || timeout.isZero())
            throw new IllegalArgumentException("The timeout has to be more than 0, not %s.".formatted(timeout));
        this.timeout = timeout;
        return this;
    }

    /**
     * Sets a parameter of JUnit, in place of the one in {@code junit-platform.properties}.
     *
     * @param name such as {@code junit.jupiter.execution.parallel.enabled}
     * @param value the value
     * @return these options
     */
    public RunOptions parameter(String name, String value) {
        parameters.put(name, value);
        return this;
    }

    /**
     * Sets an environment variable of the test process.
     *
     * @param name the name
     * @param value the value, or null to take the variable away
     * @return these options
     */
    public RunOptions variable(String name, String value) {
        variables.put(name, value);
        return this;
    }

    /**
     * Adds options for the Java that runs the tests.
     *
     * @param arguments such as {@code -Xmx2g} or {@code -Dsite=staging}
     * @return these options
     */
    public RunOptions javaArguments(String... arguments) {
        javaArguments.addAll(List.of(arguments));
        return this;
    }

    /**
     * Sets the folder in which the test process starts.
     *
     * @param directory the current one by default
     * @return these options
     */
    public RunOptions directory(Path directory) {
        this.directory = directory;
        return this;
    }
}
