# Softly.Automation for Python

QA automation in pytest: [Softly](https://softly.o0lp.com) for soft assertions, [Fetchly](https://fetchly.o0lp.com) for API requests and [Waitr](https://waitr.o0lp.com) for waits, installed as one package. A failed test is a finished bug report, and a run of many suites is one report that you can trust.

```shell
pip install softly-automation
```

It needs Python 3.11 or later. There is no base class and no setup: pytest finds it by itself.

## A test

```python
import fetchly
from softly import verify
from waitr import wait_until

shop = fetchly.Client("https://shop.test/")


def test_accepts_an_order():
    wait_until(lambda: shop.get("health").status == 200, 30, description="the shop to start")

    response = shop.post("orders", json={"item": "chair", "password": "a secret"})

    verify(response.status, "the order is accepted").is_equal_to(201)
    verify(response.json().get("item"), "the item").is_equal_to("chair")
```

Every failed check is reported, not only the first. The report also has what the test did, without a line of code for it:

````markdown
# test_orders.test_accepts_an_order: the order is accepted (expected 201, but was 500) and 1 more

## Steps to reproduce

1. Send `GET https://shop.test/health`. The answer is 200 OK.
2. Wait for the shop to start. This succeeds.
3. Send `POST https://shop.test/orders`. The answer is 500 Internal Server Error.
4. To do all of this automatically, run the test: `pytest "tests/test_orders.py::test_accepts_an_order"`

## Last request and its response
...
## Command that repeats the last request
...
````

Passwords, tokens and cookies are masked by their names. A secret under another name isn't, so use test accounts. To keep requests and waits out of the output, put this in `conftest.py`:

```python
from softly_automation import TestRecorder

TestRecorder.enabled = False
```

A thread that your test starts is only recorded when you start it with `asyncio.to_thread` or a copy of the current context.

## One command for everything

This is a whole `checks.py`. It runs a suite in four processes, runs a program with a self-test, checks its numbers, and ends with 0 or 1:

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

`write_report` makes `summary.md`, `junit.xml` and a folder with attachments. On GitHub Actions, add the summary to the page of the job, and each failure has a copy button:

```yaml
- run: python checks.py
- run: cat test-results/report/summary.md >> "$GITHUB_STEP_SUMMARY"
  if: always()
```

A run never looks better than it was:

- **Every listed test has a result.** When a process crashes or reaches its time limit, that is a failure, a retry can't clear it, and the tests without a result are failures too.
- **A test that passes on a retry is flaky.** The report lists it with its first failure. `TestReport(..., fail_on_flaky=True)` makes it fail.
- **A budget without a measurement fails,** and a report in which no test ran fails too.
- **An old result file is never read.** `run_program` deletes it before the program starts.

Tests in different processes run at the same time, so they must not share files or ports. `select` picks tests by their pytest name, and `arguments` go to pytest, such as `["-m", "smoke"]`.

## Files and evidence

Two fixtures are ready to use:

```python
def test_cart(page, attach, evidence):
    page.screenshot(path="cart.png")
    attach("cart.png")  # In the report, next to the result of this test.
    evidence.add("Pages", "/cart")
```

`evidence` finds what has no test. Compare what the passing tests did with everything that should be tested:

```python
from softly_automation import EVIDENCE_DIRECTORY, CoverageEvidence, coverage_to_results, run_pytest

CoverageEvidence.clear("test-results/evidence")
results = run_pytest(["tests"], "test-results", env={EVIDENCE_DIRECTORY: "test-results/evidence"})
done = CoverageEvidence.read_passed("test-results/evidence", results)
results += coverage_to_results(done.check("Pages", ["/", "/cart", "/checkout"]))
```

## Working on it

```shell
cd python
pip install -r unreleased.txt
pip install -e . --group dev
ruff format --check && ruff check && mypy && pytest
```

[`spec/`](https://github.com/o0lp/automation-framework/tree/main/spec) has the cases that Softly.Automation must pass in every language. Read it before you change a report or what counts as a failure.
