---
title: "SQL Server basics"
lang: en
track: mssql
kind: module
doc: overview
slug: 01-mssql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [mssql,sql-server,sqlcmd,schema,batch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# SQL Server basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

SQL Server is a relational database: an instance holds databases, databases hold schemas and objects. You work with it in T-SQL through `sqlcmd`, SSMS or a driver.

## Key ideas

- `GO` separates batches on the client side.
- Name objects with their schema.
- `nvarchar` and `N'...'` for Unicode.
- The collation defines string comparison.
- In scripts: `-b` and `-I`.

## Minimal example

```sql
SELECT @@VERSION;
SELECT name FROM sys.databases ORDER BY name;
```

## When to use and when not

- ✅ .NET backends, transactional systems.
- ❌ When Microsoft licensing and ecosystem do not fit.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | structure, `sqlcmd`, the first table |
| [2. Advanced](advanced.en.md) | batches, scripts, collation, metadata |
| [3. Expert](expert.en.md) | reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn mssql 01-mssql-basics level 5` |
| 6. Tests | not created yet — `/learn mssql 01-mssql-basics level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Next: [T-SQL queries](../02-tsql-queries/overview.en.md)
- The same idea in other tracks: [PostgreSQL](../../../postgresql/modules/01-postgresql-basics/overview.en.md)
- [Cloud: databases](../../../cloud/modules/06-databases/overview.en.md)
