# Running programs and reporting test results

`Softly.Automation.Execution` holds the parts of a test setup that sit outside a single test: starting a desktop program, checking measured numbers against limits, running a slow suite in several processes, and merging everything into one report. It has no dependencies and works with any test framework.

It targets .NET 8, 9, 10, and 11. It does not target .NET Standard, so it cannot be loaded inside Unity. Run it beside the program under test instead, and have that program write a JSON or NUnit result file.

## One command for everything

This is the whole of a console project that runs a test suite, a program with a self-test, and a Unity result file, and then exits with 0 or 1:

```csharp
using Softly.Automation.Execution;

var results = new List<TestCaseResult>();

results.AddRange(await DotNetTestRunner.RunAsync(new("tests/bin/Release/net8.0/Game.Tests.dll", "TestResults")
{
    Processes = 4,
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(20),
}));

var run = await ProcessRunner.RunAsync(new("Builds/Game.exe")
{
    Arguments = ["-batchmode", "-selfTest", "TestResults/self-test.json"],
    Timeout = TimeSpan.FromMinutes(10),
    ResultFile = "TestResults/self-test.json",
});
results.Add(run.ToTestResult("Game", "Self-test"));
if (run.Succeeded)
{
    var measured = run.ReadResultFile<Dictionary<string, double>>();
    results.AddRange(Budget.Check("Speed",
        [new("Frame time", 16.6, "ms"), new("Memory", 1500, "MB"), new("Frames per second", 60) { IsMinimum = true }],
        measured));
}

results.AddRange(TestResultFiles.ReadNUnitXml("TestResults/playmode.xml"));

var report = new TestReport("Game checks", results);
ReportWriter.Write(report, "TestResults/report");
return report.ExitCode;
```

## Programs

`ProcessRunner.RunAsync` returns the exit code, both output streams, and the duration. A failing exit code or a timeout is a result, not an exception. A program that cannot be started is an exception.

- At the time limit, only the process that was started and the processes it started are stopped. Other copies of the same program keep running.
- Standard input is closed, so a program that waits for input does not hang.
- `ResultFile` is deleted before the program starts. A file left by an earlier run is never read as the result of this one. A relative path is resolved against `WorkingDirectory`, and `ProcessResult.ResultFile` holds the full path.
- Output is read as UTF-8. On Windows, a console program that does not choose an encoding usually writes in an older code page, which garbles accented letters; set `OutputEncoding` for such a program.
- Each stream keeps its last `MaxOutputCharacters` characters.

## Budgets

`Budget.Check` returns one result per budget. A budget with no measurement fails, and so does a measurement that is not a number. Decide what to measure (a median, a 95th percentile) in the program itself.

## Splitting and retries

`DotNetTestRunner` takes a **built** test assembly for a project that runs on VSTest. It is tested with NUnit, MSTest, and xUnit. It lists the tests, deals them out to `Processes` processes that run at the same time, and accounts for every test it listed.

- Tests in different processes overlap even if the test framework would not run them in parallel, so they must not share files or ports. One-time setup runs once in each process.
- With `Retries`, only tests that reported a failure run again, in one process. A test that then passes is `Flaky`: it keeps its first failure message, and the report lists it. It does not fail the report unless you set `FailOnFlaky`.
- A test process that crashes or reaches its time limit is always a failure, and a retry cannot clear it. The tests that never reported a result are listed as failed.
- To choose tests, use `Select` with their fully qualified names. A `RunSettingsPath` file must not hold a `TestCaseFilter`.
- NUnit skips explicit tests unless a process has nothing else to run. Select only explicit tests to run them.
- Each run gets its own folder in the results directory, with the TRX files and console output. Old folders are not deleted.

## Coverage of what should be tested

This part needs version 0.6.0 or later.

A test can pass while a page, a control, or an address has no test at all. With `CoverageEvidence`, each test notes what it did and saves that when it ends. After the run, compare the notes of the passing tests with everything that should be tested:

```csharp
var evidence = Path.GetFullPath("TestResults/evidence");
CoverageEvidence.Clear(evidence);
var results = await DotNetTestRunner.RunAsync(new("tests/bin/Release/net8.0/Shop.Tests.dll", "TestResults")
{
    Environment = new Dictionary<string, string?> { [CoverageEvidence.DirectoryVariable] = evidence },
});

var coverage = CoverageEvidence.ReadPassed(evidence, results).Check("Pages", ["/", "/cart", "/checkout"]);
var report = new TestReport("Shop checks", [.. results, .. CoverageItem.ToTestResults(coverage)]);
```

- In a test, call `Add("Pages", "/cart")` when it did something, and `Save` with the fully qualified name of the test in the cleanup. In NUnit, that name is `TestContext.CurrentContext.Test.FullName`.
- Only a test that passed counts, also when it passed on a retry. When several cases share a name, all of them must pass.
- What has no passing test becomes a failed result, so it shows in the report and in the exit code. `CoverageItem.ToMarkdown` makes a table of it.
- When the variable is not set, `Save` does nothing, so the same tests run in an editor.

[Set up a test pipeline from scratch](test-pipeline.md#6-find-what-has-no-test) has the test side of this example.

## Reports

`ReportWriter.Write` creates `summary.md`, `junit.xml`, and an `attachments` folder. `TestReport.ExitCode` is 1 when something failed and also when no test ran at all.

Each failed or flaky result in `summary.md` is a bug report in a block of its own, which GitHub shows with a copy button. If the test wrote a [bug report](bug-reports.md), it is that one. Otherwise the report has the message, the stack trace, the pipeline, and the names of the attachments. Only a report from Softly has its secrets masked. `TestCaseResult.BugReport` holds the report of the test, and you can set your own for a result that you make yourself. This needs version 0.8.0 or later.

`TestResultFiles` reads TRX files and NUnit 3 XML files, including the Unity Test Framework's `-testResults` output. A run that failed outside a test, such as in a one-time teardown or an xUnit fixture cleanup, adds a failure of its own.

[Set up a test pipeline from scratch](test-pipeline.md) goes through a complete pipeline step by step. In short: on GitHub Actions, run the console project from [One command for everything](#one-command-for-everything), show the summary on the job page, and keep the report and its attachments. This example assumes that the project is in `tests/Checks`:

```yaml
- run: dotnet build -c Release
- run: dotnet run --project tests/Checks -c Release --no-build
- run: cat TestResults/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
  shell: bash
- uses: actions/upload-artifact@v7
  if: always()
  with:
    name: test-report
    path: TestResults/report
```
