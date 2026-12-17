# Task 01: each problem is shown on the original SQL and checked on the fixed one.
import datetime as dt

import psycopg
import pytest

import helpers

pytestmark = pytest.mark.integration

ORDERS = "CREATE TABLE orders (id integer PRIMARY KEY); INSERT INTO orders VALUES (1), (2);"


def table(make_db, kind):
    db = make_db(ORDERS)
    conn = db.conn()
    conn.execute(helpers.sql(kind, "payments_table"))
    return conn


def test_real_loses_integers_above_two_to_the_24th(make_db):
    conn = table(make_db, "original")
    conn.execute("INSERT INTO payments (order_id, amount) VALUES (1, 16777217)")
    # a 4-byte float has a 24-bit mantissa: the odd number is rounded
    assert conn.execute("SELECT amount::double precision FROM payments").fetchone()[0] == 16777216


def test_numeric_keeps_the_amount(make_db):
    conn = table(make_db, "fixed")
    conn.execute("INSERT INTO payments (order_id, amount, currency) VALUES (1, 16777217.35, 'RUB')")
    assert str(conn.execute("SELECT amount FROM payments").fetchone()[0]) == "16777217.35"


def test_timestamp_silently_drops_the_offset(make_db):
    conn = table(make_db, "original")
    conn.execute("INSERT INTO payments (order_id, paid_at) VALUES (1, '2026-01-01 12:00:00+03')")
    # 12:00 in Moscow is 09:00 UTC, but the offset is thrown away
    assert conn.execute("SELECT paid_at FROM payments").fetchone()[0] == dt.datetime(2026, 1, 1, 12, 0)


def test_timestamptz_stores_the_instant(make_db):
    conn = table(make_db, "fixed")
    conn.execute("INSERT INTO payments (order_id, amount, currency, paid_at) VALUES (1, 10, 'RUB', '2026-01-01 12:00:00+03')")
    assert conn.execute("SELECT paid_at FROM payments").fetchone()[0] == dt.datetime(2026, 1, 1, 9, 0, tzinfo=dt.timezone.utc)


def test_the_original_accepts_garbage(make_db):
    conn = table(make_db, "original")
    conn.execute("INSERT INTO payments (order_id, amount, currency, status) VALUES (999, -5, 'RUB', 'oops')")
    conn.execute("INSERT INTO payments DEFAULT VALUES")
    assert conn.execute("SELECT count(*) FROM payments").fetchone()[0] == 2


@pytest.mark.parametrize(
    "values, error",
    [
        ("(999, 10, 'RUB', 'paid')", psycopg.errors.ForeignKeyViolation),
        ("(1, -5, 'RUB', 'paid')", psycopg.errors.CheckViolation),
        ("(1, 10, 'RUB', 'oops')", psycopg.errors.CheckViolation),
        ("(1, NULL, 'RUB', 'paid')", psycopg.errors.NotNullViolation),
        ("(NULL, 10, 'RUB', 'paid')", psycopg.errors.NotNullViolation),
    ],
)
def test_the_fixed_table_rejects_garbage(make_db, values, error):
    conn = table(make_db, "fixed")
    with pytest.raises(error):
        conn.execute(f"INSERT INTO payments (order_id, amount, currency, status) VALUES {values}")


def plan(conn):
    rows = conn.execute("EXPLAIN SELECT * FROM payments WHERE order_id = 7").fetchall()
    return "\n".join(r[0] for r in rows)


def fill(conn):
    conn.execute("INSERT INTO orders SELECT g FROM generate_series(3, 2000) g")
    conn.execute("INSERT INTO payments (order_id, amount, currency, status) SELECT 1 + g % 2000, 10, 'RUB', 'paid' FROM generate_series(1, 40000) g")
    conn.execute("ANALYZE payments")


def test_orders_are_found_by_a_scan_without_an_index(make_db):
    conn = table(make_db, "original")
    conn.execute("INSERT INTO orders SELECT g FROM generate_series(3, 2000) g")
    conn.execute("INSERT INTO payments (order_id, amount, currency, status) SELECT 1 + g % 2000, 10, 'RUB', 'paid' FROM generate_series(1, 40000) g")
    conn.execute("ANALYZE payments")
    assert "Seq Scan on payments" in plan(conn)


def test_the_index_serves_the_order_page(make_db):
    conn = table(make_db, "fixed")
    fill(conn)
    assert "payments_order_id_idx" in plan(conn)


def test_the_key_is_an_identity_column(make_db):
    conn = table(make_db, "fixed")
    row = conn.execute("SELECT is_identity, identity_generation FROM information_schema.columns "
                       "WHERE table_schema = current_schema() AND table_name = 'payments' AND column_name = 'id'").fetchone()
    assert row == ("YES", "ALWAYS")
