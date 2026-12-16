---
title: "Data modification"
lang: en
track: sql
kind: module
doc: overview
slug: 05-data-modification
part: 1
levels: [1, 2, 3, 4]
tags: [insert, update, delete, merge, upsert, returning, on-conflict, truncate, identity, transaction]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Data modification

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`INSERT`, `UPDATE`, `DELETE` change data; `RETURNING` returns the affected rows; `INSERT ... ON CONFLICT` and `MERGE` express "insert or update". Each statement is atomic, and a group of statements in a transaction rolls back as a whole. Dangerous spots: `UPDATE`/`DELETE` without `WHERE`, gaps in identity sequences and races in "check, then insert".

## Key ideas

- `INSERT` adds one or many rows, defaults come from `DEFAULT`.
- `UPDATE ... SET ... WHERE` and `DELETE ... WHERE`: without `WHERE` all rows are affected.
- `RETURNING` gives values of affected rows (including generated `id`s).
- `ON CONFLICT` is an atomic upsert by a unique constraint.
- `MERGE` matches a source to a target and chooses an action per row.
- `UPDATE ... FROM` and `DELETE ... USING` change data by another table.
- A transaction gives "all or nothing": `BEGIN ... ROLLBACK`.

## Minimal example

```sql
INSERT INTO items (sku, title, price) VALUES ('D4','Cable',3.00) RETURNING *;
```

```text
 id | sku | title | qty | price | updated_at
----+-----+-------+-----+-------+------------
  4 | D4  | Cable |   0 |  3.00 |
(1 row)
```

## When to use and when not to

- ✅ Any database write: bulk loads, sync, counters.
- ✅ Idempotent loading via `ON CONFLICT`/`MERGE`.
- ❌ "`SELECT` first, then `INSERT`" instead of `ON CONFLICT`: a race.
- ❌ `UPDATE` without `WHERE` outside a transaction.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | `INSERT`, `UPDATE`, `DELETE`, `RETURNING` |
| [2. Advanced](advanced.en.md) | `ON CONFLICT`, `MERGE`, `UPDATE FROM`, `DELETE USING` |
| [3. Expert](expert.en.md) | identity, transactions, `TRUNCATE`, gotchas |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: aggregation](../04-aggregation/overview.en.md)
- [Next module: schema and constraints](../06-ddl-and-constraints/overview.en.md)
- [Transactions and isolation](../12-transactions-and-isolation/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [PL/SQL: SQL inside PL/SQL](../../../plsql/modules/02-sql-in-plsql/overview.en.md)
