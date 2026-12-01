---
title: "Backups: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Backups: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Three kinds of backup

- **Full**: the base of the chain.
- **Differential**: changes since the last full one.
- **Log**: log records since the previous log backup.

A log backup is impossible before any full one: error 4214.

```sql
INSERT t VALUES (2, 'after full');
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/diff.bak' WITH DIFFERENTIAL, INIT, CHECKSUM;
INSERT t VALUES (3, 'after diff');
```

## Point-in-time restore

Scenario: after that somebody deleted every row. Remember a moment before the deletion, back up the log and restore into a **new** database.

```sql
CREATE TABLE ##stop (s datetime2);
WAITFOR DELAY '00:00:02';
INSERT ##stop VALUES (SYSDATETIME());
WAITFOR DELAY '00:00:02';
DELETE FROM t;
BACKUP LOG lab TO DISK = '/var/opt/mssql/data/log.trn' WITH INIT, CHECKSUM;
GO
DECLARE @s datetime2 = (SELECT s FROM ##stop);
RESTORE DATABASE lab_copy FROM DISK = '/var/opt/mssql/data/full.bak'
    WITH MOVE 'lab' TO '/var/opt/mssql/data/lab_copy.mdf',
         MOVE 'lab_log' TO '/var/opt/mssql/data/lab_copy.ldf', NORECOVERY, REPLACE;
RESTORE DATABASE lab_copy FROM DISK = '/var/opt/mssql/data/diff.bak' WITH NORECOVERY;
RESTORE LOG lab_copy FROM DISK = '/var/opt/mssql/data/log.trn' WITH STOPAT = @s, RECOVERY;

SELECT id, note FROM lab_copy.dbo.t ORDER BY id;   -- all three rows
SELECT COUNT(*) FROM t;                            -- 0 in the source
```

`NORECOVERY` keeps the database ready for the next backup; `RECOVERY` opens it. The order is full → last differential → all log backups after it.

## The tail of the log

Before restoring over a damaged database back up the log "tail" (`BACKUP LOG ... WITH NORECOVERY`), otherwise changes after the last backup are lost.

## Sources

- [RESTORE](https://learn.microsoft.com/sql/t-sql/statements/restore-statements-transact-sql?view=sql-server-ver16)
- [Restore to a point in time](https://learn.microsoft.com/sql/relational-databases/backup-restore/restore-a-sql-server-database-to-a-point-in-time-full-recovery-model?view=sql-server-ver16)
- [Tail-log backups](https://learn.microsoft.com/sql/relational-databases/backup-restore/tail-log-backups-sql-server?view=sql-server-ver16)

## Related materials

- [High availability](../11-high-availability/overview.en.md)
