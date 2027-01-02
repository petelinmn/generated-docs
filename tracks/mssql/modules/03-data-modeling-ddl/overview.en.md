---
title: "Data modeling and DDL"
lang: en
track: mssql
kind: module
doc: overview
slug: 03-data-modeling-ddl
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,ddl,data-types,constraints,clustered-index,identity]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Data modeling and DDL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A schema defines types and rules the database enforces itself: keys, constraints, defaults.

## Key ideas

- `decimal` for money, `nvarchar` for Unicode.
- Named constraints.
- The primary key is clustered by default; a foreign key has no index.
- `UNIQUE` allows one `NULL`.
- DDL is transactional.

## Minimal example

```sql
CREATE TABLE accounts (
    id int IDENTITY PRIMARY KEY,
    balance decimal(12,2) NOT NULL CONSTRAINT ck_balance CHECK (balance >= 0)
);
```

## When to use and when not

- ✅ Rules that must always hold belong in the database.
- ❌ Complex business logic in constraints and triggers.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | types, keys, constraints |
| [2. Advanced](advanced.en.md) | precision, `NULL`, DDL in a transaction |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn mssql 03-data-modeling-ddl level 5` |
| 6. Tests | not created yet — `/learn mssql 03-data-modeling-ddl level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [queries](../02-tsql-queries/overview.en.md)
- The same idea in other tracks: [PostgreSQL DDL](../../../postgresql/modules/03-data-modeling-ddl/overview.en.md), [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
