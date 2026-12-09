"""Example: parameterized queries, JOIN instead of N+1, and a transaction.

Module: python/20-databases (advanced)
Tests: uv run pytest -k sqlite
"""

import sqlite3


def connect() -> sqlite3.Connection:
    conn = sqlite3.connect(":memory:")
    conn.execute("PRAGMA foreign_keys = ON")
    conn.executescript(
        """
        CREATE TABLE authors (id INTEGER PRIMARY KEY, name TEXT NOT NULL);
        CREATE TABLE books (id INTEGER PRIMARY KEY, title TEXT NOT NULL,
                            author_id INTEGER NOT NULL REFERENCES authors(id));
        """
    )
    return conn


def books_by_author(conn: sqlite3.Connection) -> dict[str, list[str]]:
    """One JOIN instead of one query per author (the N+1 problem)."""
    rows = conn.execute(
        "SELECT a.name, b.title FROM authors a JOIN books b ON b.author_id = a.id ORDER BY a.name, b.title"
    )
    result: dict[str, list[str]] = {}
    for name, title in rows:
        result.setdefault(name, []).append(title)
    return result


if __name__ == "__main__":
    conn = connect()
    conn.execute("INSERT INTO authors VALUES (1, 'Ann')")
    conn.execute("INSERT INTO books (title, author_id) VALUES (?, ?)", ("B", 1))
    print(books_by_author(conn))
