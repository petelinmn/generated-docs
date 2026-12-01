---
title: "A job queue: minimal solution"
lang: en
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

# A job queue: minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions and locking](../../modules/06-transactions/basics.en.md)

## The task

Several workers take jobs from a table so that no job goes to two of them and nobody waits on another's lock.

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

## Claiming a job

```sql
WITH next_job AS (
    SELECT TOP (1) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK)
    WHERE status = 'new' ORDER BY id)
UPDATE next_job
SET status = 'running', attempts += 1, locked_until = DATEADD(minute, 5, SYSUTCDATETIME())
OUTPUT inserted.id, inserted.payload;
```

- `UPDLOCK` reserves the row while reading.
- `READPAST` skips already locked rows without waiting.
- `UPDATE ... OUTPUT` claims and returns in one statement.

Checked with two sessions holding transactions at the same time: the first got job `a`, the second `b`.

After doing the work record the result: `UPDATE jobs SET status = 'done' WHERE id = @id`.

## Sources

- [Table hints: READPAST](https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table?view=sql-server-ver16)
- [OUTPUT clause](https://learn.microsoft.com/sql/t-sql/queries/output-clause-transact-sql?view=sql-server-ver16)

## Related materials

- [PostgreSQL: transactions](../../../postgresql/modules/06-transactions/overview.en.md)
