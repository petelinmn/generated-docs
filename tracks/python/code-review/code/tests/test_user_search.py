# Task 08: each problem is shown on the original code and checked on the fixed one.
import sqlite3
from contextlib import closing

import pytest

from fixed import user_search as new
from original import user_search as old


@pytest.fixture
def db(tmp_path):
    path = str(tmp_path / "u.db")
    with closing(sqlite3.connect(path)) as c, c:
        c.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT, email TEXT, deleted INT)")
        c.executemany("INSERT INTO users(name, email, deleted) VALUES (?, ?, ?)", [
            ("Ann", "ann@x", 0), ("Bob", "bob@x", 1), ("100%", "p@x", 0),
        ])
    return path


def names(rows):
    return [name for _, name in rows]


def test_first_page_is_skipped(db):
    assert old.search_users(db, "Ann", page=1) == []
    assert names(new.search_users(db, "Ann", page=1)) == ["Ann"]


def test_injection(db):
    assert len(old.search_users(db, "' OR 1=1 --", page=0)) == 3
    assert new.search_users(db, "' OR 1=1 --", page=1) == []


def test_percent_is_a_wildcard(db):
    assert len(old.search_users(db, "%", page=0)) >= 2
    assert names(new.search_users(db, "%", page=1)) == ["100%"]


def test_deleted_user_found_by_email(db):
    assert names(old.search_users(db, "bob@x", page=0)) == ["Bob"]
    assert new.search_users(db, "bob@x", page=1) == []


def test_apostrophe(db):
    with pytest.raises(sqlite3.OperationalError):
        old.search_users(db, "O'Brien", page=0)
    assert new.search_users(db, "O'Brien", page=1) == []
