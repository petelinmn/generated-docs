"""Tests: bounded concurrency, timeouts and queue pipelines.

Module: python/14-asyncio (level 6)
Run: uv run pytest
"""

import asyncio
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_gather_limited_respects_limit_and_keeps_order() -> None:
    ns = load("examples", "ex01_bounded.py")
    jobs = [(0.01, "a"), (0.01, "b"), (0.01, "c"), (0.01, "d")]
    results, peak = asyncio.run(ns["gather_limited"](jobs, 2))
    assert results == ["a", "b", "c", "d"]
    assert peak == 2


def test_timeout_is_reported() -> None:
    with_timeout = load("examples", "ex01_bounded.py")["with_timeout"]
    assert asyncio.run(with_timeout(1.0, 0.01)) == "timeout"
    assert asyncio.run(with_timeout(0.0, 1.0)) == "done"


def test_queue_pipeline_processes_everything() -> None:
    pipeline = load("solutions", "sol04_pipeline.py")["pipeline"]
    assert asyncio.run(pipeline([1, 2, 3, 4, 5])) == [1, 4, 9, 16, 25]
    assert asyncio.run(pipeline([])) == []
