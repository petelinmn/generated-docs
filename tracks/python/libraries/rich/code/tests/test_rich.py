"""Tests: rendered table text contains the data.

Module: python/libraries/rich (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pytest.importorskip("rich")


def test_table_contains_rows() -> None:
    text = load("examples", "ex01_table.py")["render_files"]([("a.txt", 10), ("b.txt", 2048)])
    assert "Files" in text and "a.txt" in text and "2048" in text
