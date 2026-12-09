"""Tests: product list and table extraction.

Module: python/libraries/beautifulsoup (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pytest.importorskip("bs4")


def test_products() -> None:
    ns = load("examples", "ex01_parse.py")
    assert ns["products"](ns["HTML"])[0] == {"name": "Tea", "url": "/p/1", "price": 3.5}


def test_table_rows_become_dicts() -> None:
    ns = load("examples", "ex01_parse.py")
    assert ns["table_rows"](ns["HTML"]) == [{"name": "nut", "qty": "10"}, {"name": "bolt", "qty": "4"}]
