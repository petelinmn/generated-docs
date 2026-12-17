# Task 03: each problem is shown on the original query and checked on the fixed one.
import helpers

SCHEMA = """
CREATE TABLE customers (id INTEGER PRIMARY KEY, name TEXT NOT NULL);
CREATE TABLE orders (id INTEGER PRIMARY KEY, customer_id INTEGER NOT NULL, total_cents INTEGER NOT NULL, created_at TEXT NOT NULL);
CREATE INDEX idx_orders_created ON orders (created_at, id);
INSERT INTO customers VALUES (1, 'Ann'), (2, 'Bob');
"""

START = "9999-12-31T23:59:59"
FIRST_PAGE = {"after_created": START, "after_id": 10**9}


def database(count=8):
    db = helpers.connect(SCHEMA)
    for i in range(count):
        db.execute("INSERT INTO orders VALUES (?, ?, ?, ?)", (i + 1, i % 2 + 1, 100 * (i + 1), f"2026-01-15T10:{i:02d}:00"))
    db.execute("INSERT INTO orders VALUES (100, 1, 1, '2026-01-14T23:59:59'), (101, 1, 1, '2026-01-16T00:00:00')")
    return db


def plan(db, sql, params):
    return " | ".join(row[3] for row in db.execute("EXPLAIN QUERY PLAN " + sql, params))


def test_the_function_on_the_column_prevents_the_index_range():
    db = database()
    before = plan(db, helpers.sql("original", "orders_of_the_day"), {"day": "2026-01-15", "size": 3, "offset": 0})
    after = plan(db, helpers.sql("fixed", "orders_of_the_day"), {"day": "2026-01-15", **FIRST_PAGE, "size": 3})
    assert "SEARCH o" not in before
    assert "SEARCH o USING" in after and "idx_orders_created" in after


def test_both_queries_return_the_day_and_nothing_else():
    db = database()
    original = db.execute(helpers.sql("original", "orders_of_the_day"), {"day": "2026-01-15", "size": 100, "offset": 0}).fetchall()
    fixed = db.execute(helpers.sql("fixed", "orders_of_the_day"), {"day": "2026-01-15", **FIRST_PAGE, "size": 100}).fetchall()
    assert [row[0] for row in original] == [row[0] for row in fixed] == [8, 7, 6, 5, 4, 3, 2, 1]


def test_offset_paging_repeats_a_row_when_a_new_order_arrives():
    db = database()
    original = helpers.sql("original", "orders_of_the_day")
    first = db.execute(original, {"day": "2026-01-15", "size": 3, "offset": 0}).fetchall()
    db.execute("INSERT INTO orders VALUES (200, 2, 5, '2026-01-15T23:00:00')")
    second = db.execute(original, {"day": "2026-01-15", "size": 3, "offset": 3}).fetchall()
    assert first[-1][0] in [row[0] for row in second]


def test_keyset_paging_has_no_repeats_and_no_gaps():
    db = database()
    fixed = helpers.sql("fixed", "orders_of_the_day")
    first = db.execute(fixed, {"day": "2026-01-15", **FIRST_PAGE, "size": 3}).fetchall()
    db.execute("INSERT INTO orders VALUES (200, 2, 5, '2026-01-15T23:00:00')")
    last = first[-1]
    second = db.execute(fixed, {"day": "2026-01-15", "after_created": last[3], "after_id": last[0], "size": 3}).fetchall()
    assert [row[0] for row in first] == [8, 7, 6]
    assert [row[0] for row in second] == [5, 4, 3]


def test_equal_timestamps_are_ordered_by_id():
    db = database(0)
    db.executemany("INSERT INTO orders VALUES (?, 1, 1, '2026-01-15T10:00:00')", [(1,), (2,), (3,)])
    rows = db.execute(helpers.sql("fixed", "orders_of_the_day"), {"day": "2026-01-15", **FIRST_PAGE, "size": 2}).fetchall()
    assert [row[0] for row in rows] == [3, 2]
    next_page = db.execute(
        helpers.sql("fixed", "orders_of_the_day"),
        {"day": "2026-01-15", "after_created": rows[-1][3], "after_id": rows[-1][0], "size": 2},
    ).fetchall()
    assert [row[0] for row in next_page] == [1]
