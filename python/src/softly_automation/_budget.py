"""Limits for measured numbers."""

from __future__ import annotations

from collections.abc import Iterable, Mapping
from dataclasses import dataclass

from ._report import TestCaseResult, TestOutcome
from ._text import number


@dataclass(frozen=True)
class Budget:
    """A limit for one measured number, such as memory or load time. A number equal to it is within budget."""

    name: str
    limit: float
    unit: str = ""
    is_minimum: bool = False
    """Whether the limit is the least allowed, as for frames per second, instead of the most allowed."""

    def _check(self, suite: str, measurements: Mapping[str, float]) -> TestCaseResult:
        limit = f"{'at least' if self.is_minimum else 'at most'} {self._format(self.limit)}"
        value = measurements.get(self.name)
        if value is None:
            message = f"Not measured. The budget is {limit}."
            return TestCaseResult(suite, self.name, TestOutcome.FAILED, message=message)
        # A measurement or a limit that is not a number fails, because it compares as false.
        within = value >= self.limit if self.is_minimum else value <= self.limit
        outcome = TestOutcome.PASSED if within else TestOutcome.FAILED
        message = f"{self._format(value)}. The budget is {limit}."
        return TestCaseResult(suite, self.name, outcome, message=message)

    def _format(self, value: float) -> str:
        return f"{number(value)} {self.unit}".rstrip()


def check_budgets(
    suite: str, budgets: Iterable[Budget], measurements: Mapping[str, float]
) -> list[TestCaseResult]:
    """Compare measurements with budgets. A budget without a measurement fails, and is never passed over."""
    return [budget._check(suite, measurements) for budget in budgets]
