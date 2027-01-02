---
title: "High availability"
lang: en
track: mssql
kind: module
doc: overview
slug: 11-high-availability
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# High availability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

FCI, availability groups, log shipping and replication solve different problems; RPO and RTO drive the choice.

## Key ideas

- Synchrony prevents loss at the price of latency.
- HA does not replace backups.
- Carry instance objects separately.

## Minimal example

```sql
SELECT SERVERPROPERTY('IsHadrEnabled');
```

## When to use and when not

- ✅ When downtime is expensive.
- ❌ Without people and procedures able to run it.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | RPO/RTO and approaches |
| [2. Advanced](advanced.en.md) | AG modes, log shipping, replication |
| [3. Expert](expert.en.md) | limits, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 11 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [backups](../12-backups-and-recovery/overview.en.md)
- Next: [operations](../14-operations/overview.en.md)
- Counterpart: [PostgreSQL: replication](../../../postgresql/modules/11-replication/overview.en.md)
