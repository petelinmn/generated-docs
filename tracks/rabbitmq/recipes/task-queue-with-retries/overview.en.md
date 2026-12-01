---
title: "A task queue with retries"
lang: en
track: rabbitmq
kind: recipe
doc: overview
slug: task-queue-with-retries
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# A task queue with retries

🌐 [Русский](overview.ru.md) · **English**

> A failed task is retried after a delay a limited number of times and then set aside for investigation.

## Key ideas

- A queue without consumers, with a TTL and dead-lettering, returns a message later.
- The attempt number travels in a header.
- Publish the copy with a confirm first, acknowledge the original second.
- Exhausted tasks go to a "parking" queue.
- Since 4.3 quorum queues have built-in delayed retry.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | the minimal solution |
| [2. Advanced theory](advanced.en.md) | reliability and built-in retry |
| [3. Expert theory](expert.en.md) | alternatives, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq task-queue-with-retries level 5` |
| 6. Tests | not created yet — `/learn rabbitmq task-queue-with-retries level 6` |

## Related materials

- [06 · Dead-lettering and retries](../../modules/06-dead-lettering-and-retries/overview.en.md), [05 · Reliability](../../modules/05-reliability/overview.en.md)
- [A job queue in SQL Server](../../../mssql/recipes/job-queue/overview.en.md)
- [Background jobs in C#](../../../csharp/recipes/background-jobs/overview.en.md)
