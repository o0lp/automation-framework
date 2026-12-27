using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Softly.Automation.Execution;

/// <summary>
/// What a test really did, such as the pages it opened. Each test notes this and saves it to a file. The program that ran the
/// tests then reads the files of the tests that passed, and compares them with everything that should be tested.
/// </summary>
/// <remarks>An instance can be used from several threads.</remarks>
public sealed class CoverageEvidence
{
    /// <summary>The environment variable that tells the tests where to save their evidence.</summary>
    public const string DirectoryVariable = "SOFTLY_EVIDENCE_DIRECTORY";

    private const string FilePattern = "*.evidence.json";

    private readonly ConcurrentDictionary<(string Kind, string Name), bool> _facts = new();

    /// <summary>Notes one thing that the test did. Noting it again changes nothing.</summary>
    /// <param name="kind">The kind of thing, such as <c>Pages</c>.</param>
    /// <param name="name">Which one, such as <c>/checkout</c>.</param>
    public void Add(string kind, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _facts[(kind, name)] = true;
    }

    /// <summary>Whether this was noted.</summary>
    /// <param name="kind">The kind of thing.</param>
    /// <param name="name">Which one.</param>
    /// <returns><see langword="true"/> when it was noted.</returns>
    public bool Contains(string kind, string name) => _facts.ContainsKey((kind, name));

    /// <summary>Everything of one kind that was noted.</summary>
    /// <param name="kind">The kind of thing.</param>
    /// <returns>The names, in alphabetical order.</returns>
    public IReadOnlyList<string> Names(string kind) =>
        [.. _facts.Keys.Where(fact => fact.Kind == kind).Select(fact => fact.Name).Order(StringComparer.Ordinal)];

    /// <summary>Compares the things that should be tested with what was noted.</summary>
    /// <param name="kind">The kind of thing.</param>
    /// <param name="names">Everything of this kind that should be tested.</param>
    /// <returns>One item for each name.</returns>
    public IReadOnlyList<CoverageItem> Check(string kind, IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);
        return [.. names.Distinct().Select(name => new CoverageItem(kind, name, Contains(kind, name)))];
    }

    /// <summary>Saves what was noted. Call this when a test ends, also when it failed: <see cref="ReadPassed"/> leaves it out then.</summary>
    /// <param name="testId">The fully qualified name of the test, as in <see cref="TestCaseResult.Id"/>. For NUnit, this is <c>TestContext.CurrentContext.Test.FullName</c>.</param>
    /// <param name="caseName">What sets this case apart when several cases share a name, as the cases of a data-driven MSTest or xUnit test do.</param>
    /// <param name="directory">The folder to save to, or <see langword="null"/> for the one in <see cref="DirectoryVariable"/>. Without either, nothing is saved.</param>
    /// <remarks>When a test runs again, its new file replaces the old one.</remarks>
    public void Save(string testId, string? caseName = null, string? directory = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(testId);
        directory ??= Environment.GetEnvironmentVariable(DirectoryVariable);
        if (string.IsNullOrWhiteSpace(directory))
        {
            return;
        }

        Directory.CreateDirectory(directory);
        // A test name can be too long for a file name, or hold characters that a file name can't.
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{testId}\n{caseName}")))[..32];
        var facts = _facts.Keys.GroupBy(fact => fact.Kind).ToDictionary(group => group.Key, group => group.Select(fact => fact.Name).Order(StringComparer.Ordinal).ToArray());
        File.WriteAllText(Path.Combine(directory, FilePattern.Replace("*", hash, StringComparison.Ordinal)), JsonSerializer.Serialize(new SavedEvidence(testId, facts)));
    }

    /// <summary>Creates the folder if needed and removes evidence of earlier runs from it. Call this before the tests start.</summary>
    /// <param name="directory">The folder. Other files in it are kept.</param>
    public static void Clear(string directory)
    {
        Directory.CreateDirectory(directory);
        foreach (var file in Directory.EnumerateFiles(directory, FilePattern).ToList())
        {
            File.Delete(file);
        }
    }

    /// <summary>Adds up the evidence of the tests that passed. A test that failed, was skipped or has no result proves nothing.</summary>
    /// <param name="directory">The folder that the tests saved to.</param>
    /// <param name="results">The results of the same run. When several share a name, all of them must have passed.</param>
    /// <returns>Everything that the passing tests noted.</returns>
    /// <exception cref="InvalidDataException">A file in the folder is not valid.</exception>
    public static CoverageEvidence ReadPassed(string directory, IEnumerable<TestCaseResult> results)
    {
        ArgumentNullException.ThrowIfNull(results);
        var passed = results.Where(result => result.Id is not null).GroupBy(result => result.Id!)
            .Where(cases => cases.All(result => result.Outcome is TestOutcome.Passed or TestOutcome.Flaky))
            .Select(cases => cases.Key).ToHashSet();
        var all = new CoverageEvidence();
        foreach (var file in Directory.EnumerateFiles(directory, FilePattern))
        {
            var saved = Read(file);
            if (passed.Contains(saved.Test))
            {
                foreach (var (kind, names) in saved.Facts)
                {
                    foreach (var name in names)
                    {
                        all.Add(kind, name);
                    }
                }
            }
        }

        return all;
    }

    private static SavedEvidence Read(string file)
    {
        try
        {
            return JsonSerializer.Deserialize<SavedEvidence>(File.ReadAllText(file)) is { Test: not null, Facts: not null } saved
                ? saved
                : throw new InvalidDataException($"The evidence file '{file}' is not complete.");
        } catch (JsonException exception)
        {
            throw new InvalidDataException($"The evidence file '{file}' is not valid: {exception.Message}", exception);
        }
    }

    private sealed record SavedEvidence(string Test, Dictionary<string, string[]> Facts);
}
