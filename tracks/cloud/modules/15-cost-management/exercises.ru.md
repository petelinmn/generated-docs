---
title: "Упражнения: 15 · Стоимость"
lang: ru
track: cloud
kind: module
doc: exercises
slug: 15-cost-management
part: 3
tags: [cost, finops, reservations, spot-vm, budget]
versions: "Microsoft Cost Management; Azure Retail Prices API 2023-01-01-preview; .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: 15 · Стоимость

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Точка окупаемости

**Задача:** при pay-as-you-go 100 в месяц и резерве 62 найдите долю времени работы, с которой резерв выгоден.

**Ожидаемый результат:** `62%`.

<details><summary>Подсказка</summary>

Приравняйте две стоимости.

</details>

<details><summary>Решение</summary>

```csharp
decimal onDemand = 100, reserved = 62;
Console.WriteLine($"{reserved / onDemand * 100:0}%");
```

```text
62%
```

</details>

## 2. Расписание выключения

**Задача:** сколько процентов часов экономит работа 10 часов в будни вместо круглосуточной недели?

**Ожидаемый результат:** `70%`.

<details><summary>Подсказка</summary>

В неделе 168 часов.

</details>

<details><summary>Решение</summary>

```csharp
const int week = 24 * 7, used = 10 * 5;
Console.WriteLine($"{(week - used) * 100.0 / week:0}%");
```

```text
70%
```

</details>

## 3. Расходы по тегу

**Задача:** сгруппируйте расходы по тегу `team`, выделив ресурсы без тега.

**Ожидаемый результат:** `(none): 40, shop: 70`.

<details><summary>Подсказка</summary>

`GetValueOrDefault`.

</details>

<details><summary>Решение</summary>

```csharp
(decimal Cost, Dictionary<string, string> Tags)[] resources =
[
    (50, new() { ["team"] = "shop" }),
    (40, new()),
    (20, new() { ["team"] = "shop" }),
];
var report = resources
    .GroupBy(r => r.Tags.GetValueOrDefault("team", "(none)"))
    .OrderBy(g => g.Key, StringComparer.Ordinal)
    .Select(g => $"{g.Key}: {g.Sum(r => r.Cost)}");
Console.WriteLine(string.Join(", ", report));
```

```text
(none): 40, shop: 70
```

</details>
