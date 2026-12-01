---
title: "Резервные копии: продвинутая теория"
lang: ru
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

# Резервные копии: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Три вида копий

- **Полная** — основа цепочки.
- **Разностная** (differential) — изменения со времени последней полной.
- **Копия журнала** — записи журнала после предыдущей копии журнала.

Копию журнала нельзя сделать, пока не было полной: ошибка 4214.

```sql
INSERT t VALUES (2, 'after full');
BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/diff.bak' WITH DIFFERENTIAL, INIT, CHECKSUM;
INSERT t VALUES (3, 'after diff');
```

## Восстановление на момент времени

Сценарий: после этого кто-то удалил все строки. Запомним момент до удаления, сделаем копию журнала и восстановим в **новую** базу.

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

`NORECOVERY` оставляет базу готовой принять следующую копию; `RECOVERY` открывает её. Порядок: полная → последняя разностная → все копии журнала после неё.

## Хвост журнала

Перед восстановлением поверх повреждённой базы снимите копию «хвоста» журнала (`BACKUP LOG ... WITH NORECOVERY`), иначе изменения после последней копии пропадут.

## Источники

- [RESTORE](https://learn.microsoft.com/sql/t-sql/statements/restore-statements-transact-sql?view=sql-server-ver16)
- [Restore to a point in time](https://learn.microsoft.com/sql/relational-databases/backup-restore/restore-a-sql-server-database-to-a-point-in-time-full-recovery-model?view=sql-server-ver16)
- [Tail-log backups](https://learn.microsoft.com/sql/relational-databases/backup-restore/tail-log-backups-sql-server?view=sql-server-ver16)

## Связанные материалы

- [Высокая доступность](../11-high-availability/overview.ru.md)
