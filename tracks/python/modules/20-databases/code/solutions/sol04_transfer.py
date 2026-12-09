"""Solution: exercise 4, money transfer with checks inside one transaction.

Module: python/20-databases (exercises)
Tests: uv run pytest -k transfer
"""

import sqlite3


class TransferError(Exception):
    pass


def make_bank() -> sqlite3.Connection:
    conn = sqlite3.connect(":memory:")
    conn.execute("CREATE TABLE accounts (id INTEGER PRIMARY KEY, balance INTEGER NOT NULL CHECK (balance >= 0))")
    conn.executemany("INSERT INTO accounts VALUES (?, ?)", [(1, 100), (2, 50)])
    conn.commit()
    return conn


def transfer(conn: sqlite3.Connection, source: int, target: int, amount: int) -> None:
    if amount <= 0:
        raise TransferError("amount must be positive")
    try:
        with conn:                      # commit on success, rollback on any exception
            conn.execute("UPDATE accounts SET balance = balance - ? WHERE id = ?", (amount, source))
            cursor = conn.execute("UPDATE accounts SET balance = balance + ? WHERE id = ?", (amount, target))
            if cursor.rowcount != 1:
                raise TransferError("unknown target account")
    except sqlite3.IntegrityError as exc:   # the CHECK constraint rejects overdrafts
        raise TransferError("insufficient funds") from exc


def balances(conn: sqlite3.Connection) -> dict[int, int]:
    return dict(conn.execute("SELECT id, balance FROM accounts"))


if __name__ == "__main__":
    bank = make_bank()
    transfer(bank, 1, 2, 30)
    print(balances(bank))
