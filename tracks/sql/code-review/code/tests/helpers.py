"""Helpers shared by the tests."""
import sqlite3
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent


def sql(kind, name):
    """The text of original/<name>.sql or fixed/<name>.sql."""
    return (ROOT / kind / f"{name}.sql").read_text(encoding="utf-8")


def connect(schema):
    """An in-memory database prepared with the schema and the data."""
    db = sqlite3.connect(":memory:")
    db.executescript(schema)
    return db
