---
title: "Dapper"
lang: en
track: mssql
kind: library
doc: overview
slug: dapper
part: 2
levels: [1, 2, 3, 4]
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A micro-ORM: your SQL plus object mapping. Here with SQL Server.

## Key ideas

- Parameters as an anonymous object.
- Pick the method by row count.
- No change tracking.

## Minimal example

```csharp
var names = await c.QueryAsync<string>("SELECT name FROM items");
```

## When to use and when not

- ✅ Control over SQL without manual reading.
- ❌ When you need a model and migrations.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | queries and parameters |
| [2. Advanced](advanced.en.md) | multi-mapping, streaming |
| [3. Expert](expert.en.md) | gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql dapper level 6` |

## Related materials

- Prerequisites: [SqlClient](../sqlclient/overview.en.md)
- Alongside: [Dapper in C#](../../../csharp/libraries/dapper/overview.en.md)
