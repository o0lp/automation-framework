import re

import fetchly
import pytest
import softly
import waitr
from spec import neutral, read, to_results, to_tree

from softly_automation import (
    Budget,
    CoverageEvidence,
    TestRecorder,
    TestReport,
    check_budgets,
    coverage_to_markdown,
    coverage_to_results,
    to_junit,
    to_markdown,
)
from softly_automation._bug_reports import environment
from softly_automation._runner import merge_retry


def name(case):
    return case.get("name") if isinstance(case, dict) else None


@pytest.mark.parametrize("case", read("reports"), ids=name)
def test_report(case):
    report = TestReport(case["title"], to_results(case["results"]), case.get("fail_on_flaky", False))
    assert report.exit_code == case["exit_code"]
    assert neutral(to_markdown(report)) == case["markdown"]
    assert to_tree(to_junit(report)) == case["junit"]


@pytest.mark.parametrize("case", read("budgets"))
def test_budget(case):
    budget, measured = Budget(**case["budget"]), case["measured"]
    [result] = check_budgets("S", [budget], {} if measured is None else {budget.name: float(measured)})
    assert (result.outcome, result.message) == (case["outcome"], case["message"])


def test_coverage(tmp_path):
    case, results = read("coverage"), []
    for test in case["tests"]:
        evidence = CoverageEvidence()
        for fact in test["facts"]:
            evidence.add(*fact)
        evidence.save(test["id"], tmp_path)
        results += to_results(
            {"suite": "S", "name": "T", "id": test["id"], "outcome": outcome} for outcome in test["outcomes"]
        )
    passed = CoverageEvidence.read_passed(tmp_path, results)
    items = [item for kind, names in case["wanted"] for item in passed.check(kind, names)]
    assert coverage_to_markdown(items).split("\n") == case["markdown"]
    failures = [f"{it.suite}: {it.name}: {it.message}" for it in coverage_to_results(items)]
    assert failures == case["failures"]


@pytest.mark.parametrize("case", read("environments"))
def test_environment(case):
    lines = environment(case["variables"])
    assert [list(line) for line in lines[:-2]] == case["lines"]
    assert [line[0] for line in lines[-2:]] == ["System", "Runtime"]


@pytest.mark.parametrize("case", read("retries"), ids=name)
def test_retry(case):
    merged = merge_retry(to_results(case["first"]), to_results(case["again"]))
    assert [[it.name, it.outcome, it.attempts, it.message] for it in merged] == case["merged"]


def test_recording():
    case = read("recording")
    with softly.soft_scope() as log:
        with TestRecorder(log):
            for action in case["actions"]:
                for _ in range(action.get("times", 1)):
                    act(action)
        act(case["actions"][0])  # Nothing is recorded after the end.
        report = log.bug_report()
    assert log.steps == case["steps"]
    sections = report[report.index("## Waits that failed") : report.index("## Environment")].strip()
    sections = re.sub(r"after [\d.]+ m?s", "after {time}", sections).replace("LookupError:", "{type}:")
    assert sections.split("\n") == case["sections"]


def act(action):
    if send := action.get("send"):
        body = send["answer"]["json"].encode()
        headers = (("Content-Type", "application/json"), ("Content-Length", str(len(body))))
        reply = fetchly.Reply(send["answer"]["status"], body, headers)
        client = fetchly.Client("https://shop.test/", transport=lambda *_: reply)
        headers = {"Authorization": f"Bearer {send['token']}"} if "token" in send else {}
        client.request(send["method"], send["path"], headers=headers)
        return

    def condition():
        if action["ends"] == "stops with an error":
            raise LookupError("broken")
        return action.get("value", "")

    def until(_):
        return action["ends"] == "succeeds"

    try:
        waitr.wait_until(condition, 0, until=until, description=action["wait"])
    except (LookupError, waitr.WaitTimeoutError):
        pass
