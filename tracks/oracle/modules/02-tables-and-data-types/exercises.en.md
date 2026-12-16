---
title: "Exercises: tables and data types"
lang: en
track: oracle
kind: module
doc: exercises
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
status: draft
updated: 2026-12-16
---

# Exercises: tables and data types

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. Rows of one day

Select the rows of 16 December 2026 without losing the time and without applying a function to the column.

<details><summary>Hint</summary>

A half-open interval.

</details>

<details><summary>Solution</summary>

```sql
SELECT * FROM d WHERE happened >= DATE '2026-12-16' AND happened < DATE '2026-12-17';
```

</details>

## 2. A correct schema

Design a payments table: a key, a date, a positive amount with cents, a three-letter currency code.

<details><summary>Hint</summary>

Named constraints and `REGEXP_LIKE`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE payment (
  id       NUMBER GENERATED ALWAYS AS IDENTITY CONSTRAINT payment_pk PRIMARY KEY,
  paid_on  DATE NOT NULL,
  amount   NUMBER(12,2) NOT NULL CONSTRAINT payment_amount_ck CHECK (amount > 0),
  currency VARCHAR2(3 CHAR) NOT NULL CONSTRAINT payment_currency_ck CHECK (REGEXP_LIKE(currency, '^[A-Z]{3}$', 'c'))
);
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 10.005, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', -5, 'EUR');
INSERT INTO payment (paid_on, amount, currency) VALUES (DATE '2026-12-16', 5, 'eur');
SELECT id, paid_on, amount, currency FROM payment;
```

</details>

## 3. Soft check

Convert a string to a number so that a wrong value gives `-1`, not an error.

<details><summary>Hint</summary>

`CAST … DEFAULT … ON CONVERSION ERROR`.

</details>

<details><summary>Solution</summary>

```sql
SELECT CAST('12x' AS NUMBER DEFAULT -1 ON CONVERSION ERROR) FROM dual;
```

</details>
