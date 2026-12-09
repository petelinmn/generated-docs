"""Tests: closures, rate limiting, validation and TTL cache with a fake clock.

Module: python/10-decorators-and-closures (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


class FakeClock:
    def __init__(self) -> None:
        self.now = 0.0

    def __call__(self) -> float:
        return self.now


def test_counters_are_independent() -> None:
    make_counter = load("examples", "ex01_closure.py")["make_counter"]
    a, b = make_counter(), make_counter(10)
    assert (a(), a(), b()) == (1, 2, 11)


def test_rate_limit_blocks_then_recovers() -> None:
    rate_limit = load("solutions", "sol02_decorators.py")["rate_limit"]
    clock = FakeClock()

    @rate_limit(2, 10, clock=clock)
    def ping() -> str:
        return "ok"

    assert ping() == "ok" and ping() == "ok"
    try:
        ping()
    except RuntimeError:
        pass
    else:
        raise AssertionError("limit expected")
    clock.now = 10
    assert ping() == "ok"


def test_validate_args_rejects_bad_value() -> None:
    validate_args = load("solutions", "sol02_decorators.py")["validate_args"]

    @validate_args(x=lambda v: v > 0)
    def root(x: int) -> int:
        return x

    assert root(2) == 2
    try:
        root(-1)
    except ValueError:
        return
    raise AssertionError("ValueError expected")


def test_ttl_cache_expires() -> None:
    ttl_cache = load("solutions", "sol02_decorators.py")["ttl_cache"]
    clock, calls = FakeClock(), []

    @ttl_cache(5, clock=clock)
    def square(x: int) -> int:
        calls.append(x)
        return x * x

    assert square(3) == 9 and square(3) == 9
    assert calls == [3]
    clock.now = 6
    square(3)
    assert calls == [3, 3]
