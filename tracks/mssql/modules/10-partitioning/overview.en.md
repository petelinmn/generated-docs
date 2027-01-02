---
title: "Partitioning"
lang: en
track: mssql
kind: module
doc: overview
slug: 10-partitioning
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,partitioning,partition-switch,sliding-window]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Partitioning

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A large table is split into partitions by a key so whole periods can be managed.

## Key ideas

- Function, scheme, table.
- `SWITCH` moves by metadata.
- A unique index includes the partitioning key.
- It is management first, not speed.

## Minimal example

```sql
CREATE PARTITION FUNCTION pf (date) AS RANGE RIGHT FOR VALUES ('2026-01-01');
CREATE PARTITION SCHEME ps AS PARTITION pf ALL TO ([PRIMARY]);
```

## When to use and when not

- ✅ Large tables with removal by period.
- ❌ Small tables.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | objects and boundaries |
| [2. Advanced](advanced.en.md) | `SWITCH`, `SPLIT`, sliding window |
| [3. Expert](expert.en.md) | gotchas, alignment |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 10 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [indexes](../05-indexes/overview.en.md)
- Next: [high availability](../11-high-availability/overview.en.md)
- Counterpart: [PostgreSQL: partitioning](../../../postgresql/modules/10-partitioning/overview.en.md)
