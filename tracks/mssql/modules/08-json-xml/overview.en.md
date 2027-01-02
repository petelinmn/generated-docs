---
title: "JSON and XML"
lang: en
track: mssql
kind: module
doc: overview
slug: 08-json-xml
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# JSON and XML

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

SQL Server reads, builds and modifies JSON with functions; XML has its own type.

## Key ideas

- JSON lives in `nvarchar` with an `ISJSON` check.
- `JSON_VALUE` gives a scalar, `JSON_QUERY` a fragment.
- `OPENJSON` and `FOR JSON` convert between rows and documents.
- Index computed columns.

## Minimal example

```sql
SELECT JSON_VALUE(N'{"a":1}', '$.a');
```

## When to use and when not

- ✅ Varied attributes, data exchange.
- ❌ The core relational model.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | reading, `FOR JSON` |
| [2. Advanced](advanced.en.md) | `OPENJSON`, modifying, indexes |
| [3. Expert](expert.en.md) | modes, XML, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 08 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [queries](../02-tsql-queries/overview.en.md)
- Next: [performance](../09-performance-plans/overview.en.md)
- Counterpart: [PostgreSQL: JSONB](../../../postgresql/modules/08-json-and-operators/overview.en.md)
