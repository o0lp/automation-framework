# Running programs and reporting test results

Some parts of a test setup sit outside a single test: starting a desktop program, checking measured numbers against limits, running a slow suite, and merging everything into one report. Softly.Automation has them for each language.

<!-- only:csharp -->

They are in the package `Softly.Automation.Execution`, which has no dependencies and works with any test framework.

It targets .NET 8, 9, 10, and 11. It does not target .NET Standard, so it cannot be loaded inside Unity. Run it beside the program under test instead, and have that program write a JSON or NUnit result file.

<!-- end -->

<!-- only:python -->

They are in `softly_automation`, which `pip install softly-automation` installs.

<!-- end -->

<!-- only:typescript -->

They are in `@o0lp/softly-automation`, for Vitest, Jest, Playwright and `node:test`. Save the examples as `.mjs` files, or as `.ts` files with a `package.json` that has `"type": "module"`.

<!-- end -->

<!-- only:java -->

They are in the package `com.o0lp.automation`, which comes with [the dependency](getting-started.md). `TestRunner` also needs `org.junit.platform:junit-platform-launcher` in your tests, in the version of your JUnit, and for TestNG `org.junit.support:testng-engine`.

<!-- end -->

## One command for everything

This runs a test suite and a program with a self-test, checks its numbers, and then exits with 0 or 1. In C#, it is the whole of a console project, which also reads a Unity result file. In Python it is a file `checks.py`, in TypeScript `checks.mjs`, and in Java a class next to your tests, which [starts with Maven](#reports):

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

```python
import sys

from softly_automation import Budget, TestReport, check_budgets, run_program, run_pytest, write_report

results = run_pytest(["tests"], "test-results", processes=4, retries=1, timeout=1200)

game = run_program(["builds/game", "--self-test", "numbers.json"], timeout=600, result_file="numbers.json")
results.append(game.to_test_result("Game", "Self-test"))
if game.succeeded:
    budgets = [Budget("Frame time", 16.6, "ms"), Budget("Frames per second", 60, is_minimum=True)]
    results += check_budgets("Speed", budgets, game.read_result_file())

report = TestReport("Game checks", results)
write_report(report, "test-results/report")
sys.exit(report.exit_code)
```

```typescript
import { checkBudgets, runProgram, runTests, TestReport, writeReport } from "@o0lp/softly-automation";

const results = await runTests("vitest", "test-results", { retries: 1, timeout: 20 * 60_000 });

const game = await runProgram(["builds/game", "--self-test", "numbers.json"], {
    timeout: 10 * 60_000,
    resultFile: "numbers.json",
});
results.push(game.toTestResult("Game", "Self-test"));
if (game.succeeded) {
    const budgets = [
        { name: "Frame time", limit: 16.6, unit: "ms" },
        { name: "Frames per second", limit: 60, isMinimum: true },
    ];
    results.push(...checkBudgets("Speed", budgets, game.readResultFile()));
}

const report = new TestReport("Game checks", results);
writeReport(report, "test-results/report");
process.exitCode = report.exitCode;
```

```java
// src/test/java/shop/Checks.java
package shop;

import com.o0lp.automation.Budget;
import com.o0lp.automation.Program;
import com.o0lp.automation.TestReport;
import com.o0lp.automation.TestRunner;
import java.nio.file.Path;
import java.time.Duration;
import java.util.ArrayList;
import java.util.List;

public class Checks {
    public static void main(String[] args) throws Exception {
        var results = new ArrayList<>(TestRunner.run(
                Path.of("target/results"), it -> it.retries(1).timeout(Duration.ofMinutes(20))));

        var game = Program.run(
                List.of("builds/game", "--self-test", "numbers.json"),
                it -> it.timeout(Duration.ofMinutes(10)).resultFile(Path.of("numbers.json")));
        results.add(game.toTestResult("Game", "Self-test"));
        if (game.succeeded()) {
            var budgets = List.of(
                    Budget.atMost("Frame time", 16.6, "ms"), Budget.atLeast("Frames per second", 60, ""));
            results.addAll(Budget.check("Speed", budgets, game.readResultFile()));
        }

        var report = new TestReport("Game checks", results);
        report.write(Path.of("target/report"));
        System.exit(report.exitCode());
    }
}
```

## Programs

<!-- only:csharp -->

