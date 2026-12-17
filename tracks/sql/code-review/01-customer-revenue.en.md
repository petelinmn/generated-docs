---
title: "01 · A customer revenue report"
lang: en
track: sql
kind: code-review
doc: task
slug: 01-customer-revenue
part: 1
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 01 · A customer revenue report 🟢

🌐 [Русский](01-customer-revenue.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A query for a manager dashboard report. The tables:

```sql
customers(id, name, deleted_at)         -- deleted_at IS NULL: the customer is active
orders(id, customer_id, status, total_cents)   -- status: 'new', 'paid', 'cancelled'
```

Requirements:

- For **every** active customer: the number of paid orders (`paid_orders`) and their revenue (`revenue`, in cents).
- A customer without paid orders stays in the report: `0` and `0`.
- Order: the larger revenue first, equal revenue by name.

## Code

`customer_revenue.sql`:

```sql
SELECT c.id, c.name, COUNT(*) AS paid_orders, SUM(o.total_cents) AS revenue
FROM customers c
LEFT JOIN orders o ON o.customer_id = c.id
WHERE o.status = 'paid' AND c.deleted_at IS NULL
GROUP BY c.id
ORDER BY revenue DESC;
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 1 blocker, 1 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · important · `COUNT(*)` and `SUM` for customers without orders**

Once the join is fixed, the row of a customer without orders is a single row with `NULL`s: `COUNT(*)` counts it as one order and `SUM` returns `NULL` instead of `0`. Count `COUNT(o.id)` (it counts only non-null values) and wrap the sum in `COALESCE(..., 0)`.

**PR comment:** "`COUNT(o.id)` and `COALESCE(SUM(...), 0)`"

</details>

<details><summary>Problem 2</summary>

**Line 4 · blocker · a condition on the right table turns the `LEFT JOIN` into an inner join**

For a customer without paid orders the `o.*` columns are `NULL` and `o.status = 'paid'` is not true for that row: the customer disappears from the report, while the requirement is to keep it with zeros. A condition on the outer table belongs in `ON`, a condition on the main table (`c.deleted_at`) stays in `WHERE`.

**PR comment:** "Blocker: the `orders` filter goes to `ON`"

</details>

<details><summary>Problem 3</summary>

**Line 6 · minor · the order for equal revenue is undefined**

Rows with equal revenue come out in any order and the report "flickers" between runs. Add the second key from the requirement (`c.name`), preferably a unique one (`c.id`) at the end.

**PR comment:** "Add a second sort key"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** Grouping by `c.id` while selecting `c.name` is valid: `id` is the primary key and both PostgreSQL and SQLite know the name depends on it. Adding `c.name` in the fixed version is for portability.

</details>

<details><summary>Comments that do not count</summary>

On a large orders table an index on `(customer_id, status)` is needed; without it the join reads the whole table. Money in integer cents is the right call.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/customer_revenue.sql](code/fixed/customer_revenue.sql), [code/tests/test_customer_revenue.py](code/tests/test_customer_revenue.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_customer_revenue.py
```

</details>

<details><summary>Related materials</summary>

- [Joins](../modules/03-joins/overview.en.md)
- [Aggregation](../modules/04-aggregation/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Joined tables](https://www.postgresql.org/docs/17/queries-table-expressions.html#QUERIES-FROM)
- [PostgreSQL: Aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [SQLite: LEFT JOIN](https://www.sqlite.org/lang_select.html#fromclause)

</details>
