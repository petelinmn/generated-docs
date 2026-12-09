"""Tests: chaining, context managers, rollback and exception groups.

Module: python/06-exceptions-and-context-managers (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_chaining_keeps_cause() -> None:
    ns = load("examples", "ex01_chaining.py")
    try:
        ns["parse_port"]("abc")
    except ns["ConfigError"] as err:
        assert isinstance(err.__cause__, ValueError)
    else:
        raise AssertionError("ConfigError expected")


def test_context_managers_record_events() -> None:
    ns = load("examples", "ex02_context_managers.py")
    log: list[str] = []
    with ns["Recorder"](log):
        pass
    assert log == ["enter", "exit:None"]
    log2: list[str] = []
    try:
        with ns["recorder"](log2):
            raise KeyError("x")
    except KeyError:
        pass
    assert log2 == ["enter", "exit"]


def test_safe_int() -> None:
    safe_int = load("solutions", "sol01_safe_parse.py")["safe_int"]
    assert safe_int("12") == 12
    assert safe_int("x") is None
    assert safe_int("x", 0) == 0
    assert safe_int(None) is None


def test_transaction_rolls_back_on_error() -> None:
    Transaction = load("solutions", "sol03_transaction.py")["Transaction"]
    store = {"a": 1}
    try:
        with Transaction(store) as tx:
            tx["a"] = 2
            raise RuntimeError("boom")
    except RuntimeError:
        pass
    assert store == {"a": 1}
    with Transaction(store) as tx:
        tx["b"] = 3
    assert store == {"a": 1, "b": 3}


def test_validate_collects_all_errors() -> None:
    validate = load("solutions", "sol04_validate_all.py")["validate"]
    validate({"name": "Ann", "age": 3})
    try:
        validate({"name": "", "age": -1})
    except ExceptionGroup as group:
        assert len(group.exceptions) == 2
    else:
        raise AssertionError("ExceptionGroup expected")
