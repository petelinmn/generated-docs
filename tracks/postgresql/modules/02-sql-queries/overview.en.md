---
title: "SQL queries"
lang: en
track: postgresql
kind: module
doc: overview
slug: 02-sql-queries
part: 1
levels: [1, 2, 3, 4]
tags: [sql, select, where, group-by, having, order-by, limit, aggregates]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# SQL queries

🌐 [Русский](overview.ru.md) · **English**

## In short

`SELECT` reads rows and computes expressions: `FROM` picks the source, `WHERE` filters rows, `GROUP BY` combines them, `HAVING` filters groups, `ORDER BY` sets the order, `LIMIT` caps the output. A query describes the result you want; the planner chooses how to get it. Most surprises come from three things: `NULL`, the logical processing order, and window frames.

## Key ideas

- Without `ORDER BY` row order is not guaranteed.
- `NULL` means unknown: test it with `IS NULL`.
- `WHERE` works before aggregation, `HAVING` after it.
- Aggregates skip `NULL`; `sum` of an empty set is `NULL`.
- A window function computes over a group without collapsing rows.
- `UNION`, `INTERSECT`, `EXCEPT` without `ALL` remove duplicates.
- Keyset pagination does not recompute skipped pages.

## Minimal example

```sql
CREATE TABLE orders (id integer, customer text, amount numeric);
INSERT INTO orders VALUES (1, 'Ada', 25), (2, 'Ada', 40), (3, 'Linus', 10);

SELECT customer, sum(amount) AS total
FROM orders
GROUP BY customer
HAVING sum(amount) >= 30
ORDER BY total DESC;
```

```text
 customer | total
----------+-------
 Ada      |    65
```

## When to use

- ✅ Filtering, aggregating and ranking data where it lives.
- ❌ Do not pull a whole table to filter and sum it in application code.

## Material levels

| Level | Contents |
|---|---|
| [1. Fundamentals](basics.en.md) | SELECT, WHERE, ORDER BY, aggregates, HAVING, pagination |
| [2. Advanced theory](advanced.en.md) | NULL, DISTINCT ON, CASE, FILTER, set operations, windows |
| [3. Expert theory](expert.en.md) | processing order, reference, window frames, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 02-sql-queries level 5` |
| 6. Tests | not created yet — `/learn postgresql 02-sql-queries level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [01 · PostgreSQL basics](../01-postgresql-basics/overview.en.md).
- Next: [03 · Schema design](../03-data-modeling-ddl/overview.en.md).
- [System design: choosing storage](../../../system-design/modules/04-data-storage/overview.en.md)
- [04 · Joins and subqueries](../04-joins-and-subqueries/overview.en.md)
- [05 · Indexes](../05-indexes/overview.en.md)
- [06 · Transactions](../06-transactions/overview.en.md)
- [psycopg: Python driver](../../libraries/psycopg/overview.en.md)
- [SQL Server T-SQL queries](../../../mssql/modules/02-tsql-queries/overview.en.md)
- Analytical SQL extensions in ClickHouse: [Queries and aggregations](../../../clickhouse/modules/04-queries-and-aggregations/overview.en.md)

## Sources

- [PostgreSQL 17: SELECT](https://www.postgresql.org/docs/17/sql-select.html)
- [PostgreSQL 17: queries](https://www.postgresql.org/docs/17/queries.html)
- [PostgreSQL 17: aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
