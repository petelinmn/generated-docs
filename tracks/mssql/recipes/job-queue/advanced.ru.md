---
title: "Очередь заданий: для production"
lang: ru
track: mssql
kind: recipe
doc: advanced
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Очередь заданий: для production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Не держать транзакцию во время работы

Захват фиксируется сразу, а владение выражается **арендой** (`locked_until`). Долгая транзакция держала бы блокировки и мешала усечению журнала.

## Возврат зависших

Воркер мог умереть. Периодически возвращайте просроченные задания:

```sql
UPDATE jobs
SET status = CASE WHEN attempts >= 5 THEN 'failed' ELSE 'new' END, locked_until = NULL
WHERE status = 'running' AND locked_until < SYSUTCDATETIME();
```

## Идемпотентность

Аренда может истечь у живого, но медленного воркера, и задание выполнят дважды. Гарантия — «не менее одного раза»: обработчик должен переносить повтор (уникальный ключ операции, проверка состояния).

Завершайте задание с проверкой владения, например по номеру попытки:

```sql
UPDATE jobs SET status = 'done', locked_until = NULL
WHERE id = 1 AND status = 'running' AND attempts = 1;
SELECT @@ROWCOUNT;   -- 0 means the job is no longer ours
```

## Что ещё нужно

- Отложенный повтор: столбец `run_after` и условие по нему.
- Пауза опроса при пустой очереди.
- Метрики: возраст самого старого задания, число `failed`.
- Удаление или архивация выполненных.

## Источники

- [UPDATE](https://learn.microsoft.com/sql/t-sql/queries/update-transact-sql?view=sql-server-ver16)

## Связанные материалы

- [Фоновые задачи в .NET](../../../csharp/recipes/background-jobs/overview.ru.md)
