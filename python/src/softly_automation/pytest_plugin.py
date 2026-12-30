"""Puts the requests and the waits of a failed test in its bug report, and has the fixtures of the package."""

from __future__ import annotations

from collections.abc import Callable, Generator, Iterator
from pathlib import Path

import pytest
import softly

from ._coverage import CoverageEvidence
from ._recorder import TestRecorder
from ._worker import ATTACHMENT

_recorder = pytest.StashKey[TestRecorder]()


@pytest.hookimpl(wrapper=True)
def pytest_runtest_setup(item: pytest.Item) -> Generator[None, object, object]:
    _stop(item)  # Another plugin may run a test again, and Softly has a new log for each attempt.
    if log := softly.current_log():
        item.stash[_recorder] = TestRecorder(log).__enter__()
    return (yield)


@pytest.hookimpl(wrapper=True)
def pytest_runtest_teardown(item: pytest.Item) -> Generator[None, object, object]:
    try:
        return (yield)
    finally:
        _stop(item)


def _stop(item: pytest.Item) -> None:
    if recorder := item.stash.get(_recorder, None):
        recorder.__exit__()


@pytest.fixture
def evidence(request: pytest.FixtureRequest) -> Iterator[CoverageEvidence]:
    """Notes what this test did, for example ``evidence.add("Pages", "/cart")``."""
    noted = CoverageEvidence()
    yield noted
    noted.save(request.node.nodeid)


@pytest.fixture
def attach(request: pytest.FixtureRequest) -> Callable[[str | Path], None]:
    """Adds a file to the result of this test, such as a screenshot: ``attach("cart.png")``."""

    def add(file: str | Path) -> None:
        request.node.user_properties.append((ATTACHMENT, str(Path(file).absolute())))

    return add
