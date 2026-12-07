---
title: "Упражнения: 06 · Базы данных"
lang: ru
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

# Упражнения: 06 · Базы данных

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Составной ключ

**Задача:** устройство пишет слишком много; разбейте ключ на 10 «ведёр» по номеру записи и посчитайте разные значения.

**Ожидаемый результат:** `10`.

<details><summary>Подсказка</summary>

`deviceId-номер % 10`.

</details>

<details><summary>Решение</summary>

```csharp
var keys = Enumerable.Range(0, 1000).Select(i => $"sensor-1-{i % 10}");
Console.WriteLine(keys.Distinct().Count());
```

```text
10
```

</details>

## 2. Бюджет RU

**Задача:** 200 чтений по 1 RU и 30 записей по 6 RU в секунду: сколько RU/s назначить с шагом 100?

**Ожидаемый результат:** `400`.

<details><summary>Подсказка</summary>

Округление вверх.

</details>

<details><summary>Решение</summary>

```csharp
var needed = 200 * 1 + 30 * 6;
Console.WriteLine((needed + 99) / 100 * 100);
```

```text
400
```

</details>

## 3. Паузы повторов

**Задача:** выведите шесть пауз: начало 5 секунд, удвоение, потолок 60.

**Ожидаемый результат:** `5 10 20 40 60 60`.

<details><summary>Подсказка</summary>

`Math.Min`.

</details>

<details><summary>Решение</summary>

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
