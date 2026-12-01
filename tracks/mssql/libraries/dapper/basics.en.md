---
title: "Dapper: basics"
lang: en
track: mssql
kind: library
doc: basics
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Microsoft.Data.SqlClient](../sqlclient/basics.en.md)

Dapper is a set of extension methods over a connection: you write SQL, it maps rows to objects.

```bash
dotnet add package Dapper
```

```csharp
record Item(int Id, string Name, decimal Price);

var one = await c.QuerySingleOrDefaultAsync<Item>(
    "SELECT id,name,price FROM items WHERE id=@id", new { id = 1 });

var changed = await c.ExecuteAsync(
    "INSERT items(name,price) VALUES(@Name,@Price)",
    new[] { new { Name = "m1", Price = 1m }, new { Name = "m2", Price = 2m } });   // 2

var ids = await c.QueryAsync<int>("SELECT id FROM items WHERE id IN @ids", new { ids = new[] { 1, 3, 4 } });
```

| Method | Expected rows |
|---|---|
| `QueryAsync` | any number |
| `QuerySingleAsync` | exactly one |
| `QuerySingleOrDefaultAsync` | zero or one |
| `QueryFirstAsync` | at least one, the first is taken |
| `ExecuteAsync` | changes, returns the row count |
| `ExecuteScalarAsync` | one value |

Dapper opens a closed connection itself and then closes it.

## Sources

- [Dapper README](https://github.com/DapperLib/Dapper)

## Related materials

- [Dapper in the C# track](../../../csharp/libraries/dapper/overview.en.md)
