"""What the tests really did, compared with everything that should be tested."""

from __future__ import annotations

import hashlib
import json
import os
from collections.abc import Iterable
from dataclasses import dataclass
from pathlib import Path

from ._report import TestCaseResult, TestOutcome, group
from ._text import cell

EVIDENCE_DIRECTORY = "SOFTLY_EVIDENCE_DIRECTORY"
"""The environment variable that tells the tests where to save their evidence."""

_PASSED = (TestOutcome.PASSED, TestOutcome.FLAKY)


@dataclass(frozen=True)
class CoverageItem:
    """One thing that should be tested, and whether a passing test did."""

    kind: str
    """Such as ``Pages``."""
    name: str
    """Such as ``/checkout``."""
    is_covered: bool


class CoverageEvidence:
    """What a test did, such as the pages it opened.

    In pytest, the ``evidence`` fixture has one for each test and saves it at the end. The program that ran
    the tests then compares what the passing tests did with everything that should be tested.
    """

    def __init__(self) -> None:
        self._facts: dict[tuple[str, str], None] = {}

    def add(self, kind: str, name: str) -> None:
        """Note one thing that the test did. Noting it again changes nothing."""
        if not kind.strip() or not name.strip():
            raise ValueError("Give the kind of thing and its name.")
        self._facts[kind, name] = None

    def __contains__(self, fact: tuple[str, str]) -> bool:
        return fact in self._facts

    def names(self, kind: str) -> list[str]:
        """Everything of one kind that was noted, in alphabetical order."""
        return sorted(name for of_kind, name in self._facts if of_kind == kind)

    def check(self, kind: str, names: Iterable[str]) -> list[CoverageItem]:
        """Compare the things of one kind that should be tested with what was noted."""
        return [CoverageItem(kind, name, (kind, name) in self) for name in dict.fromkeys(names)]

    def save(self, test_id: str, directory: str | Path | None = None) -> None:
        """Save what was noted, for a test runner of your own. Without a directory, nothing is saved.

        Call it when a test ends, also when it failed: ``read_passed`` leaves it out then. When a test runs
        again, its new file replaces the old one.
        """
        folder = directory or os.environ.get(EVIDENCE_DIRECTORY, "").strip()
        if not folder:
            return
        Path(folder).mkdir(parents=True, exist_ok=True)
        # The name of a test can be too long for a file name, or hold characters that a file name can't.
        file = Path(folder) / f"{hashlib.sha256(test_id.encode()).hexdigest()[:32]}.evidence.json"
        facts = {kind: self.names(kind) for kind in dict.fromkeys(kind for kind, _ in self._facts)}
        file.write_text(json.dumps({"Test": test_id, "Facts": facts}), "utf-8")

    @staticmethod
    def clear(directory: str | Path) -> None:
        """Create the folder and remove evidence of earlier runs from it. Other files in it are kept."""
        Path(directory).mkdir(parents=True, exist_ok=True)
        for file in list(Path(directory).glob("*.evidence.json")):
            file.unlink()

    @staticmethod
    def read_passed(directory: str | Path, results: Iterable[TestCaseResult]) -> CoverageEvidence:
        """Add up the evidence of the tests that passed. A test without a result proves nothing."""
        cases = group((result for result in results if result.id is not None), lambda result: result.id or "")
        passed = {name for name, same in cases.items() if all(case.outcome in _PASSED for case in same)}
        evidence = CoverageEvidence()
        for file in sorted(Path(directory).glob("*.evidence.json")):
            test, facts = _read(file)
            if test in passed:
                evidence._facts.update(dict.fromkeys(facts))
        return evidence


def _read(file: Path) -> tuple[str, list[tuple[str, str]]]:
    try:
        saved = json.loads(file.read_text("utf-8"))
        return str(saved["Test"]), [(kind, name) for kind, names in saved["Facts"].items() for name in names]
    except (ValueError, KeyError, TypeError, AttributeError) as error:
        raise ValueError(f"The evidence file '{file}' is not valid.") from error


def coverage_to_results(items: Iterable[CoverageItem]) -> list[TestCaseResult]:
    """Turn what is not covered into failures, so that a gap shows in the report and in the exit code."""
    message = "No passing test covers this."
    return [
        TestCaseResult("Coverage", f"{item.kind}: {item.name}", TestOutcome.FAILED, message=message)
        for item in items
        if not item.is_covered
    ]


def coverage_to_markdown(items: Iterable[CoverageItem]) -> str:
    """Format the items as a table with a line for each kind, and below it what is not covered."""
    kinds = group(items, lambda item: item.kind)
    text = ["## Coverage\n\n| | Covered | Of | |\n|---|---:|---:|---:|\n"]
    for kind, of_kind in kinds.items():
        covered = sum(item.is_covered for item in of_kind)
        # Rounded down, so that 99.9% never looks like 100%.
        whole, tenth = divmod(1000 * covered // len(of_kind), 10)
        share = f"{whole}.{tenth}" if tenth else str(whole)
        text.append(f"| {cell(kind)} | {covered} | {len(of_kind)} | {share}% |\n")
    for kind, of_kind in kinds.items():
        missing = [f"- {cell(item.name)}\n" for item in of_kind if not item.is_covered]
        if missing:
            text += [f"\n### {cell(kind)} without a passing test\n\n", *missing]
    return "".join(text)
