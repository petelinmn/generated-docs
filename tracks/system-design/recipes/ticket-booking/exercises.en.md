---
title: "Exercises: booking"
lang: en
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

# Exercises: booking

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Adjacent seats

**Task:** the first block of `count` free seats in a row.

<details><summary>Solution</summary>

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

## 2. 🟢 Admission rate

**Task:** the service takes 2000 requests per second, a buyer makes 5.

<details><summary>Solution</summary>

```csharp
// Exercise 2: how many buyers to admit per second so the booking service is not overloaded.
public static int AdmissionPerSecond(int serviceRequestsPerSecond, int requestsPerBuyer) =>
    serviceRequestsPerSecond / requestsPerBuyer;
```

[Exercises.cs](code/Solutions/Exercises.cs)

400 buyers per second; a rough estimate with no headroom.

</details>

## 3. 🟡 Lock ordering

**Task:** rule out deadlock when several seats are chosen.

<details><summary>Solution</summary>

```csharp
// Exercise 3: lock rows in one global order, so two buyers cannot deadlock each other.
public static IReadOnlyList<string> LockOrder(IEnumerable<string> seats) =>
    seats.Distinct().Order(StringComparer.Ordinal).ToList();
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>
