"""Tests: protocols, generic classes, typed decorators.

Module: python/09-type-hints (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_protocol_accepts_any_object_with_close() -> None:
    ns = load("examples", "ex01_protocol_generic.py")
    resource = ns["Resource"]()
    ns["close_all"]([resource])
    assert resource.closed is True


def test_generic_stack() -> None:
    stack = load("examples", "ex01_protocol_generic.py")["Stack"]()
    stack.push(1)
    stack.push(2)
    assert stack.pop() == 2


def test_lru_cache_evicts_least_recently_used() -> None:
    cache = load("solutions", "sol03_generic_cache.py")["LruCache"](2)
    cache.put("a", 1)
    cache.put("b", 2)
    cache.get("a")
    cache.put("c", 3)
    assert cache.get("b") is None
    assert cache.get("a") == 1
    assert len(cache) == 2


def test_counted_decorator_counts_and_preserves_name() -> None:
    add = load("solutions", "sol04_typed_decorator.py")["add"]
    assert add(1, 2) == 3
    add(3, 4)
    assert add.calls == 2
    assert add.__name__ == "add"
