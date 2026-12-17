---
title: "03 · A page of unshipped orders"
lang: en
track: postgresql
kind: code-review
doc: task
slug: 03-unshipped-orders-page
part: 3
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 03 · A page of unshipped orders 🔴

🌐 [Русский](03-unshipped-orders-page.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A query for the "Orders not yet shipped" admin page. The tables (`orders` has millions of rows):

```sql
orders(id bigint PK, created_at timestamptz, total numeric, note text)   -- index on created_at
shipments(id, order_id bigint)     -- order_id allows NULL (old records); index on order_id
```

Requirements:

- Orders **for the chosen day** that have no shipment at all; newest first.
- Pages of 50 orders; while the admin scrolls, new orders arrive, and nothing may repeat or get lost.
- The query uses an index and does not read the whole table. Only `id`, `created_at` and `total` are needed.

For the first page the application passes `after_created = 'infinity'` and `after_id = 9223372036854775807`; for the next one, the key of the last row of the previous page.

## Code

`unshipped_orders_page.sql`:

```sql
SELECT *
FROM orders o
WHERE date_trunc('day', o.created_at) = %(day)s
  AND o.id NOT IN (SELECT s.order_id FROM shipments s)
ORDER BY o.created_at DESC
OFFSET %(offset)s
LIMIT 50;
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**4 problems:** 1 blocker, 2 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · minor · `SELECT *` pulls extras**

The requirement is only `id`, `created_at`, `total`. The `note` column can be long (it lives in TOAST but is read and sent to the client), and when columns are added the query starts returning new data without your knowledge. List the columns.

**PR comment:** "List the columns you need"

</details>

<details><summary>Problem 2</summary>

**Line 3 · important · a function over an indexed column**

The index is built on `created_at`, while the condition compares `date_trunc('day', created_at)`: the planner cannot push that into the index and a filter runs over millions of rows. The condition must be a range over the column itself: `created_at >= $day AND created_at < $day + interval '1 day'`. (An expression index is an alternative, but a range is simpler and creates no extra indexes.)

**PR comment:** "Rewrite the condition as a range over `created_at`"

</details>

<details><summary>Problem 3</summary>

**Line 4 · blocker · `NOT IN` with a subquery that can contain `NULL`**

`shipments.order_id` contains `NULL` (old records, the requirements say so). Then `o.id NOT IN (..., NULL)` gives "unknown" for every order and the page is empty: no unshipped order is found. For "no related rows" write `NOT EXISTS (SELECT 1 FROM shipments s WHERE s.order_id = o.id)`: it does not fear `NULL` and uses the index on `order_id`.

**PR comment:** "Blocker: replace `NOT IN` with `NOT EXISTS`"

</details>

<details><summary>Problem 4</summary>

**Line 6 · important · `OFFSET` and an unstable sort**

While the admin scrolls, new orders arrive: the offset shifts and the last row of the first page repeats on the second (and rows are lost when one is deleted). Besides, `OFFSET n` reads and discards `n` rows, so every next page is more expensive. And for equal `created_at` the order of rows is undefined. Use keyset pagination: a unique sort key `(created_at, id)` and the condition `(created_at, id) < (last key)`.

**PR comment:** "Use keyset pagination on `(created_at, id)`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 7.** `LIMIT` together with `ORDER BY` is the right way to bound a page; the problem is only in `OFFSET` and the ambiguous sort, not in `LIMIT` itself. And `ORDER BY created_at DESC` with an index on `created_at` lets the scan stop after 50 rows.

</details>

<details><summary>Comments that do not count</summary>

A composite index `(created_at DESC, id DESC)` would speed the keyset query up even more; but the existing index on `created_at` is enough for a first version.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/unshipped_orders_page.sql](code/fixed/unshipped_orders_page.sql), [code/tests/test_unshipped_orders_page.py](code/tests/test_unshipped_orders_page.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_unshipped_orders_page.py
```

</details>

<details><summary>Related materials</summary>

- [Joins and subqueries](../modules/04-joins-and-subqueries/overview.en.md)
- [Indexes](../modules/05-indexes/overview.en.md)
- [Performance and EXPLAIN](../modules/09-performance-explain/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Subquery expressions (NOT IN)](https://www.postgresql.org/docs/17/functions-subquery.html#FUNCTIONS-SUBQUERY-NOTIN)
- [PostgreSQL: Row constructor comparison](https://www.postgresql.org/docs/17/functions-comparisons.html#ROW-WISE-COMPARISON)
- [PostgreSQL: LIMIT and OFFSET](https://www.postgresql.org/docs/17/queries-limit.html)
- [PostgreSQL: Using EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html)

</details>
