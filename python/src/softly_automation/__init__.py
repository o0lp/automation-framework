"""Softly.Automation for Python: run and report test suites, on top of Softly, Fetchly and Waitr."""

from ._budget import Budget, check_budgets
from ._coverage import (
    EVIDENCE_DIRECTORY,
    CoverageEvidence,
    CoverageItem,
    coverage_to_markdown,
    coverage_to_results,
)
from ._program import ProgramResult, run_program
from ._recorder import TestRecorder
from ._report import TestCaseResult, TestOutcome, TestReport, to_junit, to_markdown, write_report
from ._runner import run_pytest

__all__ = [
    "EVIDENCE_DIRECTORY",
    "Budget",
    "CoverageEvidence",
    "CoverageItem",
    "ProgramResult",
    "TestCaseResult",
    "TestOutcome",
    "TestRecorder",
    "TestReport",
    "check_budgets",
    "coverage_to_markdown",
    "coverage_to_results",
    "run_program",
    "run_pytest",
    "to_junit",
    "to_markdown",
    "write_report",
]