`ProcessRunner.RunAsync` returns the exit code, both output streams, and the duration. A failing exit code or a timeout is a result, not an exception. A program that cannot be started is an exception.

- At the time limit, only the process that was started and the processes it started are stopped. Other copies of the same program keep running.
- Standard input is closed, so a program that waits for input does not hang.
- `ResultFile` is deleted before the program starts. A file left by an earlier run is never read as the result of this one. A relative path is resolved against `WorkingDirectory`, and `ProcessResult.ResultFile` holds the full path.
- Output is read as UTF-8. On Windows, a console program that does not choose an encoding usually writes in an older code page, which garbles accented letters; set `OutputEncoding` for such a program.
- Each stream keeps its last `MaxOutputCharacters` characters.

<!-- end -->

<!-- only:python -->

`run_program` returns the exit code, the output, and the duration in seconds. A failing exit code or a timeout is a result, not an exception. A program that cannot be started is an exception.

- At the time limit, only the process that was started and the processes it started are stopped.
- Standard input is closed, so a program that waits for input does not hang.
- `result_file` is deleted before the program starts. A file left by an earlier run is never read as the result of this one. A relative path is resolved against `cwd`.
- Output is read as UTF-8. Set `encoding` for a program that writes in another one, and `max_output_characters` to keep more or less of it.

<!-- end -->

<!-- only:typescript -->

`runProgram` returns the exit code, the output, and the duration in milliseconds. A failing exit code or a timeout is a result, not an exception. A program that cannot be started is an exception.

- At the time limit, only the process that was started and the processes it started are stopped.
- Standard input is closed, so a program that waits for input does not hang.
- `resultFile` is deleted before the program starts. A file left by an earlier run is never read as the result of this one. A relative path is resolved against `cwd`.
- Output is read as UTF-8. Set `encoding` for a program that writes in another one, and `maxOutputCharacters` to keep more or less of it.
- On Windows, it can't start a `.cmd` file such as `npx`. Start the program itself, for example `["node", "app.js"]`.

<!-- end -->

<!-- only:java -->

`Program.run` returns the exit code, the output, and the duration. A failing exit code or a timeout is a result, not an exception. A program that cannot be started is an exception.

- At the time limit, only the process that was started and the processes it started are stopped.
- Standard input is closed, so a program that waits for input does not hang.
- `resultFile` is deleted before the program starts. A file left by an earlier run is never read as the result of this one. A relative path is resolved against `directory`.
- Output is read as UTF-8. Set `charset` for a program that writes in another one, and `maxOutputCharacters` to keep more or less of it.

<!-- end -->

## Budgets

`Budget.Check` (`check_budgets` in Python, `checkBudgets` in TypeScript, `Budget.check` in Java) returns one result per budget. A budget with no measurement fails, and so does a measurement that is not a number. Decide what to measure (a median, a 95th percentile) in the program itself.

## Splitting and retries

<!-- only:csharp -->

`DotNetTestRunner` takes a **built** test assembly for a project that runs on VSTest. It is tested with NUnit, MSTest, and xUnit. It lists the tests, deals them out to `Processes` processes that run at the same time, and accounts for every test it listed.

- Tests in different processes overlap even if the test framework would not run them in parallel, so they must not share files or ports. One-time setup runs once in each process.
- With `Retries`, only tests that reported a failure run again, in one process. A test that then passes is `Flaky`: it keeps its first failure message, and the report lists it. It does not fail the report unless you set `FailOnFlaky`.
- A test process that crashes or reaches its time limit is always a failure, and a retry cannot clear it. The tests that never reported a result are listed as failed.
- To choose tests, use `Select` with their fully qualified names. A `RunSettingsPath` file must not hold a `TestCaseFilter`.
- NUnit skips explicit tests unless a process has nothing else to run. Select only explicit tests to run them.
- Each run gets its own folder in the results directory, with the TRX files and console output. Old folders are not deleted.

<!-- end -->

<!-- only:python -->

`run_pytest` lists the tests, deals them out to `processes` processes that run at the same time, and accounts for every test it listed.

- Tests in different processes overlap, so they must not share files or ports. Session fixtures run once in each process.
- With `retries`, only tests that reported a failure run again, in one process. A test that then passes is flaky: it keeps its first failure message, and the report lists it. It does not fail the report unless you set `fail_on_flaky=True` in `TestReport`.
- A test process that crashes or reaches its time limit is always a failure, and a retry cannot clear it. The tests that never reported a result are listed as failed.
- To choose tests, use `select` with their pytest names, such as `lambda test: "cart" in test`. `arguments` go to pytest, such as `["-m", "smoke"]`.
- Each run gets its own folder in the results directory. Old folders are not deleted.

