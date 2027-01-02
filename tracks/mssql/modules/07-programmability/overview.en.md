---
title: "Procedures, functions and triggers"
lang: en
track: mssql
kind: module
doc: overview
slug: 07-programmability
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,stored-procedure,function,trigger,error-handling,sql-injection]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Procedures, functions and triggers

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

T-SQL lets you keep code next to the data: procedures, functions and triggers.

## Key ideas

- A procedure performs actions, a function is part of a query.
- A trigger fires per statement.
- Dynamic SQL only with parameters.
- A table variable is not rolled back.

## Minimal example

```sql
CREATE PROCEDURE all_products AS SELECT id, name FROM p;
```

## When to use and when not

- ✅ Bulk operations near the data, restricting permissions.
- ❌ Complex domain logic hidden in triggers.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | procedures and functions |
| [2. Advanced](advanced.en.md) | errors, TVPs, triggers, injection |
| [3. Expert](expert.en.md) | plan cache, temporary objects, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 07 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [transactions](../06-transactions/overview.en.md)
- Next: [JSON and XML](../08-json-xml/overview.en.md)
- Counterpart: [PostgreSQL: views and functions](../../../postgresql/modules/07-views-functions/overview.en.md)
