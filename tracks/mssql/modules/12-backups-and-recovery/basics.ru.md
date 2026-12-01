---
title: "Резервные копии: базовая теория"
lang: ru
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

# Резервные копии: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-mssql-basics/basics.ru.md), [транзакции](../06-transactions/basics.ru.md) · **Время:** ~2 ч

## Модели восстановления

| Модель | Копии журнала | Восстановление на момент времени |
|---|---|---|
| `SIMPLE` | нет | нет, только до конца копии |
| `FULL` | да | да, при непрерывной цепочке |
| `BULK_LOGGED` | да | до конца копии; не на произвольный момент |

## Первая копия и восстановление

> ⚠ `RESTORE` с `REPLACE` затирает базу. Упражняйтесь только на учебном контейнере.

```sql
ALTER DATABASE lab SET RECOVERY FULL;
CREATE TABLE t (id int, note varchar(20));
INSERT t VALUES (1, 'before full');

BACKUP DATABASE lab TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/full.bak' WITH CHECKSUM;
```

`VERIFYONLY` проверяет читаемость копии, но не заменяет пробное восстановление.

## Ошибки новичка

- ❌ Модель `FULL` без копий журнала: журнал растёт.
- ❌ Копии на том же диске, что и база.
- ❌ Копии, которые ни разу не восстанавливали.

## Источники

- [Recovery models](https://learn.microsoft.com/sql/relational-databases/backup-restore/recovery-models-sql-server?view=sql-server-ver16)
- [BACKUP](https://learn.microsoft.com/sql/t-sql/statements/backup-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: резервные копии](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)