<!-- end -->

<!-- only:typescript -->

`runTests` starts `"vitest"`, `"jest"`, `"playwright"` or `"node:test"`, and accounts for every test that it finds. Call it more than once to have several of them in one report.

- These test runners split the work across processes themselves, so there is no option for that here. Use theirs in `args`, such as `["--maxWorkers=4"]`.
- With `retries`, only tests that reported a failure run again. A test that then passes is flaky: it keeps its first failure message, and the report lists it. It does not fail the report unless you pass `{ failOnFlaky: true }` to `TestReport`.
- A test process that crashes or reaches its time limit is always a failure, and a retry cannot clear it. The tests that were found and have no result are listed as failed. Jest and `node:test` only tell which tests a file has when it ends, so with those a crash is one failure for the whole run.
- What goes wrong outside of a test is a failure too, such as a file that can't be loaded.
- To choose tests, use `files`, or an option of the test runner in `args`, such as `["--project=firefox"]`.
- Each run gets its own folder in the results directory. Old folders are not deleted.

<!-- end -->

<!-- only:java -->

`TestRunner.run` starts the tests of your project in a Java process of their own, and accounts for every test that it finds. It runs JUnit and TestNG.

- To run tests at the same time, use the settings of JUnit, such as `parameter("junit.jupiter.execution.parallel.enabled", "true")`. It doesn't read the settings of Surefire or of Gradle's `test` task.
- With `retries`, only tests that reported a failure run again. A test that then passes is flaky: it keeps its first failure message, and the report lists it. It does not fail the report unless you make it with `new TestReport(title, results, true)`.
- A test process that crashes, reaches its time limit or is ended by `System.exit` is always a failure, and a retry cannot clear it. The tests that were found and have no result are listed as failed.
- What goes wrong outside of a test is a failure too, such as a `@BeforeAll` that throws.
- To choose tests, use `packages("shop.cart")`, `classes(CartTest.class)` or `tags("smoke")`.
- Each run gets its own folder in the results directory. Old folders are not deleted.

<!-- end -->

## Coverage of what should be tested

A test can pass while a page, a control, or an address has no test at all. With `CoverageEvidence`, each test notes what it did, and that is saved when it ends. In C#, this needs version 0.6.0 or later. After the run, compare the notes of the passing tests with everything that should be tested:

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

```python
from softly_automation import (
    EVIDENCE_DIRECTORY,
    CoverageEvidence,
    TestReport,
    coverage_to_results,
    run_pytest,
)

CoverageEvidence.clear("test-results/evidence")
results = run_pytest(["tests"], "test-results", env={EVIDENCE_DIRECTORY: "test-results/evidence"})
done = CoverageEvidence.read_passed("test-results/evidence", results)
results += coverage_to_results(done.check("Pages", ["/", "/cart", "/checkout"]))
report = TestReport("Shop checks", results)
```

```typescript
import { CoverageEvidence, coverageToResults, EVIDENCE_DIRECTORY, runTests, TestReport } from "@o0lp/softly-automation";

CoverageEvidence.clear("test-results/evidence");
const env = { [EVIDENCE_DIRECTORY]: "test-results/evidence" };
const results = await runTests("playwright", "test-results", { env });
const done = CoverageEvidence.readPassed("test-results/evidence", results);
results.push(...coverageToResults(done.check("Pages", ["/", "/cart", "/checkout"])));
const report = new TestReport("Shop checks", results);
```

```java
import com.o0lp.automation.*;

var folder = Path.of("target/evidence").toAbsolutePath();
CoverageEvidence.clear(folder);
var results = new ArrayList<>(TestRunner.run(
        Path.of("target/results"), it -> it.variable(CoverageEvidence.DIRECTORY, folder.toString())));
var done = CoverageEvidence.readPassed(folder, results);
results.addAll(CoverageItem.toResults(done.check("Pages", List.of("/", "/cart", "/checkout"))));
var report = new TestReport("Shop checks", results);
```

- Only a test that passed counts, also when it passed on a retry. When several cases share a name, all of them must pass.
- What has no passing test becomes a failed result, so it shows in the report and in the exit code.

