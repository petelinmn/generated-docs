---
title: "07 · Advanced queries"
lang: en
track: sqlalchemy
kind: module
doc: overview
slug: 07-advanced-queries
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, sql, cte, window-functions, upsert, subquery]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 07 · Advanced queries

🌐 [Русский](overview.ru.md) · **English**

> A subquery, a CTE and a window function in SQLAlchemy are Python objects just like a table: they have columns `.c`, they can be joined and passed to functions.

## In short

The module builds reports for the tea stall: the share of every customer, a running total, the latest order, a tree of categories and replenishing the warehouse with one statement.

## Key ideas

- `.subquery()` is a query as a table, `.scalar_subquery()` as a value.
- `.cte()` gives a query a name; with `recursive=True` it walks trees.
- `.over()` turns an aggregate into a window function.
- `insert().on_conflict_do_update()` inserts or changes atomically.
- `aliased(Model, subquery)` returns ORM objects from a complex query.

## Minimal example

The total of orders of every customer through a CTE; the models are described in [the basics](basics.en.md):

```python
from sqlalchemy import func, select
from sqlalchemy.orm import Session

from data import Customer, Order, engine

spent = (
    select(Order.customer_id, func.sum(Order.total).label("spent"))
    .group_by(Order.customer_id)
    .cte("spent")
)
best = select(func.max(spent.c.spent)).scalar_subquery()
statement = (
    select(Customer.name, spent.c.spent)
    .join(spent, spent.c.customer_id == Customer.id)
    .where(spent.c.spent == best)
)
print(statement)
with Session(engine) as session:
    print(session.execute(statement).all())
```

## When to use it and when not

| Task | Tool |
|---|---|
| comparing with an aggregate | a scalar subquery |
| a report in several steps | a CTE |
| a number, a running total, a difference from the previous row | a window function |
| "add or update" | an upsert |
| a screenful of text specific to one DBMS | `text()` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | subqueries, CTEs, window functions, upsert |
| [2. Advanced](advanced.en.md) | recursion, many upserts, a query into ORM objects |
| [3. Expert](expert.en.md) | LATERAL, DISTINCT ON, JSON, a reference, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn sqlalchemy 07-advanced-queries level 5` |
| 6. Tests | not created yet — `/learn sqlalchemy 07-advanced-queries level 6` |

## Related materials

- [Core queries](../02-core-queries/overview.en.md)
- [Loading strategies](../06-loading-strategies/overview.en.md)
- [Joins and subqueries in PostgreSQL](../../../postgresql/modules/04-joins-and-subqueries/overview.en.md)
- [Raw SQL in EF Core](../../../entity-framework-core/modules/12-raw-sql/overview.en.md)
