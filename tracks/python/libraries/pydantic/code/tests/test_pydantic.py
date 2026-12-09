"""Tests: coercion, constraints and cross-field validation.

Module: python/libraries/pydantic (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

import pytest

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))

pydantic = pytest.importorskip("pydantic")


def test_strings_are_coerced_and_total_computed() -> None:
    Order = load("examples", "ex01_models.py")["Order"]
    assert Order(id=1, items=[{"name": "a", "price": "2.5", "qty": "2"}]).total == 5.0


def test_invalid_items_are_rejected() -> None:
    ns = load("examples", "ex01_models.py")
    with pytest.raises(pydantic.ValidationError):
        ns["Order"](id=1, items=[])
    with pytest.raises(pydantic.ValidationError):
        ns["Item"](name="a", price=0)


def test_period_requires_ordered_dates() -> None:
    Period = load("examples", "ex01_models.py")["Period"]
    Period(start="2026-01-01", end="2026-01-02")
    with pytest.raises(pydantic.ValidationError):
        Period(start="2026-01-02", end="2026-01-01")
