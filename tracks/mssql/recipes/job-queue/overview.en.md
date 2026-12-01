---
title: "A job queue in a table"
lang: en
track: mssql
kind: recipe
doc: overview
slug: job-queue
part: 2
levels: [1, 2, 3, 4]
tags: [mssql,job-queue,readpast,skip-locked,idempotency]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# A job queue in a table

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A table as a queue: workers claim rows without waiting on each other.

## Key ideas

- `UPDLOCK` + `READPAST`.
- A lease instead of a long transaction.
- At least once, so the handler is idempotent.

## Minimal example

```sql
SELECT TOP (1) * FROM jobs WITH (UPDLOCK, READPAST, ROWLOCK) WHERE status = 'new' ORDER BY id;
```

## When to use and when not

- ✅ Moderate flow and atomicity with data.
- ❌ Heavy flow and many subscribers.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Minimal solution](basics.en.md) | claiming a job |
| [2. Production](advanced.en.md) | lease, retries, idempotency |
| [3. Scale](expert.en.md) | gotchas and alternatives |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5–6. Code and tests | `/learn mssql job-queue level 6` |

## Related materials

- Prerequisites: [transactions](../../modules/06-transactions/overview.en.md)
- Alongside: [upsert](../upsert/overview.en.md)
- Counterpart: [RabbitMQ queues](../../../rabbitmq/overview.en.md)
- [Recipe: task queue with retries](../../../rabbitmq/recipes/task-queue-with-retries/overview.en.md)
