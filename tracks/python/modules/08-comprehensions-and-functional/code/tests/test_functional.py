"""Tests: comprehensions, validators and composition.

Module: python/08-comprehensions-and-functional (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_comprehensions() -> None:
    ns = load("examples", "ex01_comprehensions.py")
    assert ns["squares_of_evens"]([1, 2, 3, 4]) == [4, 16]
    assert ns["index_by_length"](["a", "bb", "cc"]) == {1: ["a"], 2: ["bb", "cc"]}


def test_word_frequencies_and_top() -> None:
    ns = load("solutions", "sol01_word_freq.py")
    assert ns["word_frequencies"]("A b a") == {"a": 2, "b": 1}
    assert ns["top_by"]([{"n": 1}, {"n": 5}, {"n": 3}], "n", 2) == [{"n": 5}, {"n": 3}]


def test_validators_as_data() -> None:
    failed = load("solutions", "sol03_pipeline.py")["failed_checks"]
    assert failed("abc", ["non_empty", "is_digit"]) == ["is_digit"]
    assert failed("12", ["non_empty", "is_digit", "short"]) == []


def test_compose_runs_left_to_right() -> None:
    compose = load("solutions", "sol03_pipeline.py")["compose"]
    assert compose(str.strip, str.upper, len)("  hi ") == 2
    assert compose()(7) == 7
