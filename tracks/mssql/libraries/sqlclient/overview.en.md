---
title: "Microsoft.Data.SqlClient"
lang: en
track: mssql
kind: library
doc: overview
slug: sqlclient
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The SQL Server ADO.NET driver, the base of data access in .NET.

## Key ideas

- Open late, close early.
- Typed parameters.
- A connection pool.

## Minimal example

```csharp
await using var c = new SqlConnection(connectionString);
await c.OpenAsync();
```

## When to use and when not

- ✅ Control and performance.
- ❌ Lots of repetitive mapping: take Dapper or EF Core.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | connecting and querying |
| [2. Advanced](advanced.en.md) | pool, transactions, bulk |
| [3. Expert](expert.en.md) | retries, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql sqlclient level 6` |

## Related materials

- Alongside: [Dapper](../dapper/overview.en.md), [EF Core](../../../csharp/modules/15-ef-core/overview.en.md)
- Prerequisites: [transactions](../../modules/06-transactions/overview.en.md)
- [ClickHouse.Driver — the .NET ClickHouse client](../../../clickhouse/libraries/clickhouse-driver-dotnet/overview.en.md)
