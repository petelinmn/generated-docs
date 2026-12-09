"""Tests: control flow, defaults, closures and pattern matching.

Module: python/03-control-flow-and-functions (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_late_binding_captures_the_variable_not_the_value() -> None:
    module = load("examples", "ex01_late_binding.py")
    assert module["late_binding"]() == [2, 2, 2]
    assert module["early_binding"]() == [0, 1, 2]


def test_mutable_default_is_shared_between_calls() -> None:
    module = load("examples", "ex02_mutable_default.py")
    assert module["append_bad"](1) == [1]
    assert module["append_bad"](2) == [1, 2]       # the first call leaked into the second
    assert module["append_good"](1) == [1]
    assert module["append_good"](2) == [2]


def test_classify_covers_all_branches() -> None:
    classify = load("solutions", "sol01_classify.py")["classify"]
    assert [classify(n) for n in (-1, 0, 2, 3)] == ["negative", "zero", "even", "odd"]


def test_total_accepts_any_number_of_arguments() -> None:
    total = load("solutions", "sol02_total.py")["total"]
    assert total(1, 2, 3) == 6
    assert total() == 0


def test_match_schema_describes_events() -> None:
    describe = load("solutions", "sol04_match_schema.py")["describe"]
    assert describe({"type": "click", "x": 1, "y": 2}) == "click at 1,2"
    assert describe({"type": "key", "key": "a"}) == "key a"
    assert describe({"type": "scroll"}) == "unknown event scroll"
    assert describe(5) == "not an event"
