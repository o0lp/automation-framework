using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace Softly.Automation.Execution;

/// <summary>Runs a built .NET test assembly, optionally split across processes, and runs failed tests again.</summary>
public static class DotNetTestRunner
{
    /// <summary>Runs the tests and returns one result for each.</summary>
    /// <remarks>
    /// Works with test projects that run on VSTest, whichever test framework they use. Only tests that reported a failure
    /// run again. A process that crashes or reaches its time limit is a failure that a retry cannot clear.
    /// </remarks>
    /// <param name="request">The tests to run.</param>
    /// <param name="cancellationToken">Stops the run and its processes.</param>
    /// <returns>The merged results.</returns>
    /// <exception cref="ArgumentException">The run settings file holds a test case filter.</exception>
    /// <exception cref="FileNotFoundException">The test assembly or the run settings file does not exist.</exception>
    /// <exception cref="InvalidOperationException">The tests in the assembly could not be listed.</exception>
    public static async Task<IReadOnlyList<TestCaseResult>> RunAsync(DotNetTestRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfLessThan(request.Processes, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(request.Retries);
        var assembly = Path.GetFullPath(request.AssemblyPath);
        if (!File.Exists(assembly))
        {
            throw new FileNotFoundException("Build the test project first. The test assembly does not exist.", assembly);
        }

        // Checked before listing, because a filter in the file could leave no tests to report the problem for.
        _ = CreateSettings(request.RunSettingsPath, []);

        var root = Path.Combine(
            Path.GetFullPath(request.ResultsDirectory),
            $"{Path.GetFileNameWithoutExtension(assembly)}-{DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture)}-{Guid.NewGuid().ToString("N")[..6]}");
        Directory.CreateDirectory(root);

        var tests = await ListAsync(request, assembly, root, cancellationToken).ConfigureAwait(false);
        var groups = Split(tests, request.Processes);
        var runs = await Task.WhenAll(groups.Select((group, index) =>
            RunGroupAsync(request, assembly, group, Path.Combine(root, $"process-{index + 1}"), cancellationToken))).ConfigureAwait(false);
        var results = runs.SelectMany(run => run).ToList();

        for (var retry = 1; retry <= request.Retries; retry++)
        {
            var failed = results.Where(result => result is { Outcome: TestOutcome.Failed, Id: not null, Attempts: > 0 })
                .Select(result => result.Id!).Distinct().ToList();
            if (failed.Count == 0)
            {
                break;
            }

            var again = await RunGroupAsync(request, assembly, failed, Path.Combine(root, $"retry-{retry}"), cancellationToken).ConfigureAwait(false);
            results = MergeRetry(results, again);
        }

        return results;
    }

    /// <summary>Deals items out in turn, so that slow neighbours land in different groups. No group is empty.</summary>
    internal static List<List<string>> Split(IReadOnlyList<string> items, int count) =>
        [.. items.Select((item, index) => (item, index)).GroupBy(pair => pair.index % count, pair => pair.item).Select(group => group.ToList())];

    internal static List<TestCaseResult> MergeRetry(IReadOnlyList<TestCaseResult> results, IReadOnlyList<TestCaseResult> again)
    {
        var reruns = again.Where(result => result.Attempts > 0).ToLookup(result => (result.Id, result.Name));
        var merged = results.Select(result =>
        {
            if (result is not { Outcome: TestOutcome.Failed, Id: not null, Attempts: > 0 } || !reruns.Contains((result.Id, result.Name)))
            {
                return result;
            }

            // Tests can share a name. The failed one is only cleared when every rerun with its name passed.
            var recovered = reruns[(result.Id, result.Name)].All(rerun => rerun.Outcome == TestOutcome.Passed);
            return result with { Outcome = recovered ? TestOutcome.Flaky : TestOutcome.Failed, Attempts = result.Attempts + 1 };
        }).ToList();

        // Keep failures of the retry process itself, such as a crash.
        merged.AddRange(again.Where(result => result is { Outcome: TestOutcome.Failed, Id: null }));
        return merged;
    }

    private static async Task<List<string>> ListAsync(
        DotNetTestRequest request, string assembly, string root, CancellationToken cancellationToken)
    {
        var list = Path.Combine(root, "tests.txt");
        var arguments = new List<string> { "vstest", assembly, "--ListFullyQualifiedTests", $"--ListTestsTargetPath:{list}" };
        if (request.RunSettingsPath is not null)
        {
            arguments.Add($"--Settings:{Path.GetFullPath(request.RunSettingsPath)}");
        }

        var result = await RunDotNetAsync(request, arguments, cancellationToken).ConfigureAwait(false);
        if (!result.Succeeded || !File.Exists(list))
        {
            throw new InvalidOperationException($"Listing the tests in '{assembly}' failed: dotnet {result.Describe()}.\n{result.OutputTail()}");
        }

        var names = await File.ReadAllLinesAsync(list, cancellationToken).ConfigureAwait(false);
        return [.. names.Where(name => name.Length > 0).Distinct().Where(request.Select ?? (_ => true))];
    }

    private static async Task<List<TestCaseResult>> RunGroupAsync(
        DotNetTestRequest request, string assembly, List<string> tests, string folder, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(folder);
        var settings = Path.Combine(folder, "selected.runsettings");
        CreateSettings(request.RunSettingsPath, tests).Save(settings);
        var trx = Path.Combine(folder, "results.trx");
        var run = await RunDotNetAsync(
            request,
            ["vstest", assembly, $"--Settings:{settings}", "--logger:trx;LogFileName=results.trx", $"--ResultsDirectory:{folder}"],
            cancellationToken).ConfigureAwait(false);
        await File.WriteAllTextAsync(Path.Combine(folder, "output.txt"), run.Output + run.Error, cancellationToken).ConfigureAwait(false);

        var results = new List<TestCaseResult>();
        string? unreadable = null;
        if (File.Exists(trx))
        {
            try
            {
                results.AddRange(TestResultFiles.ReadTrx(trx));
            } catch (InvalidDataException exception)
            {
                unreadable = exception.Message;
            }
        }

        var suite = Path.GetFileNameWithoutExtension(assembly);
        var broken = unreadable is not null || (!run.Succeeded && !results.Exists(result => result.Outcome == TestOutcome.Failed));
        if (broken)
        {
            var failure = run.ToTestResult(suite, Path.GetFileName(folder));
            results.Add(failure with
            {
                Outcome = TestOutcome.Failed,
                Message = unreadable ?? $"The test process {run.Describe()}.",
                Attachments = [Path.Combine(folder, "output.txt")],
            });
        }

        // Every listed test must be accounted for. After a clean run the only ones missing are those that the test
        // framework chose not to run, such as NUnit's explicit tests.
        broken |= results.Exists(result => result is { Outcome: TestOutcome.Failed, Id: null });
        var reported = results.Select(result => result.Id).ToHashSet();
        results.AddRange(tests.Where(test => !reported.Contains(test)).Select(test => new TestCaseResult(suite, test, broken ? TestOutcome.Failed : TestOutcome.Skipped)
        {
            Id = test,
            Attempts = 0,
            Message = broken ? "No result, because the test process stopped early." : "The test framework did not run this test.",
        }));
        return results;
    }

    private static XDocument CreateSettings(string? source, List<string> tests)
    {
        var document = source is null ? new XDocument(new XElement("RunSettings")) : XDocument.Load(source);
        var configuration = document.Root!.Element("RunConfiguration");
        if (configuration is null)
        {
            document.Root.AddFirst(configuration = new XElement("RunConfiguration"));
        }

        if (configuration.Element("TestCaseFilter") is not null)
        {
            throw new ArgumentException($"'{source}' holds a TestCaseFilter. Use {nameof(DotNetTestRequest)}.{nameof(DotNetTestRequest.Select)} instead.");
        }

        configuration.Add(new XElement("TestCaseFilter", string.Join('|', tests.Select(test => "FullyQualifiedName=" + EscapeFilter(test)))));
        return document;
    }

    internal static string EscapeFilter(string value)
    {
        var text = new StringBuilder(value.Length);
        foreach (var character in value)
        {
            if (@"\()&|=!~".Contains(character, StringComparison.Ordinal))
            {
                text.Append('\\');
            }

            text.Append(character);
        }

        return text.ToString();
    }

    private static Task<ProcessResult> RunDotNetAsync(DotNetTestRequest request, List<string> arguments, CancellationToken cancellationToken) =>
        ProcessRunner.RunAsync(
            new ProcessRequest(System.Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") is { Length: > 0 } host ? host : "dotnet")
            {
                Arguments = arguments,
                Timeout = request.Timeout,
                Environment = request.Environment,
            },
            cancellationToken);
}
