---
title: "Backups: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Backups: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-mssql-basics/basics.en.md), [transactions](../06-transactions/basics.en.md) · **Time:** ~2 h

## Recovery models

| Model | Log backups | Point-in-time restore |
|---|---|---|
| `SIMPLE` | no | no, only to the end of a backup |
| `FULL` | yes | yes, with an unbroken chain |
| `BULK_LOGGED` | yes | to the end of a backup; not to an arbitrary moment |

## First backup and restore

> ⚠ `RESTORE` with `REPLACE` overwrites a database. Practise only on the learning container.

```sql
ALTER DATABASE lab SET RECOVERY FULL;
CREATE TABLE t (id int, note varchar(20));
INSERT t VALUES (1, 'before full');

BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/full.bak' WITH CHECKSUM;
```

`VERIFYONLY` checks that a backup is readable but does not replace a trial restore.

## Beginner mistakes

- ❌ The `FULL` model without log backups: the log grows.
- ❌ Backups on the same disk as the database.
- ❌ Backups never restored.

## Sources

- [Recovery models](https://learn.microsoft.com/sql/relational-databases/backup-restore/recovery-models-sql-server?view=sql-server-ver16)
- [BACKUP](https://learn.microsoft.com/sql/t-sql/statements/backup-transact-sql?view=sql-server-ver16)

## Related materials

- [PostgreSQL: backups](../../../postgresql/modules/12-backups-and-recovery/overview.en.md)
