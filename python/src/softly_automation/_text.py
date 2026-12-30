"""Writes numbers and texts in the same way as the C# version."""

from __future__ import annotations

import math
import re
from decimal import ROUND_HALF_UP, Decimal


def number(value: float, digits: int = 3, *, fixed: bool = False) -> str:
    """Write a number as the C# version does: rounded half up, as people do, and without zeros at the end."""
    if not math.isfinite(value):
        return "NaN" if math.isnan(value) else "Infinity" if value > 0 else "-Infinity"
    text = f"{Decimal(f'{value:.15g}').quantize(Decimal(1).scaleb(-digits), ROUND_HALF_UP):f}"
    return text if fixed or "." not in text else text.rstrip("0").rstrip(".")


def cell(value: str) -> str:
    """Write a text on one line of Markdown, without a meaning of its own."""
    lines = (line.strip() for line in re.split(r"[\r\n]+", clean(value)))
    return re.sub(r"[\\|<>*_`\[\]]", r"\\\g<0>", " ".join(filter(None, lines)))


_ANSI_CODE = re.compile(r"\x1B\[[0-?]*[ -/]*[@-~]")
_NOT_XML = re.compile(r"[^\t\n\r\x20-\uD7FF\uE000-\uFFFD\U00010000-\U0010FFFF]")


def clean(value: str) -> str:
    """Remove what XML cannot hold, such as the escape codes in colored console output."""
    return _NOT_XML.sub("", _ANSI_CODE.sub("", value))


def fence(text: str) -> str:
    """A fence must be longer than any run of backticks in the text."""
    return "`" * max([3, *(len(run) + 1 for run in re.findall("`{3,}", text))])
