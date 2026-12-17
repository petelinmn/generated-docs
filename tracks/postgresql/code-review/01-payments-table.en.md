---
title: "01 · The payments table"
lang: en
track: postgresql
kind: code-review
doc: task
slug: 01-payments-table
part: 1
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 01 · The payments table 🟢

🌐 [Русский](01-payments-table.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A migration that creates the payments table. The `orders(id)` table already exists.

Requirements:

- Amounts are stored **exactly**: a payment of `16777217` must be read back from the database as exactly that.
- The moment of payment is unambiguous for users in different time zones.
- The status is one of `pending`, `paid`, `refunded`; the amount is positive; the amount, the currency and the status are required.
- A payment belongs to an existing order. The payments of an order are read on every order page (the table will grow fast).

## Code

`payments_table.sql`:

```sql
CREATE TABLE payments (
    id        serial PRIMARY KEY,
    order_id  integer,
    amount    real,
    currency  varchar(3),
    status    text,
    paid_at   timestamp DEFAULT now()
);
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**6 problems:** 1 blocker, 4 important and 1 minor. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 2 · minor · `serial` instead of an identity column**

`serial` is a sequence tied to the column by convention: its privileges are granted separately, and you can still insert your own value into `id`. For new code `GENERATED ALWAYS AS IDENTITY` (standard SQL) is recommended.

**PR comment:** "Use `GENERATED ALWAYS AS IDENTITY`"

</details>

<details><summary>Problem 2</summary>

**Line 3 · important · no foreign key and no `NOT NULL` on `order_id`**

A payment for a non-existent order, or for no order at all, is inserted without an error, and deleting an order leaves orphans. The requirement "belongs to an existing order" is met only by `NOT NULL REFERENCES orders (id)`.

**PR comment:** "Add `NOT NULL REFERENCES orders (id)`"

</details>

<details><summary>Problem 3</summary>

**Line 4 · blocker · money in a `real` column**

`real` is a 4-byte floating point number with about 7 significant digits: the amount `16777217` is read back as `16777216` and cents accumulate an error when summed. Money needs `numeric(p, s)` (exact, but slower) or an integer number of cents in a `bigint`.

**PR comment:** "Blocker: use `numeric` or integer cents for money, not `real`"

</details>

<details><summary>Problem 4</summary>

**Line 6 · important · no constraints on the amount, the currency and the status**

Any string is a status, the amount can be negative or `NULL`, the currency can be missing. Data rules the database does not enforce will be broken by the first bug in the application or a manual `INSERT`. It needs `NOT NULL`, `CHECK (amount > 0)` and `CHECK (status IN (...))` (or an `enum`).

**PR comment:** "Move the rules into `NOT NULL` and `CHECK`"

</details>

<details><summary>Problem 5</summary>

**Line 7 · important · `timestamp` without a time zone**

`timestamp` stores "wall clock" time and silently drops the offset of the input string: `12:00+03` is saved as `12:00`, that is, three hours off the real instant. The requirement is an unambiguous moment, and that is `timestamptz` (it stores UTC inside). The column can be `NOT NULL` too: a payment without a time makes no sense.

**PR comment:** "Use `timestamptz`"

</details>

<details><summary>Problem 6</summary>

**Line 8 · important · no index on `order_id`**

Payments are read by order on every page, and PostgreSQL does not create an index for a foreign key on its own (only for `PRIMARY KEY` and `UNIQUE`). On a big table the query reads every row, and deleting an order scans the payments table. It needs `CREATE INDEX ... ON payments (order_id)`.

**PR comment:** "Add an index for the foreign key"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 5.** `varchar(3)` for a currency code is fine: in PostgreSQL a length limit costs nothing in speed, and the three letters of ISO 4217 are a real data rule. The only remark here is `NOT NULL`, already counted.

</details>

<details><summary>Comments that do not count</summary>

If the order page reads only `paid` payments, a partial index could be used; for now that is premature.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/payments_table.sql](code/fixed/payments_table.sql), [code/tests/test_payments_table.py](code/tests/test_payments_table.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_payments_table.py
```

</details>

<details><summary>Related materials</summary>

- [Schema design and DDL](../modules/03-data-modeling-ddl/overview.en.md)
- [Indexes](../modules/05-indexes/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Numeric types](https://www.postgresql.org/docs/17/datatype-numeric.html)
- [PostgreSQL: Date/Time types](https://www.postgresql.org/docs/17/datatype-datetime.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [PostgreSQL: CREATE TABLE (identity columns)](https://www.postgresql.org/docs/17/sql-createtable.html)

</details>
