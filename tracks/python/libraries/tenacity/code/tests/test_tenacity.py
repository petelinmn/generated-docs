"""Tests: retries until success and gives up after the limit.

Module: python/libraries/tenacity (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pytest.importorskip("tenacity")


def test_succeeds_after_two_failures() -> None:
    read, state = load("examples", "ex01_retry.py")["flaky_reader"](2)
    assert read() == "data" and state["calls"] == 3


def test_reraises_after_third_failure() -> None:
    read, state = load("examples", "ex01_retry.py")["flaky_reader"](5)
    with pytest.raises(OSError):
        read()
    assert state["calls"] == 3
