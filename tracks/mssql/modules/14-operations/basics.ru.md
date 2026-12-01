---
title: "Эксплуатация: базовая теория"
lang: ru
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

# Эксплуатация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](../01-mssql-basics/basics.ru.md), [резервные копии](../12-backups-and-recovery/basics.ru.md) · **Время:** ~2 ч

## Что делает администратор регулярно

| Задача | Чем |
|---|---|
| копии и пробное восстановление | `BACKUP`, `RESTORE` |
| проверка целостности | `DBCC CHECKDB` |
| статистика и индексы | `UPDATE STATISTICS`, `ALTER INDEX` |
| место на дисках и рост файлов | `sys.database_files` |
| расписания | SQL Server Agent |
| наблюдение | DMV, журнал ошибок |


```sql
DBCC CHECKDB ('lab') WITH NO_INFOMSGS;   -- no output means no errors found

SELECT name, type_desc, size * 8 / 1024 AS mb, growth, is_percent_growth FROM sys.database_files;
```

## Полезные настройки базы

```sql
SELECT page_verify_option_desc, is_auto_shrink_on, is_auto_close_on, compatibility_level, collation_name
FROM sys.databases WHERE name = DB_NAME();
-- CHECKSUM, 0, 0, 160, SQL_Latin1_General_CP1_CI_AS on the learning container
```

`AUTO_SHRINK` и `AUTO_CLOSE` держите выключенными.

## Ошибки новичка

- ❌ Регулярная усадка файлов.
- ❌ Копии есть, `CHECKDB` не запускается.

## Источники

- [DBCC CHECKDB](https://learn.microsoft.com/sql/t-sql/database-console-commands/dbcc-checkdb-transact-sql?view=sql-server-ver16)
- [sys.database_files](https://learn.microsoft.com/sql/relational-databases/system-catalog-views/sys-database-files-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: эксплуатация](../../../postgresql/modules/14-operations/overview.ru.md)
