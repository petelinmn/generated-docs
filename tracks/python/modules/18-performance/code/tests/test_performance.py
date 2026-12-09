"""Tests: equivalence of fast and slow variants, memory growth detection.

Module: python/18-performance (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_fast_and_slow_duplicates_agree() -> None:
    ns = load("examples", "ex01_duplicates.py")
    for data in ([], [1], [1, 1], [1, 2, 3, 2, 1, 4], [5, 5, 5, 5]):
        assert sorted(ns["duplicates_slow"](data)) == sorted(ns["duplicates_fast"](data))


def test_fast_duplicates_keep_first_seen_order() -> None:
    fast = load("examples", "ex01_duplicates.py")["duplicates_fast"]
    assert fast([3, 1, 3, 2, 1]) == [3, 1]


def test_leak_is_visible_in_traced_memory() -> None:
    measure = load("solutions", "sol03_leak.py")["measure"]
    assert measure(100, 1000) > 100_000
