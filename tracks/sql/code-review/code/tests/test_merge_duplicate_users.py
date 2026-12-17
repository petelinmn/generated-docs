# Task 02: each problem is shown on the original query and checked on the fixed one.
import sqlite3

import helpers
import pytest

SCHEMA = """
PRAGMA foreign_keys = ON;
CREATE TABLE users (id INTEGER PRIMARY KEY, email TEXT, created_at TEXT NOT NULL);
CREATE TABLE orders (id INTEGER PRIMARY KEY, user_id INTEGER NOT NULL REFERENCES users(id));
INSERT INTO users VALUES
  (1, 'ann@x.com', '2026-03-01'), (2, 'Ann@x.com', '2026-01-01'), (3, NULL, '2026-02-01'),
  (4, NULL, '2026-02-02'), (5, 'bob@x.com', '2026-02-03'), (6, 'bob@x.com', '2026-04-01');
INSERT INTO orders VALUES (1, 1), (2, 2), (3, 3), (4, 4), (5, 6);
"""


def database(foreign_keys=True):
    db = helpers.connect(SCHEMA)
    db.execute(f"PRAGMA foreign_keys = {'ON' if foreign_keys else 'OFF'}")
    return db


def users(db):
    return [row[0] for row in db.execute("SELECT id FROM users ORDER BY id")]


def test_the_original_deletes_users_without_an_email_and_keeps_case_duplicates():
    db = database(foreign_keys=False)
    db.executescript(helpers.sql("original", "merge_duplicate_users"))
    # 4 is a user without an email; 1 and 2 differ only in case and both stay; 5 is kept because it has the smaller id
    assert users(db) == [1, 2, 3, 5]


def test_the_original_breaks_the_foreign_key():
    db = database()
    with pytest.raises(sqlite3.IntegrityError):
        db.executescript(helpers.sql("original", "merge_duplicate_users"))


def test_the_original_keeps_the_smaller_id_not_the_older_user():
    for kind, kept in (("original", 7), ("fixed", 8)):
        db = database(foreign_keys=False)
        db.execute("INSERT INTO users VALUES (7, 'c@x.com', '2026-05-01'), (8, 'c@x.com', '2026-01-01')")
        db.executescript(helpers.sql(kind, "merge_duplicate_users"))
        assert (7 in users(db)) == (kept == 7) and (8 in users(db)) == (kept == 8)


def test_the_fixed_script_merges_ignoring_case_and_keeps_the_oldest():
    db = database()
    db.executescript(helpers.sql("fixed", "merge_duplicate_users"))
    assert users(db) == [2, 3, 4, 5]


def test_the_orders_move_to_the_kept_user():
    db = database()
    db.executescript(helpers.sql("fixed", "merge_duplicate_users"))
    assert db.execute("SELECT id, user_id FROM orders ORDER BY id").fetchall() == [(1, 2), (2, 2), (3, 3), (4, 4), (5, 5)]
    assert db.execute("PRAGMA foreign_key_check").fetchall() == []


def test_a_second_run_changes_nothing():
    db = database()
    db.executescript(helpers.sql("fixed", "merge_duplicate_users"))
    db.executescript(helpers.sql("fixed", "merge_duplicate_users"))
    assert users(db) == [2, 3, 4, 5]
