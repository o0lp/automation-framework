import os
import sys
import time

import pytest

from softly_automation import (
    EVIDENCE_DIRECTORY,
    CoverageEvidence,
    TestReport,
    run_program,
    run_pytest,
    write_report,
)

SUITE = """
import os, pathlib, time
import pytest, softly

def test_passes(): pass

@pytest.mark.parametrize("value", ["a::b", "[x]"])
def test_rows(value): pass

class TestCart:
    def test_fails(self):
        password = "hidden"
        softly.verify(2, "the price").is_equal_to(3)

def test_throws(): raise RuntimeError("no stock")

def test_later(): pytest.skip("not yet")

@pytest.mark.xfail(reason="known")
def test_known(): assert False

def test_flaky(attach, evidence):
    evidence.add("Pages", "/cart")
    note = pathlib.Path("ran.txt")
    attach("ran.txt")
    first = not note.exists()
    note.write_text("x")
    assert not first

@pytest.fixture
def broken():
    yield
    raise RuntimeError("left behind")

def test_teardown(broken): pass

def test_crashes():
    if os.environ.get("CRASH"): os._exit(int(os.environ["CRASH"]))

def test_hangs():
    if os.environ.get("HANG"): time.sleep(60)
"""


@pytest.fixture
def suite(tmp_path):
    (tmp_path / "test_shop.py").write_text(SUITE)
    (tmp_path / "pytest.ini").write_text("[pytest]\naddopts = -p no:cacheprovider\n")

    def run(select=None, **options):
        chosen = None if select is None else lambda name: any(part in name for part in select)
        results = run_pytest(["test_shop.py"], tmp_path / "out", cwd=tmp_path, select=chosen, **options)
        return {result.name: result for result in results}

    return run


def test_every_test_has_a_result(suite, tmp_path):
    evidence = tmp_path / "evidence"
    CoverageEvidence.clear(evidence)
    results = suite(processes=3, retries=1, env={EVIDENCE_DIRECTORY: str(evidence)})
    assert {name: str(result.outcome) for name, result in results.items()} == {
        "test_passes": "passed",
        "test_rows[a::b]": "passed",
        "test_rows[[x]]": "passed",
        "test_fails": "failed",
        "test_throws": "failed",
        "test_later": "skipped",
        "test_known": "skipped",
        "test_flaky": "flaky",
        "test_teardown": "failed",
        "test_crashes": "passed",
        "test_hangs": "passed",
    }
    failed = results["test_fails"]
    assert (failed.suite, failed.id) == ("test_shop.py::TestCart", "test_shop.py::TestCart::test_fails")
    assert failed.message == "1 soft assertion(s) failed." and failed.attempts == 2
    assert failed.bug_report.startswith("# TestCart.test_fails: the price (expected 3, but was 2)\n")
    assert "RuntimeError: no stock" in results["test_throws"].bug_report
    assert results["test_throws"].message == "RuntimeError: no stock"
    assert results["test_later"].message == "not yet"
    assert results["test_known"].message == "Failed as expected. known"
    assert results["test_flaky"].attachments == [str(tmp_path / "ran.txt")]
    assert CoverageEvidence.read_passed(evidence, results.values()).names("Pages") == ["/cart"]

    write_report(TestReport("Shop", list(results.values())), tmp_path / "report")
    summary = (tmp_path / "report" / "summary.md").read_text("utf-8")
    assert "**Failed.** 5 passed, 3 failed, 1 flaky, 2 skipped." in summary
    assert "](attachments/001-ran.txt)" in summary and (tmp_path / "report/attachments/001-ran.txt").is_file()
    assert (tmp_path / "report" / "junit.xml").read_text("utf-8").startswith("<?xml")


@pytest.mark.parametrize(
    ("options", "message"),
    [
        ({"env": {"CRASH": "3"}}, "The test process exited with code 3."),
        # The exit code of success, while tests were left.
        ({"env": {"CRASH": "0"}}, "The test process exited with code 0."),
        ({"env": {"HANG": "1"}, "timeout": 5}, "The test process was stopped at its time limit after "),
    ],
)
def test_a_process_that_stops_is_a_failure(suite, options, message):
    results = suite(["test_passes", "test_crashes", "test_hangs"], retries=1, **options)
    assert results["process-1"].outcome == "failed" and results["process-1"].message.startswith(message)
    assert results["test_passes"].outcome == "passed"
    lost = results["test_hangs"]
    assert (lost.outcome, lost.attempts) == ("failed", 0)
    assert lost.message == "No result, because the test process stopped early."


