---
title: "03 · Orders of a day, paged"
lang: en
track: sql
kind: code-review
doc: task
slug: 03-orders-of-the-day
part: 3
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 03 · Orders of a day, paged 🔴

🌐 [Русский](03-orders-of-the-day.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A query for an "Orders of the day" page; the table holds tens of millions of rows. The tables:

```sql
customers(id, name)
orders(id, customer_id, total_cents, created_at)   -- created_at: text 'YYYY-MM-DDTHH:MM:SS'
CREATE INDEX idx_orders_created ON orders (created_at, id);
```

Requirements:

- Orders of one day (`:day`, `'2026-01-15'`), newest first, with the customer name.
- The query uses the index on `created_at` instead of reading the whole table.
- Pages of `:size` rows; while the user pages, new orders appear, yet the next page has no repeats and no gaps.

## Code

`orders_of_the_day.sql`:

```sql
SELECT o.id, c.name, o.total_cents, o.created_at
FROM orders o, customers c
WHERE o.customer_id = c.id AND substr(o.created_at, 1, 10) = :day
ORDER BY o.created_at DESC
LIMIT :size OFFSET :offset;
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 3 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 3 · important · a function over an indexed column**

The index is built over `created_at` values while the condition compares `substr(created_at, 1, 10)`, so the planner cannot find a range in the index and reads the whole table (`SCAN`). The condition must be a range over the column itself: `created_at >= :day AND created_at < date(:day, '+1 day')`.

**PR comment:** "The condition must be a range over the column"

</details>

<details><summary>Problem 2</summary>

**Line 4 · important · the sort is not unique**

Orders with the same `created_at` come out in an arbitrary order and a page boundary can fall between them. Keyset paging needs a total order: add a unique column (`o.id DESC`) matching the page key and the index.

**PR comment:** "Add `o.id` to the sort"

</details>

<details><summary>Problem 3</summary>

**Line 5 · important · paging with `OFFSET`**

`OFFSET n` makes the database read and discard `n` rows, so deep pages are slow. And while the user pages, inserting a new order shifts everything: the last row of page 1 repeats on page 2. Use keyset paging: the condition `(created_at, id) < (last seen values)` instead of an offset.

**PR comment:** "Use keyset instead of `OFFSET`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 2.** A comma join with the condition in `WHERE` is the old syntax but equals an `INNER JOIN` and gives the same result. That is a style remark, not a defect.

</details>

<details><summary>Comments that do not count</summary>

An explicit `JOIN ... ON` reads better and cannot accidentally give a Cartesian product. The first page with an "empty" cursor is better expressed as a separate query branch than as a `9999-…` value.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/orders_of_the_day.sql](code/fixed/orders_of_the_day.sql), [code/tests/test_orders_of_the_day.py](code/tests/test_orders_of_the_day.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_orders_of_the_day.py
```

</details>

<details><summary>Related materials</summary>

- [Indexes](../modules/10-indexes/overview.en.md)
- [Query plans](../modules/11-query-plans/overview.en.md)
- [SQL in applications](../modules/16-sql-in-applications/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Index scans and ranges](https://www.postgresql.org/docs/17/indexes-types.html)
- [SQLite: Query planning, EXPLAIN QUERY PLAN](https://www.sqlite.org/eqp.html)
- [Use The Index, Luke: Paging through results](https://use-the-index-luke.com/sql/partial-results/fetch-next-page)

</details>
