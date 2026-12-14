---
title: "Operations: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 14-operations
part: 3
tags: [mssql,operations,dmv,tempdb,checkdb,monitoring]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Operations: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](../01-mssql-basics/basics.en.md), [backups](../12-backups-and-recovery/basics.en.md) · **Time:** ~2 h

## What an administrator does regularly

| Task | With |
|---|---|
| backups and trial restores | `BACKUP`, `RESTORE` |
| integrity checks | `DBCC CHECKDB` |
| statistics and indexes | `UPDATE STATISTICS`, `ALTER INDEX` |
| disk space and file growth | `sys.database_files` |
| schedules | SQL Server Agent |
| observation | DMVs, the error log |


```sql
DBCC CHECKDB ('lab') WITH NO_INFOMSGS;   -- no output means no errors found

SELECT name, type_desc, size * 8 / 1024 AS mb, growth, is_percent_growth FROM sys.database_files;
```

## Useful database settings

```sql
SELECT page_verify_option_desc, is_auto_shrink_on, is_auto_close_on, compatibility_level, collation_name
FROM sys.databases WHERE name = DB_NAME();
-- CHECKSUM, 0, 0, 160, SQL_Latin1_General_CP1_CI_AS on the learning container
```

Keep `AUTO_SHRINK` and `AUTO_CLOSE` off.

## Beginner mistakes

- ❌ Regular file shrinking.
- ❌ Backups exist, `CHECKDB` never runs.

## Sources

- [DBCC CHECKDB](https://learn.microsoft.com/sql/t-sql/database-console-commands/dbcc-checkdb-transact-sql?view=sql-server-ver16)
- [sys.database_files](https://learn.microsoft.com/sql/relational-databases/system-catalog-views/sys-database-files-transact-sql?view=sql-server-ver16)

## Related materials

- [PostgreSQL: operations](../../../postgresql/modules/14-operations/overview.en.md)
