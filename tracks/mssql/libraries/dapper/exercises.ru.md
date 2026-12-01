---
title: "Упражнения: Dapper"
lang: ru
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

# Упражнения: Dapper

🌐 **Русский** · [English](exercises.en.md)

> Таблица `items` и соединение `c`.

## 1. 🟢 Все имена

<details><summary>Подсказка</summary>

`QueryAsync<string>`.

</details>

<details><summary>Решение</summary>

```csharp
foreach (var name in await c.QueryAsync<string>("SELECT name FROM items ORDER BY id"))
    Console.WriteLine(name);
```

</details>

## 2. 🟡 Количество и максимум за один вызов

<details><summary>Подсказка</summary>

`QueryMultipleAsync`.

</details>

<details><summary>Решение</summary>

```csharp
await using var grid = await c.QueryMultipleAsync("SELECT COUNT(*) FROM items; SELECT MAX(price) FROM items");
Console.WriteLine(await grid.ReadSingleAsync<int>());
Console.WriteLine(await grid.ReadSingleAsync<decimal>());
```

</details>

## 3. 🟡 Изменение в транзакции

<details><summary>Подсказка</summary>

`transaction: tx` и открытое соединение.

</details>

<details><summary>Решение</summary>

```csharp
await using var tx = await c.BeginTransactionAsync();
await c.ExecuteAsync("UPDATE items SET price = price + 1", transaction: tx);
await tx.RollbackAsync();
```

</details>
