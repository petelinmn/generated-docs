---
title: "A job queue: production-ready"
lang: en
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

# A job queue: production-ready

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Do not hold a transaction while working

The claim is committed at once and ownership is expressed as a **lease** (`locked_until`). A long transaction would hold locks and hinder log truncation.

## Returning stuck jobs

A worker may have died. Periodically return expired jobs:

```sql
UPDATE jobs
SET status = CASE WHEN attempts >= 5 THEN 'failed' ELSE 'new' END, locked_until = NULL
WHERE status = 'running' AND locked_until < SYSUTCDATETIME();
```

## Idempotency

A lease may expire for a live but slow worker, and the job runs twice. The guarantee is "at least once": the handler must tolerate repeats (a unique operation key, a state check).

Complete a job while checking ownership, for instance by attempt number:

```sql
UPDATE jobs SET status = 'done', locked_until = NULL
WHERE id = 1 AND status = 'running' AND attempts = 1;
SELECT @@ROWCOUNT;   -- 0 means the job is no longer ours
```

## What else is needed

- Delayed retry: a `run_after` column and a condition on it.
- A polling pause when the queue is empty.
- Metrics: age of the oldest job, number of `failed`.
- Deleting or archiving finished ones.

## Sources

- [UPDATE](https://learn.microsoft.com/sql/t-sql/queries/update-transact-sql?view=sql-server-ver16)

## Related materials

- [Background jobs in .NET](../../../csharp/recipes/background-jobs/overview.en.md)
