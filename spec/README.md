# What every language must do

Softly.Automation exists for more than one language. These files are the same for all of them, and the tests of each language run them, so a change that is missing somewhere fails a check.

| File | Cases |
|---|---|
| [`reports.json`](reports.json) | Results, and the exit code, summary and JUnit file of their report. An element is `[name, attributes, text or children]`. |
| [`retries.json`](retries.json) | What is left of a result after its test ran again: name, outcome, attempts, first message |
| [`budgets.json`](budgets.json) | Measured numbers and their limits. `null` was not measured. |
| [`coverage.json`](coverage.json) | What tests did, how they ended, and what counts as tested |
| [`environments.json`](environments.json) | The variables of each CI system, and the lines about it in a bug report |
| [`recording.json`](recording.json) | Requests and waits of a test, and the steps and sections of its bug report |

`{time}`, `{type}` and `{environment}` stand for the parts that change.

## What each language has

| C# | Python | TypeScript | Java |
|---|---|---|---|
| `SoftlyTest` | Not needed: a pytest plugin, which is active once the package is installed | A setup for each of Vitest, Jest, Playwright and `node:test` | A line in `junit-platform.properties` for JUnit, nothing for TestNG |
| `TestRecorder.Start`, `TestRecorder.Enabled` | `TestRecorder`, `TestRecorder.enabled` | `recordTests`, `recording.enabled` | `Recording.start`, `Recording.setEnabled` |
| `DotNetTestRunner.RunAsync` | `run_pytest` | `runTests`. The test runners split the work across processes themselves, so it has no option for that. | `TestRunner.run`, which starts JUnit itself, and TestNG through its JUnit engine. JUnit splits the work itself, so it has no option for that. |
| `ProcessRunner.RunAsync`, `ReadResultFile` | `run_program`, `read_result_file` | `runProgram`, `readResultFile` | `Program.run`, `readResultFile` |
| `Budget.Check` | `check_budgets` | `checkBudgets` | `Budget.check` |
| `CoverageEvidence`, `CoverageItem` | The same, with an `evidence` fixture that saves by itself | The same, with an `evidence` that saves by itself | The same, with `CurrentTest.evidence` that saves by itself |
| `TestReport`, `ReportWriter` | `TestReport`, `write_report`, `to_markdown`, `to_junit` | `TestReport`, `writeReport`, `toMarkdown`, `toJUnit` | `TestReport` with `write`, `toMarkdown` and `toJUnit` |
| `TestResultFiles.ReadTrx`, `ReadNUnitXml` | Not yet, see the [backlog](../docs/BACKLOG.md) | Not yet, see the backlog | Not yet, see the backlog |
| Selenium, Playwright and Appium packages | Not yet, see the backlog | Playwright is one of the test runners. Appium not yet, see the backlog | Not needed: their Java packages work beside it. No example in CI yet, see the backlog |
| `dotnet new softly-tests` | Not yet, see the backlog | Not yet, see the backlog | Not yet, see the backlog |

An expected failure of pytest (`xfail`) counts as skipped, as in the JUnit files of pytest itself. The test runners of TypeScript say that such a test passed, and so do we.

Jest and `node:test` only tell which tests a file has when it ends. When their process crashes, the run itself is the failure, and the tests in it aren't listed.

In Java, the tests that a `@TestFactory` makes count as results, but have no steps, requests or attachments of their own, because JUnit runs no extension for each of them.

## Changing something

- **A new option, a changed rule or a bug:** add the case here first, and then change every language in the same pull request. If one has to wait, say so in the table and add a backlog item.
- What a file can't hold, such as a process that crashes or hangs, needs a test in each language.
- Never delete or weaken a case to get a language to pass.
