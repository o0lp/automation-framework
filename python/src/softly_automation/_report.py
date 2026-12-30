"""Results of tests, programs and budgets, and one report of them all. The texts are in spec/."""

from __future__ import annotations

import shutil
from collections.abc import Callable, Iterable, Sequence
from dataclasses import dataclass, field, replace
from enum import StrEnum
from pathlib import Path
from typing import TypeVar
from urllib.parse import quote
from xml.etree import ElementTree

from ._bug_reports import report_for
from ._text import cell, clean, fence, number


class TestOutcome(StrEnum):
    """How a test ended."""

    __test__ = False  # Not a test class, whatever pytest makes of its name.

    PASSED = "passed"
    FAILED = "failed"
    SKIPPED = "skipped"
    FLAKY = "flaky"
    """It failed, and passed when it was run again."""


@dataclass(frozen=True)
class TestCaseResult:
    """The result of one test or check."""

    __test__ = False

    suite: str
    """Usually the file and the class of the test."""
    name: str
    outcome: TestOutcome
    id: str | None = None
    """The name that selects this test, for pytest its node id."""
    duration: float = 0
    """In seconds."""
    message: str | None = None
    """Why it failed or was skipped. For a flaky test, why it failed the first time."""
    details: str | None = None
    attachments: Sequence[str] = ()
    """Full paths of files such as screenshots and logs."""
    attempts: int = 1
    bug_report: str | None = None
    """The report that the test wrote about its failure. Without one, the summary makes one."""


@dataclass(frozen=True)
class TestReport:
    """Results merged from any number of test runs, programs and budgets."""

    __test__ = False

    title: str
    results: Sequence[TestCaseResult] = field(default_factory=list)
    fail_on_flaky: bool = False
    """Whether a flaky test makes the whole report fail. Flaky tests are listed either way."""

    def count(self, outcome: TestOutcome) -> int:
        return sum(result.outcome == outcome for result in self.results)

    @property
    def succeeded(self) -> bool:
        """Whether something ran and nothing failed. A report in which no test ran is not a success."""
        return (
            self.count(TestOutcome.FAILED) == 0
            and not (self.fail_on_flaky and self.count(TestOutcome.FLAKY))
            and any(result.outcome != TestOutcome.SKIPPED for result in self.results)
        )

    @property
    def exit_code(self) -> int:
        """0 for success, otherwise 1. Pass it to ``sys.exit``."""
        return 0 if self.succeeded else 1


def write_report(report: TestReport, directory: str | Path) -> None:
    """Write ``summary.md`` and ``junit.xml``, and copy attachments to an ``attachments`` folder."""
    folder = Path(directory)
    folder.mkdir(parents=True, exist_ok=True)
    copied = replace(report, results=_copy_attachments(report.results, folder))
    (folder / "summary.md").write_text(to_markdown(copied), "utf-8", newline="\n")
    ElementTree.ElementTree(to_junit(copied)).write(folder / "junit.xml", "utf-8", xml_declaration=True)


def to_markdown(report: TestReport) -> str:
    """Format a report for a pull request or ``GITHUB_STEP_SUMMARY``."""
    counts = ", ".join(
        f"{report.count(outcome)} {outcome}"
        for outcome in (TestOutcome.PASSED, TestOutcome.FAILED, TestOutcome.FLAKY, TestOutcome.SKIPPED)
    )
    text = [f"# {cell(report.title)}\n\n**{'Passed' if report.succeeded else 'Failed'}.** {counts}.\n"]
    if all(result.outcome == TestOutcome.SKIPPED for result in report.results):
        text.append("\nNo test ran.\n")
    text += _problems(report, TestOutcome.FAILED, "Failed")
    text += _problems(report, TestOutcome.FLAKY, "Flaky (failed, then passed when run again)")
    text.append("\n## Suites\n\n| Suite | Passed | Failed | Flaky | Skipped | Time |\n")
    text.append("|---|---:|---:|---:|---:|---:|\n")
    for name, suite in group(report.results, lambda result: result.suite).items():
        part = TestReport(name, suite)
        time = number(sum(result.duration for result in suite), 1, fixed=True)
        text.append(
            f"| {cell(name)} | {part.count(TestOutcome.PASSED)} | {part.count(TestOutcome.FAILED)}"
            f" | {part.count(TestOutcome.FLAKY)} | {part.count(TestOutcome.SKIPPED)} | {time} s |\n"
        )
    skipped = [result for result in report.results if result.outcome == TestOutcome.SKIPPED]
    if skipped:
        text.append("\n## Skipped\n\n")
        for result in skipped:
            reason = f" ({cell(result.message)})" if result.message and result.message.strip() else ""
            text.append(f"- {_full_name(result)}{reason}\n")
    notes = [
        result
        for result in report.results
        if result.outcome == TestOutcome.PASSED and (result.message is not None or result.attachments)
    ]
    if notes:
        text.append("\n## Details of passed checks\n\n")
        for result in notes:
            message = "" if result.message is None else f": {cell(result.message)}"
            text.append(f"- {_full_name(result)}{message}{_links(result, ' ')}\n")
    return "".join(text)


