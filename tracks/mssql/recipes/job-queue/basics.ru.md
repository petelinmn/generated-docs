---
title: "Очередь заданий: минимальное решение"
lang: ru
track: mssql
kind: recipe
doc: basics
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Очередь заданий: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [транзакции и блокировки](../../modules/06-transactions/basics.ru.md)

## Задача

Несколько воркеров берут задания из таблицы так, чтобы одно задание не досталось двоим и никто не ждал чужую блокировку.

```sql
CREATE TABLE jobs (
    id int IDENTITY PRIMARY KEY,
    payload nvarchar(50),
    status varchar(10) NOT NULL DEFAULT 'new',
    attempts int NOT NULL DEFAULT 0,
    locked_until datetime2 NULL);
CREATE INDEX ix_jobs_ready ON jobs (id) WHERE status = 'new';
INSERT jobs (payload) VALUES (N'a'), (N'b'), (N'c');
```

## Захват задания

```sql
WITH next_job AS (
    SELECT TOP (1) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE status = 'new' ORDER BY id)
UPDATE next_job
SET status = 'running', attempts += 1, locked_until = DATEADD(minute, 5, SYSUTCDATETIME())
OUTPUT inserted.id, inserted.payload;
```

- `UPDLOCK` резервирует строку при чтении.
- `READPAST` пропускает уже заблокированные, не ожидая.
- `UPDATE ... OUTPUT` захватывает и возвращает одной инструкцией.

Проверено двумя сессиями, державшими транзакции одновременно: первая получила задание `a`, вторая — `b`.

Выполнив работу, отметьте результат: `UPDATE jobs SET status = 'done' WHERE id = @id`.

## Источники

- [Table hints: READPAST](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [PostgreSQL: транзакции](../../../postgresql/modules/06-transactions/overview.ru.md)
