"""Tests: JOIN reports and atomic transfers on in-memory SQLite.

Module: python/20-databases (level 6)
Run: uv run pytest
"""

import runpy
from pathlib import Path

CODE = Path(__file__).resolve().parents[1]


def load(kind: str, name: str) -> dict:
    return runpy.run_path(str(CODE / kind / name))


def test_books_grouped_by_author_with_one_query() -> None:
    ns = load("examples", "ex01_sqlite.py")
    conn = ns["connect"]()
    conn.executemany("INSERT INTO authors VALUES (?, ?)", [(1, "Ann"), (2, "Bob")])
    conn.executemany("INSERT INTO books (title, author_id) VALUES (?, ?)", [("B", 1), ("A", 1), ("C", 2)])
    assert ns["books_by_author"](conn) == {"Ann": ["A", "B"], "Bob": ["C"]}


def test_foreign_key_is_enforced() -> None:
    import sqlite3
    conn = load("examples", "ex01_sqlite.py")["connect"]()
    try:
        conn.execute("INSERT INTO books (title, author_id) VALUES ('x', 99)")
    except sqlite3.IntegrityError:
        return
    raise AssertionError("IntegrityError expected")


def test_transfer_moves_money() -> None:
    ns = load("solutions", "sol04_transfer.py")
    bank = ns["make_bank"]()
    ns["transfer"](bank, 1, 2, 30)
    assert ns["balances"](bank) == {1: 70, 2: 80}


def test_failed_transfer_changes_nothing() -> None:
    ns = load("solutions", "sol04_transfer.py")
    bank = ns["make_bank"]()
    for args in ((1, 2, 500), (1, 99, 10), (1, 2, 0)):
        try:
            ns["transfer"](bank, *args)
        except ns["TransferError"]:
            pass
        else:
            raise AssertionError(f"TransferError expected for {args}")
    assert ns["balances"](bank) == {1: 100, 2: 50}
