import pytest

from softly_automation import CoverageEvidence, TestRecorder
from softly_automation._bug_reports import find_report, find_root, shorten_paths

SHOP = """
import fetchly, pytest, waitr
from softly import verify

reply = fetchly.Reply(500, b"no stock", (("Content-Type", "text/plain"),))
shop = fetchly.Client("https://shop.test/", transport=lambda *_: reply)

@pytest.fixture
def signed_in():
    shop.post("login", json={"password": "hidden"})

def test_order(signed_in):
    waitr.wait_until(lambda: True, 1, description="the shop to open")
    verify(shop.get("orders").status).is_equal_to(200)

def test_next():
    verify(1).is_equal_to(2)
"""


def test_a_failed_test_shows_its_requests_and_waits(pytester):
    pytester.makepyfile(test_shop=SHOP)
    text = pytester.runpytest_subprocess().stdout.str()
    first, second = text.split("test_shop.test_next", 1)
    for part in (
        "1. Send `POST https://shop.test/login`. The answer is 500 Internal Server Error.",
        "2. Wait for the shop to open. This succeeds.",
        "3. Send `GET https://shop.test/orders`.",
        "## Last request and its response",
        "## Second to last request",
        "curl 'https://shop.test/orders'",
    ):
        assert part in first
    assert "hidden" not in text and "shop.test/" not in second.partition("BUG REPORT")[0]


@pytest.mark.parametrize("off", ["env", "class"])
def test_recording_can_be_switched_off(pytester, monkeypatch, off):
    if off == "env":
        monkeypatch.setenv("SOFTLY_BUG_REPORTS", "false")
    else:
        pytester.makeconftest(
            "import softly_automation\nsoftly_automation.TestRecorder.enabled = False\n"
            "def pytest_configure(): pass"
        )
    pytester.makepyfile(test_shop=SHOP)
    result = pytester.runpytest_subprocess()
    result.assert_outcomes(failed=2)
    assert "no stock" not in result.stdout.str()
    assert TestRecorder.enabled is None


def test_evidence_that_cannot_be_read(tmp_path):
    for content in ("not json", "{}", '{"Test": "a", "Facts": []}'):
        (tmp_path / "1.evidence.json").write_text(content)
        with pytest.raises(ValueError, match="is not valid"):
            CoverageEvidence.read_passed(tmp_path, [])
    CoverageEvidence.clear(tmp_path)
    evidence = CoverageEvidence()
    with pytest.raises(ValueError):
        evidence.add("Pages", " ")
    evidence.save("without a folder")
    assert not list(tmp_path.iterdir())


def test_half_a_report_is_no_report():
    start = "===== BUG REPORT: copy everything below this line ====="
    assert find_report(f"log {start}\r\n# A\r\n===== END OF BUG REPORT ===== more") == "# A"
    assert find_report(f"{start} # half") is None and find_report(None) is None


def test_paths_start_in_the_repository(tmp_path):
    (tmp_path / ".git").write_text("gitdir: elsewhere")
    (tmp_path / "src").mkdir()
    root = find_root(str(tmp_path / "src"))
    assert shorten_paths(f"File {tmp_path / 'src' / 'a.py'}", root) in ("File src/a.py", "File src\\a.py")
    assert shorten_paths("a", None) == "a"
