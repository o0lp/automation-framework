"""Finds the bug report that a test wrote, or makes one, so that every failure can be pasted as it is."""

from __future__ import annotations

import os
import platform
from collections.abc import Mapping
from datetime import UTC, datetime
from functools import cache
from pathlib import Path
from typing import TYPE_CHECKING

from ._text import clean, fence, number

if TYPE_CHECKING:
    from ._report import TestCaseResult

# The lines that Softly puts around a report.
START = "===== BUG REPORT: copy everything below this line ====="
END = "===== END OF BUG REPORT ====="

_MAX_TITLE_LENGTH = 150


def find_report(text: str | None) -> str | None:
    """Find a report between its lines. Without the last one, the output was cut, so it is no report."""
    _, start, rest = (text or "").partition(START)
    report, end, _ = rest.partition(END)
    return _lines(report) or None if start and end else None


def report_for(result: TestCaseResult) -> str:
    if result.bug_report and result.bug_report.strip():
        return _lines(result.bug_report)
    message = _lines(clean(result.message or ""))
    details = shorten_paths(
        clean(result.details or "").replace("\r\n", "\n").rstrip(), find_root(os.getcwd())
    )
    suite = _short_name(result.suite)
    title = f"{suite}: {clean(result.name)}: {message.partition(chr(10))[0] or 'failed without a message'}"
    title = " ".join(title.splitlines())
    if len(title) > _MAX_TITLE_LENGTH:
        title = f"{title[:_MAX_TITLE_LENGTH].rstrip()}..."
    about = [
        f"- **Test:** {_code(result.id or f'{result.suite}: {result.name}')}",
        f"- **Reported:** {datetime.now(UTC):%Y-%m-%d %H:%M:%S} UTC",
    ]
    if result.outcome == "flaky":
        about.append("- **Flaky:** the test failed, and passed when it was run again")
    time = number(result.duration, 1, fixed=True)
    body = "\n\n".join(filter(None, (message, details)))
    marks = fence(body)
    parts = [
        f"# {title}",
        "\n".join(about),
        "## Steps to reproduce",
        f"1. Run {_code(result.id or result.name)}. It took {time} s.",
        "## Expected result",
        "It passes.",
        "## Actual result",
        f"{marks}text\n{body}\n{marks}" if body else "It failed without a message.",
        "## Environment",
        "\n".join(f"- **{name}:** {value}" for name, value in environment(os.environ)),
    ]
    if result.attachments:
        names = [file.replace("\\", "/").rpartition("/")[2] for file in result.attachments]
        parts += ["## Files attached to the test result", "\n".join(f"- {_code(name)}" for name in names)]
    return "\n\n".join(parts)


def environment(variables: Mapping[str, str]) -> list[tuple[str, str]]:
    """Where the run took place, from the variables that each CI system documents."""

    def first(*names: str) -> str | None:
        return next((value for name in names if (value := variables.get(name, "").strip())), None)

    def join(*parts: str | None) -> str | None:
        return None if None in parts else "".join(filter(None, parts))

    project = first("SYSTEM_TEAMPROJECT")
    lines = [
        ("Repository", first("GITHUB_REPOSITORY", "BUILD_REPOSITORY_NAME", "CI_PROJECT_PATH")),
        (
            "Branch",
            first(
                "GITHUB_HEAD_REF",
                "GITHUB_REF_NAME",
                "BUILD_SOURCEBRANCHNAME",
                "CI_COMMIT_REF_NAME",
                "BRANCH_NAME",
            ),
        ),
        ("Commit", first("GITHUB_SHA", "BUILD_SOURCEVERSION", "CI_COMMIT_SHA", "GIT_COMMIT")),
        (
            "Build",
            join(
                first("GITHUB_SERVER_URL"),
                "/",
                first("GITHUB_REPOSITORY"),
                "/actions/runs/",
                first("GITHUB_RUN_ID"),
            )
            or join(
                first("SYSTEM_COLLECTIONURI"),
                project and project.replace(" ", "%20"),
                "/_build/results?buildId=",
                first("BUILD_BUILDID"),
            )
            or first("CI_JOB_URL", "BUILD_URL"),
        ),
        ("System", f"{platform.system()} {platform.release()}, {platform.machine()}".strip(" ,")),
        ("Runtime", f"{platform.python_implementation()} {platform.python_version()}"),
    ]
    return [(name, value) for name, value in lines if value]


def shorten_paths(text: str, root: str | None) -> str:
    """A full path says nothing to somebody else, and can hold the name of a person."""
    return text.replace(root, "") if root else text


@cache
def find_root(folder: str) -> str | None:
    """The folder of the repository, with the separator at its end. In a worktree, .git is a file."""
    for parent in (Path(folder), *Path(folder).parents):
        if (parent / ".git").exists():
            return f"{str(parent).rstrip(os.sep)}{os.sep}"
    return None


def _short_name(suite: str) -> str:
    """Keeps the last part of "Shop.CartTests", and "test_cart.TestCart" of "tests/test_cart.py::TestCart"."""
    file, *classes = suite.split("::")
    if classes or file.endswith(".py"):
        return ".".join([file.rpartition("/")[2].removesuffix(".py"), *classes])
    return suite if " " in suite else suite.rpartition(".")[2]


def _lines(text: str) -> str:
    return text.replace("\r\n", "\n").replace("\r", "\n").strip()


def _code(value: str) -> str:
    return f"`{' '.join(clean(value).splitlines()).replace('`', chr(39))}`"
