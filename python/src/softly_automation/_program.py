"""Starts programs, waits for them with a time limit, and keeps what they write."""

from __future__ import annotations

import codecs
import json
import os
import signal
import subprocess
import sys
import threading
import time
from collections.abc import Mapping, Sequence
from dataclasses import dataclass
from datetime import timedelta
from pathlib import Path
from typing import IO, Any

from ._report import TestCaseResult, TestOutcome
from ._text import number

_OUTPUT_GRACE = 2.0


@dataclass(frozen=True)
class ProgramResult:
    """What happened when a program ran."""

    exit_code: int | None
    """None when the program was stopped at its time limit. Negative when a signal ended it."""
    timed_out: bool
    output: str
    error: str
    duration: float
    """In seconds."""
    result_file: Path | None = None

    @property
    def succeeded(self) -> bool:
        """Whether the program finished in time with exit code 0."""
        return self.exit_code == 0

    def read_result_file(self) -> Any:
        """Read the JSON file that the program wrote. A missing or damaged file is a ``ValueError``."""
        if self.result_file is None:
            raise TypeError("Pass result_file to run_program to read a result file.")
        if not self.result_file.is_file():
            raise ValueError(
                f"The program did not write its result file '{self.result_file}' ({self.describe()})."
            )
        try:
            return json.loads(self.result_file.read_text("utf-8-sig"))
        except ValueError as error:
            message = f"The result file '{self.result_file}' is not valid ({self.describe()}): {error}"
            raise ValueError(message) from error

    def to_test_result(self, suite: str, name: str) -> TestCaseResult:
        """Turn the run into a result, which passes only when the program finished in time with code 0."""
        if self.succeeded:
            return TestCaseResult(suite, name, TestOutcome.PASSED, duration=self.duration)
        return TestCaseResult(
            suite,
            name,
            TestOutcome.FAILED,
            duration=self.duration,
            message=f"The program {self.describe()}.",
            details=self.output_tail(),
        )

    def describe(self) -> str:
        if self.timed_out:
            return f"was stopped at its time limit after {number(self.duration, 1)} s"
        return f"exited with code {self.exit_code}"

    def output_tail(self) -> str:
        text = "\n".join(filter(None, (self.output.strip(), self.error.strip())))
        return text if len(text) <= 4000 else f"...{text[-4000:]}"


def run_program(
    command: Sequence[str | Path],
    *,
    timeout: float | timedelta = 300,
    cwd: str | Path | None = None,
    env: Mapping[str, str | None] | None = None,
    result_file: str | Path | None = None,
    encoding: str = "utf-8",
    max_output_characters: int = 1_000_000,
) -> ProgramResult:
    """Run a program until it exits or reaches its time limit.

    A failed or stopped program is a result, not an error. A program that can't be started is an ``OSError``.
    At the time limit, the program and the processes it started are stopped, and no other copy of it.

    ``env`` adds variables, and removes one whose value is None. ``result_file`` is a JSON file that the
    program writes, relative to ``cwd``. It is deleted first, so that the file of an earlier run is never read
    as the result of this one. When a program writes more than ``max_output_characters``, the end is kept.
    """
    limit = timeout.total_seconds() if isinstance(timeout, timedelta) else float(timeout)
    if not limit > 0:
        raise ValueError(f"The timeout has to be more than 0, not {limit:g}.")
    if max_output_characters < 1:
        raise ValueError("Keep at least one character of the output.")
    codecs.lookup(encoding)
    file = None if result_file is None else Path(cwd or ".").absolute() / result_file
    if file is not None:
        file.parent.mkdir(parents=True, exist_ok=True)
        file.unlink(missing_ok=True)
    variables: dict[str, str | None] = {**os.environ, **(env or {})}
    start = time.monotonic()
    process = subprocess.Popen(
        [str(part) for part in command],
        cwd=cwd,
        env={name: value for name, value in variables.items() if value is not None},
        stdin=subprocess.DEVNULL,
        stdout=subprocess.PIPE,
        stderr=subprocess.PIPE,
        # A group of its own, so that everything it starts can be stopped with it.
        start_new_session=sys.platform != "win32",
    )
    assert process.stdout and process.stderr
    output = _Tail(process.stdout, encoding, max_output_characters)
    error = _Tail(process.stderr, encoding, max_output_characters)
    timed_out = False
    try:
        process.wait(limit)
    except subprocess.TimeoutExpired:
        timed_out = True
        _stop(process)
    except BaseException:  # Such as Ctrl+C.
        _stop(process)
        raise
    duration = time.monotonic() - start
    # A process that the program left behind can hold the output open for ever, so don't wait for its end.
    end = time.monotonic() + _OUTPUT_GRACE
    return ProgramResult(
        exit_code=None if timed_out else process.returncode,
        timed_out=timed_out,
        output=output.read(end),
        error=error.read(end),
        duration=duration,
        result_file=file,
    )


def _stop(process: subprocess.Popen[bytes]) -> None:
    if sys.platform == "win32":
        subprocess.run(["taskkill", "/T", "/F", "/PID", str(process.pid)], capture_output=True, check=False)
        process.kill()  # Does nothing when it has ended.
    else:
        try:
            os.killpg(process.pid, signal.SIGKILL)
        except ProcessLookupError:
            pass  # It ended on its own in the meantime.
    process.wait()


class _Tail:
    """Reads a stream in a thread, and keeps its end."""

    def __init__(self, stream: IO[bytes], encoding: str, limit: int) -> None:
        self._stream, self._limit, self._text = stream, limit, ""
        self._decoder = codecs.getincrementaldecoder(encoding)("replace")
        self._lock = threading.Lock()
        self._thread = threading.Thread(target=self._run, daemon=True)
        self._thread.start()

    def _run(self) -> None:
        with self._stream:
            while data := os.read(self._stream.fileno(), 65536):
                self._add(self._decoder.decode(data))
        self._add(self._decoder.decode(b"", final=True))

    def _add(self, text: str) -> None:
        with self._lock:
            self._text = (self._text + text)[-self._limit :]

    def read(self, end: float) -> str:
        self._thread.join(max(0, end - time.monotonic()))
        with self._lock:
            return self._text
