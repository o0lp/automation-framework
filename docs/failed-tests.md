# How to find out why a test failed

Start at the top. Most failures are clear after the first two steps.

## 1. Read the report

Softly reports every check that failed, not only the first one. Each has:

- the number of the check. A gap means that the checks between them passed
- what was expected, and what came instead
- the `Location`, which is the line in your test
- the message, or the code that was checked

Several failures often have one cause. If the status of a response is wrong, look at that first.

The stack trace ends in the cleanup of the base class, because the test fails once, at its end. Use the `Location` instead.

## 2. Look at what the program showed

- **An API test:** print the exchange, as in [the base class for API tests](api-testing.md#2-put-what-all-tests-need-in-one-base-class).
- **A browser test:** save [a screenshot of each failed test](browser-testing.md#screenshots-of-failed-tests).
- **A wait that timed out:** [give it a description](https://waitr.o0lp.com/docs/clear-message), and show the last value.

## 3. Run only that test

```shell
dotnet test --filter "FullyQualifiedName~KeepsWhatWasAdded"
```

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

Write a log file for every test, with the checks that passed too:

```shell
export SOFTLY_ENABLE_OUTPUT_LOGS=true
export SOFTLY_LOG_DIRECTORY=TestResults/Softly
dotnet test
```

[Softly's guide to logs](https://softly.o0lp.com/docs/logging) has all settings.

## When a test passes but should not

1. Does the class inherit `SoftlyTest`? Set `SOFTLY_REQUIRE_SCOPE=true`, and a check without it becomes an error.
2. Is every async check awaited?
3. Change the expected value. If the test still passes, the check doesn't run.
