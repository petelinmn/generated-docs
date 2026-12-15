---
title: "The relational model: advanced"
lang: en
track: sql
kind: module
doc: advanced
slug: 01-relational-model
part: 1
tags: [relational-model, primary-key, foreign-key, null, three-valued-logic, normalization, sql]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# The relational model: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## NOT IN and NULL: the classic trap

`x NOT IN (…, NULL)` is never true: comparison with `NULL` yields unknown for every row.

```sql
SELECT count(*) FROM customers WHERE city NOT IN ('Riga', NULL);
```

```text
 count
-------
     0
(1 row)
```

```sql
SELECT count(*) FROM customers WHERE city NOT IN ('Riga');
```

```text
 count
-------
     1
(1 row)
```

With a list containing `NULL` the result is 0 rows, without `NULL` — 1 (Anna in Riga is excluded, Boris in Tallinn stays, Clara with `NULL` is dropped). For subqueries use `NOT EXISTS` ([subqueries](../07-subqueries-and-cte/overview.en.md)).

## Keys: natural and surrogate

A natural key comes from the domain (ISBN, country code), a surrogate one is artificial (`identity`, UUID). A surrogate is simpler and stable when business rules change; natural data is still protected by `UNIQUE`.

## Composite keys and references

A key can consist of several columns (for example `(order_id, line_no)`); a foreign key refers to the whole set. A reference can be configured with a delete action: `ON DELETE CASCADE`, `SET NULL`, `RESTRICT` ([schema](../06-ddl-and-constraints/overview.en.md)).

## NULL in aggregates and expressions

`NULL` in arithmetic gives `NULL`; aggregates (`sum`, `avg`) skip `NULL`, while `count(*)` counts rows and `count(col)` only non-empty ones. `COALESCE(x, 0)` substitutes a default.

## Normal forms

1NF — atomic values (no lists in a cell); 2NF — no dependence on part of a composite key; 3NF — no dependence of non-key attributes on each other. A violation leads to insert, update and delete anomalies.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL: Data Definition](https://www.postgresql.org/docs/17/ddl.html)
- [PostgreSQL: Comparison Functions and Operators](https://www.postgresql.org/docs/17/functions-comparison.html)
- [PostgreSQL: Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)
- [E. F. Codd, A Relational Model of Data for Large Shared Data Banks (1970)](https://dl.acm.org/doi/10.1145/362384.362685)
