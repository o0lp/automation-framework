"""Runs the cases of the spec folder, which every language must pass."""

import json
import re
from pathlib import Path

from softly_automation import TestCaseResult, TestOutcome

SPEC = Path(__file__).parents[2] / "spec"


def read(name):
    return json.loads((SPEC / f"{name}.json").read_text("utf-8"))


def to_results(items):
    return [TestCaseResult(**{**item, "outcome": TestOutcome(item["outcome"])}) for item in items]


def neutral(text):
    text = re.sub(r"\*\*Reported:\*\* .*", "**Reported:** {time}", text)
    return re.sub(r"(## Environment\n\n)(?:- .*\n?)+", r"\1{environment}\n", text).split("\n")


def to_tree(element):
    """An element as [name, attributes, text or children]."""
    children = [to_tree(child) for child in element]
    return [element.tag, dict(element.attrib), children or element.text or ""]