def to_junit(report: TestReport) -> ElementTree.Element:
    """Format a report as JUnit XML, which most CI systems can read."""
    root = ElementTree.Element("testsuites", {"name": clean(report.title), **_totals(report.results)})
    for name, suite in group(report.results, lambda result: result.suite).items():
        parent = ElementTree.SubElement(root, "testsuite", {"name": clean(name), **_totals(suite)})
        for result in suite:
            _add_test_case(parent, result)
    return root


def _totals(results: Sequence[TestCaseResult]) -> dict[str, str]:
    report = TestReport("", results)
    return {
        "tests": str(len(results)),
        "failures": str(report.count(TestOutcome.FAILED)),
        "skipped": str(report.count(TestOutcome.SKIPPED)),
        "time": number(sum(result.duration for result in results)),
    }


_TAGS = {
    TestOutcome.FAILED: "failure",
    TestOutcome.FLAKY: "flakyFailure",
    TestOutcome.SKIPPED: "skipped",
}


def _add_test_case(suite: ElementTree.Element, result: TestCaseResult) -> None:
    about = {
        "classname": clean(result.suite),
        "name": clean(result.name),
        "time": number(result.duration),
    }
    element = ElementTree.SubElement(suite, "testcase", about)
    if tag := _TAGS.get(result.outcome):
        child = ElementTree.SubElement(element, tag, {"message": clean(result.message or "")})
        child.text = clean(result.details or "")
    if result.attachments:
        output = ElementTree.SubElement(element, "system-out")
        output.text = clean("\n".join(f"[[ATTACHMENT|{file}]]" for file in result.attachments))


def _problems(report: TestReport, outcome: TestOutcome, heading: str) -> list[str]:
    results = [result for result in report.results if result.outcome == outcome]
    text = [f"\n## {heading}\n"] if results else []
    for result in results:
        text.append(f"\n### {_full_name(result)}\n\n")
        if result.attempts > 1:
            text.append(f"Ran {result.attempts} times.\n\n")
        # A page that shows Markdown, such as the job summary of GitHub, puts a copy button on this block.
        body = clean(report_for(result))
        marks = fence(body)
        text.append(f"{marks}markdown\n{body}\n{marks}\n")
        text.append(_links(result, "\n") + ("\n" if result.attachments else ""))
    return text


def _full_name(result: TestCaseResult) -> str:
    return cell(f"{result.suite}: {result.name}")


def _links(result: TestCaseResult, before: str) -> str:
    text = ""
    for file in result.attachments:
        parts = file.replace("\\", "/").split("/")
        text += f"{before}[{cell(parts[-1])}]({'/'.join(quote(part, safe='') for part in parts)})"
    return text


def _copy_attachments(results: Sequence[TestCaseResult], folder: Path) -> list[TestCaseResult]:
    count = 0

    def copy(source: str) -> str:
        nonlocal count
        count += 1
        if not Path(source).is_file():
            return f"missing: {Path(source).name}"
        name = f"attachments/{count:03}-{Path(source).name}"
        (folder / "attachments").mkdir(exist_ok=True)
        shutil.copyfile(source, folder / name)
        return name

    return [replace(result, attachments=[copy(file) for file in result.attachments]) for result in results]


_T = TypeVar("_T")


def group(items: Iterable[_T], key: Callable[[_T], str]) -> dict[str, list[_T]]:
    groups: dict[str, list[_T]] = {}
    for item in items:
        groups.setdefault(key(item), []).append(item)
    return groups
