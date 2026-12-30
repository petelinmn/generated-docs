---
title: "Backups and recovery"
lang: en
track: postgresql
kind: module
doc: overview
slug: 12-backups-and-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Backups and recovery

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Backups bring data back after loss or a mistake. Logical ones copy the objects of one database, physical ones the cluster files, and a WAL archive adds point-in-time recovery.

## Key ideas

- A replica is not a backup.
- `pg_dump` gives a consistent snapshot of one database, without roles.
- `pg_restore` restores archives selectively, but `-t` pulls no dependencies.
- `pg_basebackup` copies the cluster; with a WAL archive PITR is possible.
- A backup is good only after a trial restore.

## Minimal example

```bash
pg_dump -U postgres -Fc -d shop -f /tmp/shop.dump
createdb -U postgres restored
pg_restore -U postgres -d restored /tmp/shop.dump
```

## When to use and when not

- ✅ Dumps for moves, selective restore, small databases.
- ✅ Physical backup with WAL for large databases and a small RPO.
- ❌ Dumps only, when losing a day of data is unacceptable.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | kinds of backups, `pg_dump`, restoring, roles |
| [2. Advanced](advanced.en.md) | selective restore, `pg_basebackup`, WAL archive, PITR |
| [3. Expert](expert.en.md) | reference, incremental backups, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn postgresql 12-backups-and-recovery level 5` |
| 6. Tests | not created yet — `/learn postgresql 12-backups-and-recovery level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [01 · Basics](../01-postgresql-basics/overview.en.md), [11 · Replication](../11-replication/overview.en.md)
- Next: the following module of the [PostgreSQL roadmap](../../overview.en.md)
- The same idea in other tracks: [multi-region and recovery](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)
- [pg_dump](../../tools/pg-dump/overview.en.md)
- [MSSQL: backups](../../../mssql/modules/12-backups-and-recovery/overview.en.md)
- Backups in ClickHouse: [Operations and security](../../../clickhouse/modules/12-operations-and-security/overview.en.md)
- [Oracle: backup and RMAN](../../../oracle/modules/11-backup-and-rman/overview.en.md)
