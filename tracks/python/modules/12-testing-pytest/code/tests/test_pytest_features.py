"""Tests: parametrize, fixtures with cleanup, monkeypatch and a contract test.

Module: python/12-testing-pytest (level 6)
Run: uv run pytest
"""

import runpy
from datetime import datetime
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]
example = runpy.run_path(str(CODE / "examples" / "ex01_testable.py"))
contract = runpy.run_path(str(CODE / "solutions" / "sol04_contract.py"))


@pytest.mark.parametrize(
    ("text", "expected"),
    [("Hello World", "hello-world"), ("  a   b ", "a-b"), ("", "")],
)
def test_slugify(text: str, expected: str) -> None:
    assert example["slugify"](text) == expected


@pytest.fixture
def workdir(tmp_path: Path):
    folder = tmp_path / "work"
    folder.mkdir()
    yield folder                        # teardown would go after the yield
    assert folder.exists()


def test_fixture_provides_a_clean_folder(workdir: Path) -> None:
    assert list(workdir.iterdir()) == []


def test_data_dir_reads_environment(monkeypatch: pytest.MonkeyPatch) -> None:
    monkeypatch.setenv("APP_DATA_DIR", "/tmp/x")
    assert example["data_dir"]() == "/tmp/x"
    monkeypatch.delenv("APP_DATA_DIR")
    assert example["data_dir"]() == "/var/lib/app"


def test_greeting_with_explicit_time() -> None:
    assert example["greeting"](datetime(2026, 1, 1, 9)) == "Good morning"
    assert example["greeting"](datetime(2026, 1, 1, 15)) == "Good day"


@pytest.fixture(params=["ListStore", "DictStore"])
def store(request):
    return contract[request.param]()


def test_contract_put_overwrites_and_get_misses(store) -> None:
    store.put("a", 1)
    store.put("a", 2)
    assert store.get("a") == 2
    assert store.get("missing") is None
