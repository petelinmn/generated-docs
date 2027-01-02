---
title: "Backups and recovery"
lang: en
track: mssql
kind: module
doc: overview
slug: 12-backups-and-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2027-01-02
---

# Backups and recovery

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Full, differential and log backups bring a database back, including to a chosen moment.

## Key ideas

- The recovery model decides what is possible.
- A backup not proven by a restore is not a backup.
- In `FULL` the log must be backed up.

## Minimal example

```sql
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM;
```

## When to use and when not

- ✅ Always for data you care about.
- ❌ `SIMPLE` where losing everything since the last backup is unacceptable.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | models and the first backup |
| [2. Advanced](advanced.en.md) | the chain and point-in-time restore |
| [3. Expert](expert.en.md) | options, gotchas |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql 12 level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [transactions](../06-transactions/overview.en.md)
- Next: [high availability](../11-high-availability/overview.en.md), [security](../13-security/overview.en.md)
- Counterpart: [PostgreSQL: backups](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
