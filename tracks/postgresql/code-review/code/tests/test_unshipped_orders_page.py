# Task 03: each problem is shown on the original SQL and checked on the fixed one.
import datetime as dt

import pytest

import helpers

pytestmark = pytest.mark.integration

DAY = dt.datetime(2026, 1, 5, tzinfo=dt.timezone.utc)
FIRST_PAGE = {"after_created": "infinity", "after_id": 9223372036854775807}

SETUP = """
CREATE TABLE orders (id bigint PRIMARY KEY, created_at timestamptz NOT NULL, total numeric(12, 2) NOT NULL, note text);
CREATE INDEX orders_created_at_idx ON orders (created_at);
CREATE TABLE shipments (id bigint PRIMARY KEY, order_id bigint);
CREATE INDEX shipments_order_id_idx ON shipments (order_id);
"""


def original(conn, offset=0):
    return conn.execute(helpers.sql("original", "unshipped_orders_page"), {"day": DAY, "offset": offset})


def fixed(conn, **keys):
    params = {"day": DAY, **FIRST_PAGE, **keys}
    return conn.execute(helpers.sql("fixed", "unshipped_orders_page"), params)


def ids(cursor):
    return [row[0] for row in cursor.fetchall()]


def add_orders(conn, count, start=1, same_time=False):
    conn.execute(
        "INSERT INTO orders SELECT %(start)s + g, "
        "CASE WHEN %(same)s THEN %(day)s + interval '10 hours' ELSE %(day)s + g * interval '1 minute' END, 10, 'note' "
        "FROM generate_series(0, %(count)s - 1) g",
        {"start": start, "count": count, "same": same_time, "day": DAY},
    )


def test_not_in_returns_nothing_when_a_shipment_has_a_null_order(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 3)
    conn.execute("INSERT INTO shipments VALUES (1, NULL)")
    # x NOT IN (..., NULL) is never true: every order disappears
    assert ids(original(conn)) == []
    assert sorted(ids(fixed(conn))) == [1, 2, 3]


def test_a_shipped_order_is_excluded(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 3)
    conn.execute("INSERT INTO shipments VALUES (1, 2), (2, NULL)")
    assert sorted(ids(fixed(conn))) == [1, 3]


def test_other_days_are_excluded(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 2)
    conn.execute("INSERT INTO orders VALUES (50, %(t)s, 1, ''), (51, %(u)s, 1, '')",
                 {"t": DAY - dt.timedelta(seconds=1), "u": DAY + dt.timedelta(days=1)})
    assert sorted(ids(fixed(conn))) == [1, 2]


def fill_big(conn):
    conn.execute("INSERT INTO orders SELECT g, %(day)s - interval '20 days' + g * interval '1 minute', 10, 'n' FROM generate_series(1, 60000) g", {"day": DAY})
    conn.execute("ANALYZE orders; ANALYZE shipments")


def plan(conn, cursor_text):
    return "\n".join(r[0] for r in conn.execute("EXPLAIN " + cursor_text).fetchall())


def test_a_function_on_the_column_cannot_use_the_range_index(make_db):
    conn = make_db(SETUP).conn()
    fill_big(conn)
    text = helpers.sql("original", "unshipped_orders_page").replace("%(day)s", "'2026-01-03 00:00:00+00'::timestamptz").replace("%(offset)s", "0")
    text = plan(conn, text)
    # the day is searched with a filter over the rows, never with an index condition on created_at
    assert "date_trunc('day'::text" in text
    assert "Index Cond" not in text


def test_the_range_condition_uses_the_index(make_db):
    conn = make_db(SETUP).conn()
    fill_big(conn)
    text = helpers.sql("fixed", "unshipped_orders_page")
    for name, value in {"day": "'2026-01-03 00:00:00+00'::timestamptz", "after_created": "'infinity'", "after_id": "9223372036854775807"}.items():
        text = text.replace(f"%({name})s", value)
    text = plan(conn, text)
    assert "Index Cond" in text and "created_at >=" in text


def test_offset_paging_repeats_a_row_when_a_new_order_arrives(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 120)
    first = ids(original(conn, 0))
    add_orders(conn, 1, start=1000)  # a new order lands at the top while the admin scrolls
    conn.execute("UPDATE orders SET created_at = %(t)s WHERE id = 1000", {"t": DAY + dt.timedelta(hours=23)})
    second = ids(original(conn, 50))
    assert first[-1] in second  # the last row of page 1 is shown again on page 2


def test_keyset_paging_does_not_repeat_or_lose_rows(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 120)
    page = fixed(conn).fetchall()
    seen = [row[0] for row in page]
    add_orders(conn, 1, start=1000)
    conn.execute("UPDATE orders SET created_at = %(t)s WHERE id = 1000", {"t": DAY + dt.timedelta(hours=23)})
    while len(page) == 50:
        last = page[-1]
        page = fixed(conn, after_created=last[1], after_id=last[0]).fetchall()
        seen += [row[0] for row in page]
    assert sorted(seen) == list(range(1, 121))  # the late order of the next page is not part of this walk, nothing repeats


def test_keyset_paging_with_equal_timestamps(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 120, same_time=True)
    seen, page = [], fixed(conn).fetchall()
    while page:
        seen += [row[0] for row in page]
        last = page[-1]
        page = fixed(conn, after_created=last[1], after_id=last[0]).fetchall()
    assert sorted(seen) == list(range(1, 121))
    assert len(seen) == len(set(seen))


def test_the_original_reads_the_note_column(make_db):
    conn = make_db(SETUP).conn()
    add_orders(conn, 1)
    assert [c.name for c in original(conn).description] == ["id", "created_at", "total", "note"]
    assert [c.name for c in fixed(conn).description] == ["id", "created_at", "total"]
