---
title: "Indexes"
lang: en
track: mssql
kind: module
doc: overview
slug: 05-indexes
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,indexes,clustered-index,covering-index,columnstore,sargability]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Indexes

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Indexes turn a full table read into a search for the needed pages, at the cost of slower writes.

## Key ideas

- Clustered holds the rows; there can be many nonclustered.
- `INCLUDE` removes key lookups.
- A filtered index covers part of the rows.
- Functions and conversions over a column prevent seeks.
- Columnstore is for analytics.

## Minimal example

```sql
CREATE INDEX ix_sales_customer ON sales (customer_id) INCLUDE (amount);
```

## When to use and when not

- ✅ Frequent filters, joins, sorts over large tables.
- ❌ Tiny tables and columns nobody searches.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | kinds, measuring reads |
| [2. Advanced](advanced.en.md) | covering, filtered, SARG |
| [3. Expert](expert.en.md) | internals, limits, columnstore, maintenance |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 05 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [data modeling and DDL](../03-data-modeling-ddl/overview.en.md)
- Next: [transactions](../06-transactions/overview.en.md), [plans](../09-performance-plans/overview.en.md)
- Counterpart: [PostgreSQL: indexes](../../../postgresql/modules/05-indexes/overview.en.md)
