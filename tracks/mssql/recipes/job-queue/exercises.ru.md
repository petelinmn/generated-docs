---
title: "Упражнения: очередь заданий"
lang: ru
track: mssql
kind: recipe
doc: exercises
slug: job-queue
part: 2
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: очередь заданий

🌐 **Русский** · [English](exercises.en.md)

> Таблица `jobs` из [минимального решения](basics.ru.md).

## 1. 🟢 Захватить два задания

<details><summary>Подсказка</summary>

`TOP (2)`.

</details>

<details><summary>Решение</summary>

```sql
WITH batch AS (
    SELECT TOP (2) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK) WHERE status = 'new' ORDER BY id)
UPDATE batch SET status = 'running', attempts += 1
OUTPUT inserted.id;
```

Порядок строк в `OUTPUT` не гарантирован.

</details>

## 2. 🟡 Отложенный повтор

**Задача:** добавьте `run_after` и берите только наступившие задания.

<details><summary>Подсказка</summary>

Добавление столбца — отдельным пакетом.

</details>

<details><summary>Решение</summary>

```sql
ALTER TABLE jobs ADD run_after datetime2 NOT NULL CONSTRAINT df_run_after DEFAULT '19000101';
GO
UPDATE jobs SET run_after = DATEADD(hour, 1, SYSUTCDATETIME()) WHERE id = 1;
WITH next_job AS (
    SELECT TOP (1) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE status = 'new' AND run_after <= SYSUTCDATETIME() ORDER BY id)
UPDATE next_job SET status = 'running' OUTPUT inserted.id;
```

</details>

## 3. 🟡 Возврат просроченных

<details><summary>Подсказка</summary>

Условие по `locked_until`.

</details>

<details><summary>Решение</summary>

```sql
UPDATE jobs SET status = 'running', locked_until = '20000101' WHERE id = 2;
UPDATE jobs SET status = 'new', locked_until = NULL
WHERE status = 'running' AND locked_until < SYSUTCDATETIME();
SELECT id, status FROM jobs ORDER BY id;
```

</details>
