"""Tests: generators, iterables, windows and pipelines.

Module: python/07-iterators-and-generators (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_generator_is_exhausted_after_one_pass() -> None:
    countdown = load("examples", "ex01_generators.py")["countdown"]
    gen = countdown(3)
    assert list(gen) == [3, 2, 1]
    assert list(gen) == []


def test_iterable_can_be_looped_twice() -> None:
    Playlist = load("examples", "ex02_iterable.py")["Playlist"]
    pl = Playlist("a", "b")
    assert list(pl) == list(pl) == ["a", "b"]
    assert len(pl) == 2


def test_fib_and_window() -> None:
    ns = load("solutions", "sol01_fib_window.py")
    from itertools import islice
    assert list(islice(ns["fib"](), 8)) == [0, 1, 1, 2, 3, 5, 8, 13]
    assert list(ns["window"](range(5), 3)) == [(0, 1, 2), (1, 2, 3), (2, 3, 4)]
    assert list(ns["window"]([1], 3)) == []


def test_log_pipeline_is_lazy_and_filters() -> None:
    ns = load("solutions", "sol04_log_pipeline.py")
    logs = ["INFO a", "ERROR b", "ERROR c"]
    assert list(ns["messages"](ns["only"]("ERROR", ns["parse"](logs)))) == ["b", "c"]
