using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Softly.Automation.Execution;

/// <summary>Reads result files that test runners write.</summary>
public static partial class TestResultFiles
{
    /// <summary>Reads a TRX file, as written by <c>dotnet test --logger trx</c>.</summary>
    /// <remarks>If the run itself failed, for example because the test process crashed, a failed result is added for it.</remarks>
    /// <param name="path">The file to read.</param>
    /// <returns>The results in the file.</returns>
    /// <exception cref="InvalidDataException">The file is not a TRX file.</exception>
    public static IReadOnlyList<TestCaseResult> ReadTrx(string path)
    {
        var root = Load(path, "TestRun");
        var ns = root.Name.Namespace;
        var methods = root.Descendants(ns + "UnitTest")
            .Where(test => test.Element(ns + "TestMethod") is not null)
            .ToDictionary(test => Text(test, "id"), test => test.Element(ns + "TestMethod")!);
        var deployment = root.Element(ns + "TestSettings")?.Element(ns + "Deployment")?.Attribute("runDeploymentRoot")?.Value ?? "";
        var attachmentRoot = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!, deployment, "In");

        var results = new List<TestCaseResult>();
        foreach (var element in root.Element(ns + "Results")?.Elements(ns + "UnitTestResult") ?? [])
        {
            // A test with data rows holds a result for each row. The rows are listed, and the parent only if it alone failed.
            var rows = element.Element(ns + "InnerResults")?.Elements(ns + "UnitTestResult").Select(Read).ToList() ?? [];
            results.AddRange(rows);
            var own = Read(element);
            if (rows.Count == 0 || (own.Outcome == TestOutcome.Failed && rows.TrueForAll(row => row.Outcome != TestOutcome.Failed)))
            {
                results.Add(own);
            }
        }

        // The xUnit adapter also logs each failed test as an error of the run. Those tests already have a result.
        var failedNames = root.Descendants(ns + "UnitTestResult")
            .Where(element => Text(element, "outcome") == "Failed")
            .Select(element => Text(element, "testName"))
            .ToHashSet();
        var summary = root.Element(ns + "ResultSummary");
        var errors = (summary?.Descendants(ns + "RunInfo") ?? [])
            .Where(info => Text(info, "outcome") == "Error")
            .Select(info => info.Element(ns + "Text")?.Value.Trim() ?? "")
            .Where(text => !(XUnitFailureLine().Match(text) is { Success: true } line && failedNames.Contains(line.Groups["name"].Value)))
            .ToList();
        var summaryFailed = Text(summary, "outcome") is not ("Completed" or "Passed")
            && !results.Exists(result => result.Outcome == TestOutcome.Failed);
        if (errors.Count > 0 || summaryFailed)
        {
            results.Add(RunFailed(path, errors.Count > 0 ? string.Join('\n', errors) : null));
        }

        return results;

        TestCaseResult Read(XElement element)
        {
            var name = Text(element, "testName");
            methods.TryGetValue(Text(element, "testId"), out var method);
            var suite = Text(method, "className");
            var error = element.Element(ns + "Output")?.Element(ns + "ErrorInfo");
            var folder = Path.Combine(attachmentRoot, Text(element, "relativeResultsDirectory"));
            var message = error?.Element(ns + "Message")?.Value;
            return new(suite, WithoutPrefix(name, suite), Text(element, "outcome") switch
            {
                "Passed" => TestOutcome.Passed,
                "NotExecuted" or "Inconclusive" => TestOutcome.Skipped,
                _ => TestOutcome.Failed,
            })
            {
                Id = method is null ? null : $"{suite}.{Text(method, "name")}",
                Duration = TimeSpan.TryParse(Text(element, "duration"), CultureInfo.InvariantCulture, out var time) ? time : default,
                Message = message,
                Details = error?.Element(ns + "StackTrace")?.Value,
                BugReport = Text(element, "outcome") == "Passed" ? null : BugReports.Find(message) ?? BugReports.Find(element.Element(ns + "Output")?.Value),
                Attachments = [.. element.Descendants(ns + "ResultFile").Select(file => Path.GetFullPath(Path.Combine(folder, Text(file, "path"))))],
            };
        }
    }

    /// <summary>Reads an NUnit 3 XML file, as written by the NUnit console and by the Unity Test Framework's <c>-testResults</c>.</summary>
    /// <remarks>If the run failed outside a test, for example in a one-time teardown, a failed result is added for it.</remarks>
    /// <param name="path">The file to read.</param>
    /// <returns>The results in the file.</returns>
    /// <exception cref="InvalidDataException">The file is not an NUnit 3 result file.</exception>
    public static IReadOnlyList<TestCaseResult> ReadNUnitXml(string path)
    {
        var root = Load(path, "test-run");
        var folder = Path.GetDirectoryName(Path.GetFullPath(path))!;
        var results = root.Descendants("test-case").Select(element =>
        {
            var suite = Text(element, "classname");
            var problem = element.Element("failure") ?? element.Element("reason");
            return new TestCaseResult(suite, Text(element, "name"), Text(element, "result") switch
            {
                "Passed" or "Warning" => TestOutcome.Passed,
                "Skipped" or "Inconclusive" => TestOutcome.Skipped,
                _ => TestOutcome.Failed,
            })
            {
                Id = Text(element, "fullname"),
                Duration = double.TryParse(Text(element, "duration"), NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds)
                    ? TimeSpan.FromSeconds(seconds)
                    : default,
                Message = problem?.Element("message")?.Value.Trim(),
                Details = problem?.Element("stack-trace")?.Value.Trim(),
                BugReport = Text(element, "result") == "Passed" ? null : BugReports.Find(problem?.Element("message")?.Value) ?? BugReports.Find(element.Element("output")?.Value),
                Attachments = [.. element.Descendants("filePath").Select(file => Path.GetFullPath(file.Value.Trim(), folder))],
            };
        }).ToList();

        if (Text(root, "result").StartsWith("Failed", StringComparison.Ordinal)
            && !results.Exists(result => result.Outcome == TestOutcome.Failed))
        {
            var messages = root.Descendants("test-suite").Select(suite => suite.Element("failure")?.Element("message")?.Value.Trim());
            var text = string.Join('\n', messages.Where(message => !string.IsNullOrEmpty(message)).Distinct());
            results.Add(RunFailed(path, text.Length > 0 ? text : null));
        }

        return results;
    }

    private static TestCaseResult RunFailed(string path, string? message) => new("Test run", Path.GetFileName(path), TestOutcome.Failed)
    {
        Message = message ?? "The run failed although no test in it did.",
    };

    private static XElement Load(string path, string rootName)
    {
        try
        {
            var root = XDocument.Load(path).Root!;
            return root.Name.LocalName == rootName
                ? root
                : throw new InvalidDataException($"'{path}' starts with <{root.Name.LocalName}>, not <{rootName}>.");
        } catch (System.Xml.XmlException exception)
        {
            throw new InvalidDataException($"'{path}' is not valid XML. The run may have stopped while writing it. {exception.Message}", exception);
        }
    }

    private static string Text(XElement? element, string attribute) => element?.Attribute(attribute)?.Value ?? "";

    private static string WithoutPrefix(string name, string suite) =>
        suite.Length > 0 && name.StartsWith(suite + ".", StringComparison.Ordinal) ? name[(suite.Length + 1)..] : name;

    [GeneratedRegex(@"^\[xUnit\.net [\d:.]+\]\s+(?<name>.+) \[FAIL\]$", RegexOptions.Singleline)]
    private static partial Regex XUnitFailureLine();
}
