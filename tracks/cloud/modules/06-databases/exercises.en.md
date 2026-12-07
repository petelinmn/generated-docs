---
title: "Exercises: 06 · Databases"
lang: en
track: cloud
kind: module
doc: exercises
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 06 · Databases

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A composite key

**Task:** one device writes too much; split the key into 10 buckets by record number and count distinct values.

**Expected result:** `10`.

<details><summary>Hint</summary>

`deviceId-number % 10`.

</details>

<details><summary>Solution</summary>

```csharp
var keys = Enumerable.Range(0, 1000).Select(i => $"sensor-1-{i % 10}");
Console.WriteLine(keys.Distinct().Count());
```

```text
10
```

</details>

## 2. An RU budget

**Task:** 200 reads of 1 RU and 30 writes of 6 RU per second: how many RU/s to provision in steps of 100?

**Expected result:** `400`.

<details><summary>Hint</summary>

Round up.

</details>

<details><summary>Solution</summary>

```csharp
var needed = 200 * 1 + 30 * 6;
Console.WriteLine((needed + 99) / 100 * 100);
```

```text
400
```

</details>

## 3. Retry delays

**Task:** print six delays: start at 5 seconds, double, cap at 60.

**Expected result:** `5 10 20 40 60 60`.

<details><summary>Hint</summary>

`Math.Min`.

</details>

<details><summary>Solution</summary>

```csharp
var delay = 5;
var delays = new List<int>();
for (var i = 0; i < 6; i++)
{
    delays.Add(delay);
    delay = Math.Min(delay * 2, 60);
}
Console.WriteLine(string.Join(" ", delays));
```

```text
5 10 20 40 60 60
```

</details>
