# Task 01: each problem is shown on the original query and checked on the fixed one.
import helpers

SCHEMA = """
CREATE TABLE customers (id INTEGER PRIMARY KEY, name TEXT NOT NULL, deleted_at TEXT);
CREATE TABLE orders (id INTEGER PRIMARY KEY, customer_id INTEGER, status TEXT NOT NULL, total_cents INTEGER NOT NULL);
INSERT INTO customers VALUES (1, 'Ann', NULL), (2, 'Bob', NULL), (3, 'Cy', '2026-01-01'), (4, 'Dee', NULL), (5, 'Abe', NULL);
INSERT INTO orders VALUES
  (1, 1, 'paid', 1000), (2, 1, 'cancelled', 500), (3, 2, 'new', 700), (4, 1, 'paid', 200),
  (5, 3, 'paid', 900), (6, 5, 'paid', 1200);
"""


def run(kind, sql=None):
    db = helpers.connect(SCHEMA)
    return db.execute(sql or helpers.sql(kind, "customer_revenue")).fetchall()


def test_the_where_clause_removes_customers_without_paid_orders():
    # the filter on the right table turns the LEFT JOIN into an inner join
    assert sorted(run("original")) == [(1, "Ann", 2, 1200), (5, "Abe", 1, 1200)]


def test_count_star_and_a_null_sum_after_moving_the_filter_into_on():
    original = helpers.sql("original", "customer_revenue")
    half_fixed = original.replace("WHERE o.status = 'paid' AND c.deleted_at IS NULL", "WHERE c.deleted_at IS NULL").replace(
        "ON o.customer_id = c.id", "ON o.customer_id = c.id AND o.status = 'paid'"
    )
    rows = {name: (count, revenue) for _, name, count, revenue in run("original", half_fixed)}
    # COUNT(*) counts the empty row of the outer join, SUM of nothing is NULL
    assert rows["Bob"] == (1, None)


def test_the_fixed_report():
    assert run("fixed") == [(5, "Abe", 1, 1200), (1, "Ann", 2, 1200), (2, "Bob", 0, 0), (4, "Dee", 0, 0)]


def test_equal_revenue_is_ordered_by_name():
    names = [name for _, name, _, revenue in run("fixed") if revenue == 1200]
    assert names == ["Abe", "Ann"]


def test_the_deleted_customer_is_hidden():
    assert "Cy" not in [name for _, name, _, _ in run("fixed")]
