---
title: "Dapper: advanced"
lang: en
track: mssql
kind: library
doc: advanced
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Dapper: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Several result sets

```csharp
await using var multi = await c.QueryMultipleAsync(
    "SELECT COUNT(*) FROM items; SELECT TOP 2 name FROM items ORDER BY id");
var count = await multi.ReadSingleAsync<int>();
var names = await multi.ReadAsync<string>();
```

## Several objects from a row

```csharp
record Book(int Id, string Title);
record Author(int Id, string Name);

var rows = await c.QueryAsync<Book, Author, string>(
    "SELECT b.Id, b.Title, a.Id, a.Name FROM b JOIN a ON a.Id=b.AId ORDER BY b.Id",
    (b, a) => $"{a.Name}:{b.Title}",
    splitOn: "Id");
```

`splitOn` names the column where the next object begins; `Id` is expected by default.

## Output parameters

```csharp
var p = new DynamicParameters();
p.Add("out", dbType: DbType.Int32, direction: ParameterDirection.Output);
await c.ExecuteAsync("SET @out = 5", p);
var value = p.Get<int>("out");   // 5
```

## Buffering

`QueryAsync` reads everything into memory by default. For streaming:

```csharp
await foreach (var id in c.QueryUnbufferedAsync<int>("SELECT Id FROM b ORDER BY Id"))
    Console.Write(id + " ");
```

The connection is busy until enumeration ends; in this example it is opened beforehand.

## Sources

- [Dapper README](https://github.com/DapperLib/Dapper)

## Related materials

- [Transactions](../../modules/06-transactions/overview.en.md)
