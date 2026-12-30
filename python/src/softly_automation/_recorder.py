"""Puts the requests and waits of a test in its steps and in its bug report. The texts are in spec/."""

from __future__ import annotations

import threading
from collections import deque
from collections.abc import Callable
from contextlib import AbstractContextManager
from typing import ClassVar

import fetchly
import softly
import waitr

_TITLES = ("Last request and its response", "Second to last request", "Third to last request")


class TestRecorder:
    """Records what a test sends with Fetchly and waits for with Waitr.

    pytest does this for every test. Use it as a context manager around the test in a runner of your own,
    with the log of ``softly.soft_scope()``.
    """

    __test__ = False  # Not a test class, whatever pytest makes of its name.

    enabled: ClassVar[bool | None] = None
    """Set it to False when response bodies must not be in your test output. With None, requests and waits
    are recorded while Softly writes bug reports."""

    def __init__(self, log: softly.TestLog) -> None:
        self._log = log
        self._lock = threading.Lock()
        self._exchanges: deque[fetchly.Exchange] = deque(maxlen=len(_TITLES))
        self._failed_waits: deque[waitr.WaitReport] = deque(maxlen=len(_TITLES))
        self._recordings: list[AbstractContextManager[object]] = []

    def __enter__(self) -> TestRecorder:
        if softly.reports_enabled() if self.enabled is None else self.enabled:
            self._add_sections()
            self._recordings = [fetchly.record(self._add_exchange), waitr.record(self._add_wait)]
            for recording in self._recordings:
                recording.__enter__()
        return self

    def __exit__(self, *_: object) -> None:
        while self._recordings:
            self._recordings.pop().__exit__(None, None, None)

    def _add_sections(self) -> None:
        def read(number: int, write: Callable[[fetchly.Exchange], str]) -> Callable[[], str | None]:
            def section() -> str | None:
                with self._lock:
                    return write(self._exchanges[-number]) if len(self._exchanges) >= number else None

            return section

        self._log.add_report_section("Waits that failed", self._describe_waits)
        self._log.add_report_section(_TITLES[0], read(1, str))
        self._log.add_report_section(
            "Command that repeats the last request", read(1, lambda it: it.to_curl())
        )
        self._log.add_report_section(_TITLES[1], read(2, str))
        self._log.add_report_section(_TITLES[2], read(3, str))

    def _describe_waits(self) -> str:
        with self._lock:
            return "\n\n".join(map(str, self._failed_waits))

    def _add_exchange(self, exchange: fetchly.Exchange) -> None:
        with self._lock:
            # A test that polls sends the same request again and again. Only the last one is worth a place.
            if self._exchanges and _key(self._exchanges[-1]) == _key(exchange):
                self._exchanges.pop()
            self._exchanges.append(exchange)
            self._step(f"Send `{exchange.method} {exchange.address}`. The answer is {exchange.outcome}.")

    def _add_wait(self, wait: waitr.WaitReport) -> None:
        with self._lock:
            if not wait.succeeded:
                self._failed_waits.append(wait)
            end = "succeeds" if wait.succeeded else "times out" if wait.timed_out else "stops with an error"
            self._step(f"Wait for {wait.description}. This {end}.")

    def _step(self, step: str) -> None:
        # Repeated steps would only fill the output of a test that polls.
        if self._log.steps[-1:] != [step]:
            self._log.step(step)


def _key(exchange: fetchly.Exchange) -> tuple[str, str, str]:
    return exchange.method, exchange.address, exchange.outcome
