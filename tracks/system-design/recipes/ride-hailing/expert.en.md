---
title: "Ride hailing: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: ride-hailing
part: 3
tags: [ride-hailing,geospatial,grid-index,dispatch,real-time,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Ride hailing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Partitioning by geography

A partition is a region. A query near a border also looks into the neighbour. A driver crossing a border moves: add to the new one first, then remove from the old, so they never vanish.

## Losing the location index

An in-memory index rebuilds itself within a few update intervals, so it need not be stored durably. Rides must not be lost.

## Failures

| Failure | Response |
|---|---|
| an index node dies | another takes the region, data arrives again |
| a driver loses connection | the position expires by TTL and is excluded |
| `accept` after the time limit | refused, the order is elsewhere |
| the dispatcher restarts | ride state from the database, offers expire |

## Interview questions

**1. Why not an ordinary index on latitude and longitude?**

<details><summary>Answer</summary>

Two separate ranges narrow poorly; spatial indexes and cells solve that. For constantly moving points cheap updates matter too.

</details>

**2. How do you pick the cell size?**

<details><summary>Answer</summary>

A trade-off: small means many cells to visit, large means many irrelevant drivers.

</details>

**3. What about an airport?**

<details><summary>Answer</summary>

A queue of drivers instead of "nearest".

</details>

**4. How do you avoid assigning a ride twice?**

<details><summary>Answer</summary>

An atomic check on accept; in a database, a conditional update on state.

</details>

## Related materials

- [Consistency](../../modules/07-consistency-and-cap/overview.en.md)
- [Messenger: persistent connections](../chat-messenger/overview.en.md)

## Sources

- [Geode pattern](https://learn.microsoft.com/azure/architecture/patterns/geodes)
