"""Runs a pytest suite, split across processes if wanted, and runs failed tests again."""

from __future__ import annotations

import json
import sys
import uuid
from collections.abc import Callable, Mapping, Sequence
from concurrent.futures import ThreadPoolExecutor
from dataclasses import replace
from datetime import UTC, datetime, timedelta
from pathlib import Path
from typing import Any

from ._program import ProgramResult, run_program
from ._report import TestCaseResult, TestOutcome
from ._worker import TASK

_TESTS_RAN = (0, 1)
"""The exit codes of pytest after a complete run. With another one, tests may be missing."""


def run_pytest(
    paths: Sequence[str | Path],
    results_directory: str | Path,
    *,
    processes: int = 1,
    retries: int = 0,
    timeout: float | timedelta = 1800,
    select: Callable[[str], bool] | None = None,
    arguments: Sequence[str] = (),
    env: Mapping[str, str | None] | None = None,
    cwd: str | Path | None = None,
) -> list[TestCaseResult]:
    """Run the tests and return one result for each.

    The tests are listed first, and every one of them is accounted for. Only tests that reported a failure run
    again, up to ``retries`` times. One that then passes is flaky. A process that crashes or reaches its
    ``timeout`` is a failure that a retry can't clear.

    Tests in different ``processes`` run at the same time, so they must not share files or ports. ``select``
    picks tests by their node id, and ``arguments`` are extra ones for pytest, such as ``["-m", "smoke"]``.
    Each run gets a folder of its own in ``results_directory``.
    """
    if processes < 1:
        raise ValueError("Use at least one process.")
    if retries < 0:
        raise ValueError("The number of retries can't be negative.")
    now = datetime.now(UTC)
    root = Path(results_directory).absolute() / f"pytest-{now:%Y%m%d-%H%M%S}-{uuid.uuid4().hex[:6]}"
    run = _Run([*arguments, *map(str, paths)], timeout, env or {}, cwd)
    tests = [test for test in run.list_tests(root / "list") if select is None or select(test)]
    groups = [tests[start::processes] for start in range(min(processes, len(tests)))]
    with ThreadPoolExecutor(max(1, len(groups))) as pool:
        folders = [root / f"process-{number}" for number in range(1, len(groups) + 1)]
        results = [result for part in pool.map(run.run_tests, groups, folders) for result in part]
    for retry in range(1, retries + 1):
        failed = list(dict.fromkeys(result.id for result in results if can_run_again(result) and result.id))
        if not failed:
            break
        results = merge_retry(results, run.run_tests(failed, root / f"retry-{retry}"))
    return results


def can_run_again(result: TestCaseResult) -> bool:
    return result.outcome == TestOutcome.FAILED and result.id is not None and result.attempts > 0


def merge_retry(results: list[TestCaseResult], again: list[TestCaseResult]) -> list[TestCaseResult]:
    merged = []
    for result in results:
        reruns = [
            rerun
            for rerun in again
            if rerun.attempts > 0 and (rerun.id, rerun.name) == (result.id, result.name)
        ]
        if can_run_again(result) and reruns:
            # The failed one is only cleared when every rerun with its name passed.
            recovered = all(rerun.outcome == TestOutcome.PASSED for rerun in reruns)
            outcome = TestOutcome.FLAKY if recovered else TestOutcome.FAILED
            result = replace(result, outcome=outcome, attempts=result.attempts + 1)
        merged.append(result)
    # Keep failures of the process itself, such as a crash.
    return merged + [result for result in again if result.outcome == TestOutcome.FAILED and result.id is None]


class _Run:
    def __init__(
        self,
        arguments: list[str],
        timeout: float | timedelta,
        env: Mapping[str, str | None],
        cwd: str | Path | None,
    ) -> None:
        self.arguments, self.timeout, self.env, self.cwd = arguments, timeout, env, cwd

    def list_tests(self, folder: Path) -> list[str]:
        run = self._pytest(folder, None, "--collect-only")
        lines = _read_lines(folder / "results.jsonl")
        # 5 means that there are no tests. The report says so, and fails.
        listed = [line["tests"] for line in lines if "tests" in line]
        if run.exit_code not in (0, 5) or not listed:
            raise RuntimeError(f"Listing the tests failed: pytest {run.describe()}.\n{run.output_tail()}")
        return list(dict.fromkeys(listed[-1]))

    def run_tests(self, tests: list[str], folder: Path) -> list[TestCaseResult]:
        run = self._pytest(folder, tests)
        lines = _read_lines(folder / "results.jsonl")
        results = [
            TestCaseResult(**{**line, "outcome": TestOutcome(line["outcome"])})
            for line in lines
            if "outcome" in line
        ]
        failed = any(result.outcome == TestOutcome.FAILED for result in results)
        broken = (
            run.exit_code not in _TESTS_RAN
            or (run.exit_code == 1 and not failed)
            or not any("finished" in line for line in lines)
        )
        if broken:
            failure = run.to_test_result("pytest", folder.name)
            message = f"The test process {run.describe()}."
            output = [str(folder / "output.txt")]
            results.append(replace(failure, outcome=TestOutcome.FAILED, message=message, attachments=output))
        reported = {result.id for result in results}
        for test in tests:
            if test not in reported:
                suite, name = split_id(test)
                results.append(
                    TestCaseResult(
                        suite,
                        name,
                        TestOutcome.FAILED if broken else TestOutcome.SKIPPED,
                        id=test,
                        attempts=0,
                        message="No result, because the test process stopped early."
                        if broken
                        else "The test framework did not run this test.",
                    )
                )
        return results

    def _pytest(self, folder: Path, tests: list[str] | None, *options: str) -> ProgramResult:
        folder.mkdir(parents=True)
        task = folder / "task.json"
        task.write_text(json.dumps({"tests": tests, "results": str(folder / "results.jsonl")}), "utf-8")
        command = [sys.executable, "-m", "pytest", "-p", "softly_automation._worker", *options]
        result = run_program(
            [*command, *self.arguments],
            timeout=self.timeout,
            cwd=self.cwd,
            env={"PYTHONIOENCODING": "utf-8", **self.env, TASK: str(task)},
        )
        (folder / "output.txt").write_text(result.output + result.error, "utf-8")
        return result


def split_id(test: str) -> tuple[str, str]:
    """Split a node id into its suite and its name. The values in brackets can have colons too."""
    base, bracket, values = test.partition("[")
    suite, _, name = base.rpartition("::")
    return suite, name + bracket + values


def _read_lines(file: Path) -> list[dict[str, Any]]:
    """Read what the test process noted. A line that a crash cut off is no result."""
    lines = []
    for line in file.read_text("utf-8").splitlines() if file.is_file() else []:
        try:
            lines.append(json.loads(line))
        except ValueError:
            continue
    return lines
