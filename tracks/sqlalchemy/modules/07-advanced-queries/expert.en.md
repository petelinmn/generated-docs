---
title: "07 · Advanced queries: expert"
lang: en
track: sqlalchemy
kind: module
doc: expert
slug: 07-advanced-queries
part: 2
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Advanced queries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~1 h

## PostgreSQL features

```python
from sqlalchemy import Column, Integer, MetaData, String, Table, create_engine, func, select, true
from sqlalchemy.dialects.postgresql import JSONB, aggregate_order_by

engine = create_engine("postgresql+psycopg://postgres:postgres@127.0.0.1:5432/postgres")
orders = Table(
    "orders", MetaData(),
    Column("id", Integer, primary_key=True), Column("customer", String), Column("total", Integer),
    Column("details", JSONB), prefixes=["TEMPORARY"],
)
with engine.connect() as connection:
    orders.create(connection)
    connection.execute(orders.insert(), [
        {"customer": "Anna", "total": 300, "details": {"gift": True, "teas": ["Sencha"]}},
        {"customer": "Anna", "total": 700, "details": {"gift": False, "teas": ["Assam", "Sencha"]}},
        {"customer": "Boris", "total": 900, "details": {"gift": True, "teas": ["Assam"]}},
    ])
    latest = select(orders.c.customer, orders.c.total).distinct(orders.c.customer)
    print("DISTINCT ON:", connection.execute(latest.order_by(orders.c.customer, orders.c.id.desc())).all())

    names = select(orders.c.customer).distinct().subquery()
    top = (
        select(orders.c.total).where(orders.c.customer == names.c.customer)
        .order_by(orders.c.total.desc()).limit(1).lateral()
    )
    pairs = select(names.c.customer, top.c.total).join(top, true()).order_by(names.c.customer)
    print("LATERAL:", connection.execute(pairs).all())

    gifts = select(orders.c.id).where(orders.c.details["gift"].as_boolean())
    sencha = select(orders.c.id).where(orders.c.details.contains({"teas": ["Sencha"]}))
    print("JSON:", connection.scalars(gifts).all(), connection.scalars(sencha).all())

    listed = select(func.string_agg(orders.c.customer, aggregate_order_by(", ", orders.c.id.desc())))
    filtered = select(func.count(), func.count().filter(orders.c.total > 500)).select_from(orders)
    print("aggregates:", connection.scalar(listed), connection.execute(filtered).one())
```

```text
DISTINCT ON: [('Anna', 700), ('Boris', 900)]
LATERAL: [('Anna', 700), ('Boris', 900)]
JSON: [1, 3] [1, 2]
aggregates: Boris, Anna, Anna (3, 2)
```

- `DISTINCT ON` keeps the first row of every group in the given order, which is shorter than numbering.
- `LATERAL` runs a subquery for every row on the left: "the best N for each" with an index is faster than a window.
- `contains` of JSONB is the operator `@>`, a GIN index speeds it up.

## Reference

| SQL | SQLAlchemy |
|---|---|
| `(SELECT …) AS t` | `.subquery("t")` |
| `(SELECT …)` as a value | `.scalar_subquery()` |
| `WITH t AS` | `.cte("t")` |
| `WITH RECURSIVE` | `.cte("t", recursive=True)` and `.union_all()` |
| `EXISTS` | `.exists()`, `Model.rel.any()`, `.has()` |
| `OVER (PARTITION BY … ORDER BY …)` | `.over(partition_by=, order_by=)` |
| `ROWS BETWEEN 2 PRECEDING AND CURRENT ROW` | `.over(rows=(-2, 0))` |
| `FILTER (WHERE …)` | `.filter()` |
| `CASE WHEN` | `case((condition, value), else_=…)` |
| `UNION ALL` | `union_all(a, b)` |
| `LATERAL` | `.lateral()` |
| `ON CONFLICT` | `insert` from the dialect |
| `ON DUPLICATE KEY` | `insert` from the MySQL dialect |

## Gotchas

```python
from sqlalchemy import func, null, select, union_all
from sqlalchemy.orm import Session

from data import Customer, Order, engine

with_null = union_all(select(Order.customer_id), select(null()))
no_orders = select(Customer.name).where(Customer.id.not_in(with_null))
correct = select(Customer.name).where(~Customer.orders.any())

with Session(engine) as session:
    print("NOT IN with a NULL:", session.scalars(no_orders).all())
    print("NOT EXISTS:", session.scalars(correct).all())
    print("last value:", session.execute(
        select(Order.total, func.last_value(Order.total).over(order_by=Order.id)).limit(2)
    ).all())
```

```bash
python notin.py
```

```text
NOT IN with a NULL: []
NOT EXISTS: ['Clara']
last value: [(300, 300), (700, 700)]
```

- `NOT IN` with a list containing a `NULL` returns nothing. `NOT EXISTS` is right.
- `last_value` with `order_by` gave the current value and not the last one: the default window ends at the current row. Set `rows=(None, None)`.
- Joining two collections at once multiplies rows, and sums are inflated: aggregate in subqueries.
- An upsert bypasses ORM events and Python-side values in `set_`: `onupdate` must be given by hand.
- Objects already loaded into the session are stale after an upsert: `populate_existing` is needed.
- SQLAlchemy correlates a subquery with the outer one automatically; if the correlation is unwanted, `.correlate(None)` helps.

## Interview questions

<details>
<summary>How does `subquery` differ from `cte`?</summary>


By the place in the text and reuse; a CTE may be recursive.


</details>

<details>
<summary>How does a window differ from `GROUP BY`?</summary>


A window keeps rows, grouping squeezes them.


</details>

<details>
<summary>How do you get the latest order of every customer?</summary>


`row_number` in a subquery, `DISTINCT ON` or `LATERAL`.


</details>

<details>
<summary>Why can you not filter by a window in `WHERE`?</summary>


Windows are computed after `WHERE`; an outer query is needed.


</details>

<details>
<summary>What is an upsert and why must it be atomic?</summary>


An insert with conflict handling; there is no gap between the check and the write.


</details>

<details>
<summary>How do you return ORM objects from a subquery?</summary>


`aliased(Model, subquery)`.


</details>

<details>
<summary>What is dangerous about `NOT IN`?</summary>


One `NULL` makes the condition unknown for all rows.


</details>

<details>
<summary>How do you interrupt endless recursion?</summary>


Limit the depth or use `UNION`, which drops duplicates.


</details>

<details>
<summary>Does a CTE speed a query up?</summary>


Not by itself: PostgreSQL since version 12 usually inlines it; `MATERIALIZED` forces separate computing.


</details>

<details>
<summary>When do you write `text()`?</summary>


When a query is complex, tied to one DBMS and is not assembled from parts.


</details>

## Code review checklist

- Aggregates over two collections are computed separately.
- `NOT EXISTS` instead of `NOT IN` with a subquery.
- Recursion is limited.
- An upsert sets service columns too (`updated_at`).
- A heavy query is checked with `EXPLAIN`.

## Related materials

- [Core queries](../02-core-queries/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Joins and subqueries in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
- [Raw SQL in EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.en.md)

## Sources

- [PostgreSQL dialect](https://docs.sqlalchemy.org/en/21/dialects/postgresql.html)
- [Selectables](https://docs.sqlalchemy.org/en/21/core/selectable.html)
- [ORM upsert statements](https://docs.sqlalchemy.org/en/21/orm/queryguide/dml.html#orm-upsert-statements)
