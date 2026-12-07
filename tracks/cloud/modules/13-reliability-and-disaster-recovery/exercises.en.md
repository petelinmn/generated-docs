---
title: "Exercises: 13 · Reliability and disaster recovery"
lang: en
track: cloud
kind: module
doc: exercises
slug: 13-reliability-and-disaster-recovery
part: 3
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: 13 · Reliability and disaster recovery

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Composite availability

**Task:** compute the availability of 99.95% × 99.99% × 99.9% in series.

**Expected result:** `99.840%`.

<details><summary>Hint</summary>

Multiply the fractions.

</details>

<details><summary>Solution</summary>

```csharp
var total = new[] { 0.9995, 0.9999, 0.999 }.Aggregate(1.0, (a, b) => a * b);
Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{total * 100:F3}%"));
```

```text
99.840%
```

</details>

## 2. Choosing redundancy

**Task:** a function that returns LRS, ZRS, GRS or GZRS from the "zone" and "region" requirements.

**Expected result:** `LRS ZRS GRS GZRS`.

<details><summary>Hint</summary>

Two booleans.

</details>

<details><summary>Solution</summary>

```csharp
string Pick(bool zone, bool region) => (zone, region) switch
{
    (false, false) => "LRS",
    (true, false) => "ZRS",
    (false, true) => "GRS",
    _ => "GZRS",
};

Console.WriteLine(string.Join(" ", Pick(false, false), Pick(true, false), Pick(false, true), Pick(true, true)));
```

```text
LRS ZRS GRS GZRS
```

</details>

## 3. Meeting the RPO

**Task:** from backup times (in minutes) find the worst possible loss and compare with a 15-minute RPO.

**Expected result:** `worst gap: 25, meets RPO: False`.

<details><summary>Hint</summary>

The largest gap between neighbouring backups.

</details>

<details><summary>Solution</summary>

```csharp
int[] backups = [0, 10, 20, 45, 55];
var worst = backups.Zip(backups.Skip(1), (a, b) => b - a).Max();
Console.WriteLine($"worst gap: {worst}, meets RPO: {worst <= 15}");
```

```text
worst gap: 25, meets RPO: False
```

</details>
