---
title: "Упражнения: 13 · Надёжность и аварийное восстановление"
lang: ru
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

# Упражнения: 13 · Надёжность и аварийное восстановление

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Составная доступность

**Задача:** посчитайте доступность цепочки 99,95% × 99,99% × 99,9%.

**Ожидаемый результат:** `99.840%`.

<details><summary>Подсказка</summary>

Перемножьте доли.

</details>

<details><summary>Решение</summary>

```csharp
var total = new[] { 0.9995, 0.9999, 0.999 }.Aggregate(1.0, (a, b) => a * b);
Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{total * 100:F3}%"));
```

```text
99.840%
```

</details>

## 2. Выбор избыточности

**Задача:** функция по требованиям «зона», «регион» возвращает LRS, ZRS, GRS или GZRS.

**Ожидаемый результат:** `LRS ZRS GRS GZRS`.

<details><summary>Подсказка</summary>

Две булевы переменные.

</details>

<details><summary>Решение</summary>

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

## 3. Укладываемся ли в RPO

**Задача:** по временам копий (в минутах) найдите худшую возможную потерю и сравните с RPO 15 минут.

**Ожидаемый результат:** `worst gap: 25, meets RPO: False`.

<details><summary>Подсказка</summary>

Максимальный интервал между соседними копиями.

</details>

<details><summary>Решение</summary>

```csharp
int[] backups = [0, 10, 20, 45, 55];
var worst = backups.Zip(backups.Skip(1), (a, b) => b - a).Max();
Console.WriteLine($"worst gap: {worst}, meets RPO: {worst <= 15}");
```

```text
worst gap: 25, meets RPO: False
```

</details>
