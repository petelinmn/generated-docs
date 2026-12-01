---
title: "Designing ride hailing"
lang: en
track: system-design
kind: recipe
doc: overview
slug: ride-hailing
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Designing ride hailing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to find the nearest driver among a million and assign a ride without double assignment.

## Key ideas

- The main load is the position stream.
- Nearby search goes by cells, neighbours included.
- An offer expires and belongs to one driver.
- Positions may be lost, rides may not.

## Minimal example

```csharp
var grid = new DriverGrid(cellKm: 1);
grid.Update("d1", new(0.4, 0.2));
var near = grid.Nearby(new(0, 0), radiusKm: 2);
```

## When to use and when not

- ✅ Searching for moving objects nearby.
- ❌ A thousand static points: a database spatial index is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, cells |
| [2. Advanced](advanced.en.md) | diagram, offering a ride |
| [3. Expert](expert.en.md) | partitions, failures, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Grid.cs) |
| 6. Tests | [code/Tests](code/Tests/RideTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- Alongside: [booking](../ticket-booking/overview.en.md), [autocomplete](../search-autocomplete/overview.en.md), [video platform](../video-platform/overview.en.md)
