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

| C# | Python |
|---|---|
| `SoftlyTest` | Not needed: a pytest plugin, which is active once the package is installed |
| `TestRecorder.Start`, `TestRecorder.Enabled` | `TestRecorder`, `TestRecorder.enabled` |
| `DotNetTestRunner.RunAsync` | `run_pytest` |
| `ProcessRunner.RunAsync`, `ReadResultFile` | `run_program`, `read_result_file` |
| `Budget.Check` | `check_budgets` |
| `CoverageEvidence`, `CoverageItem` | The same, with an `evidence` fixture that saves by itself |
| `TestReport`, `ReportWriter` | `TestReport`, `write_report`, `to_markdown`, `to_junit` |
| `TestResultFiles.ReadTrx`, `ReadNUnitXml` | Not yet, see the [backlog](../docs/BACKLOG.md) |
| Selenium, Playwright and Appium packages | Not yet, see the backlog |
| `dotnet new softly-tests` | Not yet, see the backlog |

An expected failure of pytest (`xfail`) counts as skipped, as in the JUnit files of pytest itself.

## Changing something

- **A new option, a changed rule or a bug:** add the case here first, and then change every language in the same pull request. If one has to wait, say so in the table and add a backlog item.
- What a file can't hold, such as a process that crashes or hangs, needs a test in each language.
- Never delete or weaken a case to get a language to pass.
