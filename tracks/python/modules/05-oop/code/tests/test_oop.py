"""Tests: dataclass vectors, mixins, accounts and registries.

Module: python/05-oop (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_vector_operations() -> None:
    Vector = load("examples", "ex01_vector.py")["Vector"]
    assert Vector(1, 2) + Vector(3, 4) == Vector(4, 6)
    assert Vector(1, 2) * 2 == Vector(2, 4)
    assert abs(Vector(3, 4)) == 5


def test_frozen_vector_rejects_assignment() -> None:
    Vector = load("examples", "ex01_vector.py")["Vector"]
    v = Vector(1, 2)
    try:
        v.x = 5
    except AttributeError:
        return
    raise AssertionError("frozen dataclass must reject assignment")


def test_mixins_follow_mro() -> None:
    Service = load("examples", "ex02_mixins.py")["Service"]
    assert Service().describe() == ["Service", "Log", "Cache", "Base"]


def test_account_rules() -> None:
    ns = load("solutions", "sol01_account.py")
    acc = ns["Account"](10)
    acc.deposit(5)
    acc.withdraw(3)
    assert acc.balance == 12
    for bad, exc in ((lambda: acc.deposit(0), ValueError), (lambda: acc.withdraw(100), ns["InsufficientFunds"])):
        try:
            bad()
        except exc:
            continue
        raise AssertionError("expected failure")


def test_registry_collects_subclasses() -> None:
    Plugin = load("solutions", "sol04_registry.py")["Plugin"]
    assert set(Plugin.registry) == {"csv", "js"}