<!-- only:csharp -->

- In a test, call `Add("Pages", "/cart")` when it did something, and `Save` with the fully qualified name of the test in the cleanup. In NUnit, that name is `TestContext.CurrentContext.Test.FullName`.
- `CoverageItem.ToMarkdown` makes a table of the coverage.
- When the variable is not set, `Save` does nothing, so the same tests run in an editor.

[Set up a test pipeline from scratch](test-pipeline.md#6-find-what-has-no-test) has the test side of this example.

<!-- end -->

<!-- only:python -->

The test side is ready to use. The `evidence` fixture saves what a test notes, and `attach` puts a file in the report, next to the result of the test:

```python
def test_cart(page, attach, evidence):
    page.screenshot(path="cart.png")
    attach("cart.png")  # In the report, next to the result of this test.
    evidence.add("Pages", "/cart")
```

`coverage_to_markdown` makes a table of the coverage.

<!-- end -->

<!-- only:typescript -->

The test side is ready to use. `evidence` saves what a test notes, and `attach` puts a file in the report, next to the result of the test:

```typescript
import { attach, evidence } from "@o0lp/softly-automation";
import { test } from "@o0lp/softly-automation/playwright";

test("the cart opens", async ({ page }) => {
    await page.goto("/cart");
    await page.screenshot({ path: "cart.png" });
    attach("cart.png"); // In the report, next to the result of this test.
    evidence.add("Pages", "/cart");
});
```

`coverageToMarkdown` makes a table of the coverage.

<!-- end -->

<!-- only:java -->

The test side is ready to use. `evidence` saves what a test notes, and `attach` puts a file in the report, next to the result of the test:

```java
import static com.o0lp.automation.CurrentTest.attach;
import static com.o0lp.automation.CurrentTest.evidence;

@Test
void theCartOpens() {
    page.navigate("/cart");
    page.screenshot(new Page.ScreenshotOptions().setPath(Path.of("target/cart.png")));
    attach(Path.of("target/cart.png")); // In the report, next to the result of this test.
    evidence("Pages", "/cart");
}
```

`CoverageItem.toMarkdown` makes a table of the coverage.

<!-- end -->

## Reports

`ReportWriter.Write` (`write_report` in Python, `writeReport` in TypeScript, `report.write` in Java) creates `summary.md`, `junit.xml`, and an `attachments` folder. The exit code of the `TestReport` is 1 when something failed and also when no test ran at all.

Each failed or flaky result in `summary.md` is a bug report in a block of its own, which GitHub shows with a copy button. If the test wrote a [bug report](bug-reports.md), it is that one. Otherwise the report has the message, the stack trace, the pipeline, and the names of the attachments. Only a report from Softly has its secrets masked.

<!-- only:csharp -->

`TestCaseResult.BugReport` holds the report of the test, and you can set your own for a result that you make yourself. This needs version 0.8.0 or later.

`TestResultFiles` reads TRX files and NUnit 3 XML files, including the Unity Test Framework's `-testResults` output. A run that failed outside a test, such as in a one-time teardown or an xUnit fixture cleanup, adds a failure of its own.

<!-- end -->

On GitHub Actions, show the summary on the page of the job, and keep the report and its attachments.

<!-- only:csharp -->

This example runs the console project from [One command for everything](#one-command-for-everything), in `tests/Checks`. [Set up a test pipeline from scratch](test-pipeline.md) goes through a complete pipeline step by step.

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

<!-- end -->

<!-- only:python -->

```yaml
- run: pip install -r requirements.txt
- run: python checks.py
- run: cat test-results/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
  shell: bash
- uses: actions/upload-artifact@v7
  if: always()
  with:
    name: test-report
    path: test-results/report
```

<!-- end -->

<!-- only:typescript -->

```yaml
- run: npm ci
- run: node checks.mjs
- run: cat test-results/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
  shell: bash
- uses: actions/upload-artifact@v7
  if: always()
  with:
    name: test-report
    path: test-results/report
```

<!-- end -->

<!-- only:java -->

```yaml
- run: mvn -B test-compile exec:java -Dexec.mainClass=shop.Checks -Dexec.classpathScope=test
- run: cat target/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
  shell: bash
- uses: actions/upload-artifact@v7
  if: always()
  with:
    name: test-report
    path: target/report
```

<!-- end -->
