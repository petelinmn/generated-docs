---
title: "Exercises: indexes"
lang: en
track: oracle
kind: module
doc: exercises
slug: 04-indexes
part: 1
tags: [oracle, index, b-tree, composite-index, function-based-index, clustering-factor, execution-plan, code-review]
status: draft
updated: 2026-12-16
---

# Exercises: indexes

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. See the difference

Get the plan of a query by `customer_id` before and after creating the index.

<details><summary>Hint</summary>

`EXPLAIN PLAN` and `DBMS_XPLAN.DISPLAY`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX orders_customer_ix ON orders (customer_id);
EXPLAIN PLAN FOR SELECT * FROM orders WHERE customer_id = 42;
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +ROWS +PREDICATE'));
```

</details>

## 2. Case-insensitive search

Make a case-insensitive search by `email` use an index.

<details><summary>Hint</summary>

An index on `UPPER(email)`.

</details>

<details><summary>Solution</summary>

```sql
CREATE INDEX orders_email_ix ON orders (email);
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
CREATE INDEX orders_email_up_ix ON orders (UPPER(email));
EXPLAIN PLAN FOR SELECT id FROM orders WHERE UPPER(email) = 'USER42@EXAMPLE.COM';
SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY(format => 'BASIC +PREDICATE'));
```

</details>

## 3. Partial uniqueness

Forbid duplicate `email` only among non-deleted records.

<details><summary>Hint</summary>

A `CASE` expression.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE users_t (id NUMBER, email VARCHAR2(50), deleted CHAR(1));
CREATE UNIQUE INDEX users_live_email_ix ON users_t (CASE WHEN deleted IS NULL THEN LOWER(email) END);
INSERT INTO users_t VALUES (1, 'a@x.io', NULL);
INSERT INTO users_t VALUES (2, 'A@X.IO', 'Y');
INSERT INTO users_t VALUES (3, 'A@x.io', NULL);
```

</details>
