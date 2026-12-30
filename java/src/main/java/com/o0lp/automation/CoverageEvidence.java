package com.o0lp.automation;

import com.google.gson.Gson;
import com.google.gson.JsonParseException;
import com.google.gson.annotations.SerializedName;
import java.io.IOException;
import java.io.UncheckedIOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Collection;
import java.util.HexFormat;
import java.util.List;
import java.util.Map;
import java.util.SortedSet;
import java.util.TreeMap;
import java.util.TreeSet;
import java.util.stream.Collectors;

/**
 * What a test did, such as the pages it opened. Threads of the test can share it.
 *
 * <p>In a test, {@link CurrentTest#evidence} keeps one for each test and saves it at the end. The program that ran the
 * tests then compares what the passing tests did with everything that should be tested.
 */
public final class CoverageEvidence {
    /** The environment variable that tells the tests where to save their evidence. */
    public static final String DIRECTORY = "SOFTLY_EVIDENCE_DIRECTORY";

    private static final String EXTENSION = ".evidence.json";
    private static final Gson GSON = new Gson();

    /** The names are the ones of the other languages, whose tests can be a part of the same run. */
    private record Saved(
            @SerializedName("Test") String test,
            @SerializedName("Facts") Map<String, List<String>> facts) {}

    private final Map<String, SortedSet<String>> facts = new TreeMap<>();

    /** Starts with nothing. */
    public CoverageEvidence() {}

    /**
     * Notes one thing that the test did. Noting it again changes nothing.
     *
     * @param kind such as {@code Pages}
     * @param name such as {@code /checkout}
     */
    public synchronized void add(String kind, String name) {
        if (kind.isBlank() || name.isBlank())
            throw new IllegalArgumentException("Give the kind of thing and its name.");
        facts.computeIfAbsent(kind, it -> new TreeSet<>()).add(name);
    }

    /**
     * Whether something was noted.
     *
     * @param kind the kind of thing
     * @param name which one
     * @return true when it was
     */
    public synchronized boolean has(String kind, String name) {
        return facts.containsKey(kind) && facts.get(kind).contains(name);
    }

    /**
     * Everything of one kind that was noted.
     *
     * @param kind the kind of thing
     * @return the names in alphabetical order
     */
    public synchronized List<String> names(String kind) {
        return facts.containsKey(kind) ? List.copyOf(facts.get(kind)) : List.of();
    }

    /**
     * Compares the things that should be tested with what was noted.
     *
     * @param kind the kind of thing
     * @param names everything of this kind that should be tested
     * @return an item for each name
     */
    public List<CoverageItem> check(String kind, Collection<String> names) {
        return names.stream()
                .distinct()
                .map(it -> new CoverageItem(kind, it, has(kind, it)))
                .toList();
    }

    /**
     * Saves what was noted, for a test framework of your own.
     *
     * <p>Call it when a test ends, also when it failed: {@link #readPassed} leaves it out then. When a test runs again,
     * its new file replaces the old one.
     *
     * @param testId the id of the test, as in {@link TestResult#id()}
     * @param directory the folder
     */
    public synchronized void save(String testId, Path directory) {
        try {
            Files.createDirectories(directory);
            // The name of a test can be too long for a file name, or hold characters that a file name can't.
            var hash = MessageDigest.getInstance("SHA-256").digest(testId.getBytes(StandardCharsets.UTF_8));
            var file = HexFormat.of().formatHex(hash).substring(0, 32) + EXTENSION;
            Map<String, List<String>> saved = new TreeMap<>();
            facts.forEach((kind, names) -> saved.put(kind, List.copyOf(names)));
            Files.writeString(directory.resolve(file), GSON.toJson(new Saved(testId, saved)));
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        } catch (NoSuchAlgorithmException error) {
            throw new IllegalStateException(error); // Every Java has it.
        }
    }

    /**
     * Creates the folder and removes evidence of earlier runs from it. Other files in it are kept.
     *
     * @param directory the folder
     */
    public static void clear(Path directory) {
        try {
            Files.createDirectories(directory);
            for (var file : list(directory)) Files.delete(file);
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
    }

    /**
     * Adds up the evidence of the tests that passed. A test without a result proves nothing.
     *
     * @param directory the folder
     * @param results the results of the same tests
     * @return the evidence of all of them
     */
    public static CoverageEvidence readPassed(Path directory, List<TestResult> results) {
        var cases = results.stream().collect(Collectors.groupingBy(TestResult::id));
        var evidence = new CoverageEvidence();
        try {
            for (var file : list(directory)) {
                var saved = read(file);
                var same = saved.test.isEmpty() ? List.<TestResult>of() : cases.getOrDefault(saved.test, List.of());
                var hasPassed =
                        same.stream().allMatch(it -> it.outcome() == Outcome.PASSED || it.outcome() == Outcome.FLAKY);
                if (!same.isEmpty() && hasPassed)
                    saved.facts.forEach((kind, names) -> names.forEach(it -> evidence.add(kind, it)));
            }
        } catch (IOException error) {
            throw new UncheckedIOException(error);
        }
        return evidence;
    }

    private static List<Path> list(Path directory) throws IOException {
        if (!Files.isDirectory(directory)) return List.of();
        try (var files = Files.list(directory)) {
            return files.filter(it -> it.toString().endsWith(EXTENSION))
                    .sorted()
                    .toList();
        }
    }

    private static Saved read(Path file) throws IOException {
        try {
            var saved = GSON.fromJson(Files.readString(file), Saved.class);
            if (saved != null && saved.test != null && saved.facts != null) return saved;
        } catch (JsonParseException error) {
            throw new IllegalStateException("The evidence file '%s' is not valid.".formatted(file), error);
        }
        throw new IllegalStateException("The evidence file '%s' is not valid.".formatted(file));
    }
}
