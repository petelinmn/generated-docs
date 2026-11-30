---
title: "Упражнения: бронирование"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: ticket-booking
part: 3
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Упражнения: бронирование

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Соседние места

**Задача:** первый блок из `count` свободных мест подряд.

<details><summary>Решение</summary>

```csharp
// Exercise 1: the first block of adjacent free seats in a row (true = free).
public static int FindAdjacent(IReadOnlyList<bool> row, int count)
{
    var run = 0;
    for (var i = 0; i < row.Count; i++)
    {
        run = row[i] ? run + 1 : 0;
        if (run == count) return i - count + 1;
    }
    return -1;
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 2. 🟢 Скорость впуска

**Задача:** сервис держит 2000 запросов в секунду, покупатель делает 5.

<details><summary>Решение</summary>

```csharp
// Exercise 2: how many buyers to admit per second so the booking service is not overloaded.
public static int AdmissionPerSecond(int serviceRequestsPerSecond, int requestsPerBuyer) =>
    serviceRequestsPerSecond / requestsPerBuyer;
```

[Exercises.cs](code/Solutions/Exercises.cs)

400 покупателей в секунду; это грубая оценка без запаса.

</details>

## 3. 🟡 Порядок блокировок

**Задача:** исключить взаимную блокировку при выборе нескольких мест.

<details><summary>Решение</summary>

```csharp
// Exercise 3: lock rows in one global order, so two buyers cannot deadlock each other.
public static IReadOnlyList<string> LockOrder(IEnumerable<string> seats) =>
    seats.Distinct().Order(StringComparer.Ordinal).ToList();
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>
