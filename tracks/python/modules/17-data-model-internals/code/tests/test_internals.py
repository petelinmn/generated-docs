"""Tests: descriptors, delegation and weak references.

Module: python/17-data-model-internals (level 6)
Run: uv run pytest
"""

import gc
import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_typed_descriptor_validates() -> None:
    Person = load("examples", "ex01_descriptor.py")["Person"]
    p = Person("Ann", 30)
    assert (p.name, p.age) == ("Ann", 30)
    try:
        p.age = "old"
    except TypeError:
        assert p.age == 30
        return
    raise AssertionError("TypeError expected")


def test_proxy_delegates_and_logs() -> None:
    ns = load("examples", "ex01_descriptor.py")
    proxy = ns["LoggingProxy"](ns["Person"]("Bob", 5))
    assert proxy.name == "Bob"
    assert proxy.log == ["name"]


def test_weak_cache_returns_same_object_while_alive() -> None:
    WeakCache = load("solutions", "sol03_weak_cache.py")["WeakCache"]
    cache = WeakCache()
    first = cache.get("a")
    assert cache.get("a") is first
    assert len(cache) == 1


def test_weak_cache_forgets_unreferenced_objects() -> None:
    WeakCache = load("solutions", "sol03_weak_cache.py")["WeakCache"]
    cache = WeakCache()
    obj = cache.get("a")
    del obj
    gc.collect()
    assert len(cache) == 0
