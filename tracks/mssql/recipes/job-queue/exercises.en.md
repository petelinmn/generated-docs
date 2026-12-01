---
title: "Exercises: job queue"
lang: en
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

# Exercises: job queue

🌐 [Русский](exercises.ru.md) · **English**

> The `jobs` table from the [minimal solution](basics.en.md).

## 1. 🟢 Claim two jobs

<details><summary>Hint</summary>

`TOP (2)`.

</details>

<details><summary>Solution</summary>

```sql
WITH batch AS (
    SELECT TOP (2) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK) WHERE status = 'new' ORDER BY id)
UPDATE batch SET status = 'running', attempts += 1
OUTPUT inserted.id;
```

The order of rows in `OUTPUT` is not guaranteed.

</details>

## 2. 🟡 Delayed retry

**Task:** add `run_after` and take only due jobs.

<details><summary>Hint</summary>

Add the column in its own batch.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Return expired jobs

<details><summary>Hint</summary>

A condition on `locked_until`.

</details>

<details><summary>Solution</summary>

```sql
UPDATE jobs SET status = 'running', locked_until = '20000101' WHERE id = 2;
UPDATE jobs SET status = 'new', locked_until = NULL
WHERE status = 'running' AND locked_until < SYSUTCDATETIME();
SELECT id, status FROM jobs ORDER BY id;
```

</details>
