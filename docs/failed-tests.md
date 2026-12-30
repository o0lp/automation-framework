# How to find out why a test failed

Start at the top. Most failures are clear after the first two steps.

## 1. Read the report

The failure message is a [bug report](bug-reports.md) that you can also paste into a work item. It has every check that failed, not only the first one:

- the title: the test and its first failure
- the steps: each request, each wait, and what you [described yourself](bug-reports.md#what-is-in-it)
- for each failure, what was expected, what came instead, and the line in your test
- the waits that failed, and the last requests with their answers
- the build, commit, and system

Several failures often have one cause. If the status of a response is wrong, look at that first.

The test fails once, at its end, so a stack trace doesn't show which check failed. Use the line after "Checked at" instead.

## 2. Look at what the program showed

- **An API test:** look at the last requests in the report. Repeat the last one with its `curl` command, after you put your own token back in.
- **A browser test:** save [a screenshot of each failed test](browser-testing.md#screenshots-of-failed-tests).
- **A wait that timed out:** [give it a description](https://waitr.o0lp.com/docs/clear-message), and wait for a value with `UntilValueAsync` (`until` of `wait_until` in Python and `waitUntil` in TypeScript, and the second argument of `until` in Java), so that the report shows the last one.

## 3. Run only that test

The steps of the report end with the command for it:

<!-- only:csharp -->

```shell
dotnet test --filter "FullyQualifiedName~KeepsWhatWasAdded"
```

<!-- end -->

<!-- only:python -->

```shell
pytest "tests/test_cart.py::test_keeps_what_was_added"
```

<!-- end -->

<!-- only:typescript -->

```shell
npx vitest run tests/cart.test.ts -t "keeps what was added"
```

<!-- end -->

<!-- only:java -->

```shell
mvn test -Dtest=shop.CartTest#keepsWhatWasAdded
```

<!-- end -->

If it passes alone, it depends on another test. See [Look for tests that depend on each other](parallel-tests.md#4-look-for-tests-that-depend-on-each-other).

## 4. Compare with where it passes

If it fails only on the build server:

| Difference | What to try |
|---|---|
| The server is slower | Wait for a condition instead of a fixed time, with a longer limit |
| Another time zone or language | Set both in the test, and compare times in UTC |
| A small screen | Set the size of the browser window |
| No access to an address | Look for a connection error in the exchange |
| Other data | Let the test create what it needs |

## 5. Keep more of each run

<!-- only:csharp -->

Write a log file for every test, with the checks that passed too:

```shell
export SOFTLY_ENABLE_OUTPUT_LOGS=true
export SOFTLY_LOG_DIRECTORY=TestResults/Softly
dotnet test
```

[Softly's guide to logs](https://softly.o0lp.com/docs/logging) has all settings.

<!-- end -->

<!-- only:python -->

Keep the reports of all failures in a file, and the results of every test for your build server:

```shell
SOFTLY_BUG_REPORT_FILE=failures.md pytest --junitxml test-results/junit.xml
```

<!-- end -->

<!-- only:typescript -->

Keep the reports of all failures in a file, and the results of every test for your build server:

```shell
SOFTLY_BUG_REPORT_FILE=failures.md npx vitest run --reporter=default --reporter=junit --outputFile.junit=test-results/junit.xml
```

<!-- end -->

<!-- only:java -->

Keep the reports of all failures in a file. Maven saves the results of every test for your build server in `target/surefire-reports` by itself:

```shell
SOFTLY_BUG_REPORT_FILE=failures.md mvn test
```

<!-- end -->

## When a test passes but should not

<!-- only:csharp -->

- Does the class inherit `SoftlyTest`? Set `SOFTLY_REQUIRE_SCOPE=true`, and a check without it becomes an error.
- Is every async check awaited?

<!-- end -->

<!-- only:python -->

- Does `verify(...)` have a check behind it? `verify(order)` alone checks nothing.
- Is everything awaited in an async test?

<!-- end -->

<!-- only:typescript -->

- Does `verify(...)` have a check behind it? `verify(order)` alone checks nothing.
- Is every request and wait awaited?

<!-- end -->

<!-- only:java -->

- Does `verify(...)` have a check behind it? `verify(order)` alone checks nothing.
- Does Maven run the class? By itself it only takes names that start or end with `Test`, or end with `Tests` or `TestCase`.

<!-- end -->

In every language, change the expected value. If the test still passes, the check doesn't run.
