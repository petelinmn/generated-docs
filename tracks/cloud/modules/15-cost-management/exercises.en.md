---
title: "Exercises: 15 · Cost management"
lang: en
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

# Exercises: 15 · Cost management

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Break-even

**Task:** with pay-as-you-go at 100 a month and a reservation at 62, find the share of running time from which the reservation wins.

**Expected result:** `62%`.

<details><summary>Hint</summary>

Set the two costs equal.

</details>

<details><summary>Solution</summary>

```csharp
decimal onDemand = 100, reserved = 62;
Console.WriteLine($"{reserved / onDemand * 100:0}%");
```

```text
62%
```

</details>

## 2. Shutdown schedule

**Task:** what percentage of hours is saved by running 10 hours on weekdays instead of the whole week?

**Expected result:** `70%`.

<details><summary>Hint</summary>

A week has 168 hours.

</details>

<details><summary>Solution</summary>

```csharp
const int week = 24 * 7, used = 10 * 5;
Console.WriteLine($"{(week - used) * 100.0 / week:0}%");
```

```text
70%
```

</details>

## 3. Spend by tag

**Task:** group spend by the `team` tag, showing untagged resources separately.

**Expected result:** `(none): 40, shop: 70`.

<details><summary>Hint</summary>

`GetValueOrDefault`.

</details>

<details><summary>Solution</summary>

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
