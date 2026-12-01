---
title: "Exercises: Dapper"
lang: en
track: mssql
kind: library
doc: exercises
slug: dapper
part: 2
tags: [dapper,micro-orm,mapping,mssql,sql]
versions: "Dapper 2.1.100, .NET 11"
status: draft
updated: 2026-12-01
---

# Exercises: Dapper

🌐 [Русский](exercises.ru.md) · **English**

> The `items` table and connection `c`.

## 1. 🟢 All names

<details><summary>Hint</summary>

`QueryAsync<string>`.

</details>

<details><summary>Solution</summary>

```csharp
foreach (var name in await c.QueryAsync<string>("SELECT name FROM items ORDER BY id"))
    Console.WriteLine(name);
```

</details>

## 2. 🟡 Count and maximum in one call

<details><summary>Hint</summary>

`QueryMultipleAsync`.

</details>

<details><summary>Solution</summary>

```csharp
await using var grid = await c.QueryMultipleAsync("SELECT COUNT(*) FROM items; SELECT MAX(price) FROM items");
Console.WriteLine(await grid.ReadSingleAsync<int>());
Console.WriteLine(await grid.ReadSingleAsync<decimal>());
```

</details>

## 3. 🟡 A change in a transaction

<details><summary>Hint</summary>

`transaction: tx` and an open connection.

</details>

<details><summary>Solution</summary>

```csharp
await using var tx = await c.BeginTransactionAsync();
await c.ExecuteAsync("UPDATE items SET price = price + 1", transaction: tx);
await tx.RollbackAsync();
```

</details>
