"""Loaded into the pytest processes of run_pytest: picks the tests, and notes each result as it comes."""

from __future__ import annotations

import json
import os
from pathlib import Path
from typing import Any

import pytest

from ._bug_reports import find_report

TASK = "SOFTLY_AUTOMATION_TASK"
"""The environment variable with the file that says what to run."""

ATTACHMENT = "softly_attachment"


@pytest.hookimpl(tryfirst=True)
def pytest_configure(config: pytest.Config) -> None:
    task = json.loads(Path(os.environ[TASK]).read_text("utf-8"))
    # With pytest-xdist, only the main process writes. The others pass their reports to it.
    config.pluginmanager.register(_Worker(task, writes=not hasattr(config, "workerinput")))


class _Worker:
    def __init__(self, task: dict[str, Any], writes: bool) -> None:
        self.tests: list[str] | None = task["tests"]
        self.file = Path(task["results"])
        self.writes = writes
        self.reports: dict[str, list[pytest.TestReport]] = {}

    def _write(self, line: dict[str, Any]) -> None:
        with self.file.open("a", encoding="utf-8") as file:
            file.write(json.dumps(line) + "\n")

    @pytest.hookimpl(trylast=True)
    def pytest_collection_modifyitems(self, config: pytest.Config, items: list[pytest.Item]) -> None:
        if self.tests is None:
            self._write({"tests": [item.nodeid for item in items]})
            return
        wanted = set(self.tests)
        others = [item for item in items if item.nodeid not in wanted]
        if others:
            items[:] = [item for item in items if item.nodeid in wanted]
            config.hook.pytest_deselected(items=others)

    def pytest_sessionfinish(self) -> None:
        # Missing when a test ends the process, which can be with the exit code of success.
        if self.writes:
            self._write({"finished": True})

    def pytest_runtest_logreport(self, report: pytest.TestReport) -> None:
        if not self.writes:
            return
        reports = self.reports.setdefault(report.nodeid, [])
        reports.append(report)
        if report.when == "teardown":  # Without it, the process stopped during the test.
            del self.reports[report.nodeid]
            self._write(to_result(reports))


def to_result(reports: list[pytest.TestReport]) -> dict[str, Any]:
    from ._runner import split_id

    test = reports[0].nodeid
    suite, name = split_id(test)
    failed = next((report for report in reports if report.failed), None)
    skipped = next((report for report in reports if report.skipped), None)
    message = details = bug_report = None
    if failed:
        bug_report = _find_report(failed)
        message, details = _describe(failed)
    elif skipped:
        message = _reason(skipped)
    files = [value for key, value in reports[-1].user_properties if key == ATTACHMENT]
    return {
        "suite": suite,
        "name": name,
        "outcome": "failed" if failed else "skipped" if skipped else "passed",
        "id": test,
        "duration": sum(report.duration for report in reports),
        "message": message,
        "details": details,
        "attachments": list(dict.fromkeys(map(str, files))),
        "bug_report": bug_report,
    }


def _describe(report: pytest.TestReport) -> tuple[str, str | None]:
    crash = getattr(report.longrepr, "reprcrash", None)
    message = str(getattr(crash, "message", "") or "The test failed.").strip()
    return message, report.longreprtext.strip().removeprefix(message).strip() or None


def _find_report(report: pytest.TestReport) -> str | None:
    """Softly shows it as the failure, or in a section of its own when something else ended the test."""
    return next(
        filter(None, map(find_report, [report.longreprtext, *(text for _, text in report.sections)])), None
    )


def _reason(report: pytest.TestReport) -> str:
    if hasattr(report, "wasxfail"):
        return f"Failed as expected. {report.wasxfail.removeprefix('reason: ')}".strip()
    reason = report.longrepr[2] if isinstance(report.longrepr, tuple) else report.longreprtext
    return reason.removeprefix("Skipped: ")
