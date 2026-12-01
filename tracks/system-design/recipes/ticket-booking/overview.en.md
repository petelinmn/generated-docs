---
title: "Designing ticket booking"
lang: en
track: system-design
kind: recipe
doc: overview
slug: ticket-booking
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [booking,concurrency,optimistic-locking,waiting-room,holds,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing ticket booking

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to sell seats under a load spike without selling one twice: holds, locks, a queue.

## Key ideas

- Check and write are atomic.
- A hold expires.
- Cache for viewing, decide in the database.
- A queue absorbs the spike.
- Payment and hold are coordinated, with a refund path.

## Minimal example

```csharp
var map = new SeatMap(TimeProvider.System, TimeSpan.FromMinutes(10));
if (map.TryHold("ann", "A1", "A2"))
    map.TryConfirm("ann", "A1", "A2");
```

## When to use and when not

- ✅ A limited resource with contention: seats, slots, stock.
- ❌ An unlimited product: no holds needed.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, holds |
| [2. Advanced](advanced.en.md) | locking, waiting room |
| [3. Expert](expert.en.md) | payment, scale, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Hold.cs) |
| 6. Tests | [code/Tests](code/Tests/BookingTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [consistency](../../modules/07-consistency-and-cap/overview.en.md)
- Alongside: [payment system](../payment-system/overview.en.md), [file storage](../file-storage/overview.en.md)
- [Recipe: ride hailing](../ride-hailing/overview.en.md)