def test_tests_that_pytest_leaves_out(suite, tmp_path):
    (tmp_path / "conftest.py").write_text(
        "def pytest_collection_modifyitems(config, items):\n"
        "    if not config.option.collectonly: items[:] = items[:1]\n"
    )
    results = suite(["test_passes", "test_rows"])
    assert results["test_passes"].outcome == "passed"
    assert results["test_rows[[x]]"].outcome == "skipped"
    assert results["test_rows[[x]]"].message == "The test framework did not run this test."


def test_a_suite_that_uses_xdist(suite):
    results = suite(["test_passes", "test_fails", "test_flaky"], retries=1, arguments=["-n2"])
    assert [str(result.outcome) for result in results.values()].count("failed") == 1
    assert results["test_flaky"].outcome == "flaky" and results["test_flaky"].attachments


def test_a_suite_that_cannot_be_listed(suite, tmp_path):
    (tmp_path / "test_shop.py").write_text("import missing_module")
    with pytest.raises(RuntimeError, match="(?s)exited with code 2.*missing_module"):
        suite()


def test_an_empty_suite_is_not_a_success(suite, tmp_path):
    (tmp_path / "test_shop.py").write_text("")
    results = suite()
    assert not results and TestReport("Shop", []).exit_code == 1


@pytest.mark.parametrize("options", [{"processes": 0}, {"retries": -1}])
def test_wrong_options(suite, options):
    with pytest.raises(ValueError):
        suite(**options)


def python(code, *arguments, **options):
    return run_program([sys.executable, "-c", code, *arguments], **options)


def test_a_program():
    code = (
        "import os,sys; print('é', os.environ.get('A'), 'HOME' in os.environ, sys.stdin.read());"
        "print('bad', file=sys.stderr); sys.exit(4)"
    )
    result = python(code, env={"A": "1", "HOME": None, "PYTHONIOENCODING": "utf-8"})
    assert (result.exit_code, result.timed_out, result.succeeded) == (4, False, False)
    assert (result.output.strip(), result.error.strip()) == ("é 1 False", "bad")
    failure = result.to_test_result("Game", "Self-test")
    assert (failure.message, failure.details) == ("The program exited with code 4.", "é 1 False\nbad")


def test_a_program_that_hangs_is_stopped_with_what_it_started(tmp_path):
    child = f"import time; time.sleep(3); open({str(tmp_path / 'late')!r}, 'w')"
    code = (
        f"import subprocess,sys,time; subprocess.Popen([sys.executable, '-c', {child!r}]);"
        "print('started', flush=True); time.sleep(60)"
    )
    start = time.monotonic()
    result = python(code, timeout=1.5)
    assert result.timed_out and result.exit_code is None and result.output.strip() == "started"
    assert result.to_test_result("A", "B").message.startswith(
        "The program was stopped at its time limit after "
    )
    time.sleep(max(0, start + 4 - time.monotonic()))
    assert not (tmp_path / "late").exists()


def test_a_program_that_leaves_a_process_behind_does_not_block():
    code = (
        "import subprocess,sys; subprocess.Popen([sys.executable, '-c', 'import time; time.sleep(6)']);"
        "print('done')"
    )
    result = python(code)
    assert result.succeeded and result.output.strip() == "done" and result.duration < 5


def test_only_the_end_of_much_output_is_kept():
    result = python("print('x' * 300_000 + 'end', end='')", max_output_characters=10)
    assert result.output == "xxxxxxxend"
    long = python("import sys; print('x' * 9000); sys.exit(1)").to_test_result("A", "B")
    assert long.details == "..." + "x" * 4000


def test_a_result_file(tmp_path):
    write = "import sys; open(sys.argv[1], 'w').write(sys.argv[2])"
    result = python(write, "out/a.json", '{"Memory": 5}', cwd=tmp_path, result_file="out/a.json")
    assert result.read_result_file() == {"Memory": 5} and result.result_file == tmp_path / "out" / "a.json"
    # The file of the run before must never count.
    with pytest.raises(ValueError, match="did not write its result file"):
        python("", cwd=tmp_path, result_file="out/a.json").read_result_file()
    with pytest.raises(ValueError, match="is not valid"):
        python(write, "out/a.json", "{", cwd=tmp_path, result_file="out/a.json").read_result_file()
    with pytest.raises(TypeError):
        python("").read_result_file()


def test_a_program_that_cannot_start_and_wrong_limits():
    with pytest.raises(OSError):
        run_program([os.path.join("missing", "program")])
    for options in ({"timeout": 0}, {"timeout": float("nan")}, {"max_output_characters": 0}):
        with pytest.raises(ValueError):
            python("", **options)
