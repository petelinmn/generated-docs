---
title: "Миграции схемы: минимальное решение"
lang: ru
track: mssql
kind: recipe
doc: basics
slug: schema-migrations
part: 2
tags: [mssql,migrations,ddl,zero-downtime,deployment]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Миграции схемы: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [DDL](../../modules/03-data-modeling-ddl/basics.ru.md), [транзакции](../../modules/06-transactions/basics.ru.md)

## Идея

Каждое изменение схемы — пронумерованный скрипт в репозитории; таблица версий помнит применённые.


```sql
CREATE TABLE schema_version (version int PRIMARY KEY, applied_at datetime2 NOT NULL DEFAULT SYSUTCDATETIME());
```
```sql
SET XACT_ABORT ON;
BEGIN TRAN;
EXEC sp_getapplock @Resource = 'migrations', @LockMode = 'Exclusive';
IF NOT EXISTS (SELECT 1 FROM schema_version WHERE version = 1)
BEGIN
    CREATE TABLE customers (id int IDENTITY PRIMARY KEY, name nvarchar(100) NOT NULL);
    INSERT schema_version (version) VALUES (1);
    PRINT 'applied 1';
END
ELSE PRINT 'skipped 1';
COMMIT;
```

Повторный запуск печатает `skipped 1`. `sp_getapplock` не даёт двум экземплярам приложения мигрировать одновременно. Многие DDL-инструкции откатываются вместе с транзакцией.

## Источники

- [sp_getapplock](https://learn.microsoft.com/sql/relational-databases/system-stored-procedures/sp-getapplock-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [EF Core и миграции](../../../csharp/modules/15-ef-core/overview.ru.md)
