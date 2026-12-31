---
title: "12 · Asynchrony and background tasks: expert"
lang: en
track: django
kind: module
doc: expert
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Asynchrony and background tasks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~40 min

## What runs where

| Server | View | How |
|---|---|---|
| WSGI | `def` | a server thread |
| WSGI | `async def` | its own event loop per request: `gather` works inside the request, but the thread is busy |
| ASGI | `async def` | the shared event loop |
| ASGI | `def` | through `sync_to_async`, in a thread |

Synchronous middleware between an ASGI server and an asynchronous view adds switches and takes the gain away. Your own is made two-coloured: `sync_and_async_middleware`.

## Choosing a queue

| Means | Pluses | Minuses |
|---|---|---|
| `django.tasks` + a database | no new infrastructure, enqueued in one transaction with the data | a load on the database |
| Celery (Redis, RabbitMQ) | retries, a schedule, chains, maturity | setup and maintenance |
| cron and a management command | simple | only by time |

`django.tasks` has no automatic retries and no schedule: this is up to the backend. The abilities are checked with the attributes `supports_defer`, `supports_priority`, `supports_get_result`.

> ⚠️ Verify: Celery and work under a real ASGI server with thousands of connections were not run in the module.

## Task settings

`@task(priority=10, queue_name="mail")` gives the defaults, `send_receipt.using(run_after=timezone.now() + timedelta(hours=1)).enqueue(…)` the values for one call. The priority is from −100 to 100.

## Gotchas

- Arguments and the result go through JSON: a tuple returns as a list, dates are passed as a string.
- A task with a changed signature fails on old records of the queue: a new parameter gets a default value.
- A worker keeps old code: at a release it is restarted together with the site.
- Records of finished tasks pile up: `prune_db_task_results`.
- `sync_to_async` by default uses one shared thread per request: slow calls inside it line up in a queue.
- A customer who disconnected cancels an asynchronous view: `CancelledError` comes, it must not be swallowed.
- `CONN_MAX_AGE` is switched off under ASGI: connections stick to threads.

## Interview questions

<details>
<summary>How does ASGI differ from WSGI?</summary>


ASGI is an asynchronous protocol with long connections, WSGI is one call for one response.


</details>

<details>
<summary>When does an asynchronous view not help?</summary>


With computations and with a single database query.


</details>

<details>
<summary>What is `SynchronousOnlyOperation`?</summary>


A protection: the synchronous ORM was called in an event loop.


</details>

<details>
<summary>Why background tasks?</summary>


To answer at once, repeat after a failure, limit the load.


</details>

<details>
<summary>Why is a task enqueued in `on_commit`?</summary>


Otherwise a worker may not see the data or may process cancelled ones.


</details>

<details>
<summary>What is an idempotent task?</summary>


A repeated run does not change the outcome.


</details>

<details>
<summary>Is "exactly once" possible?</summary>


In delivery no; "at least once" and idempotency are taken.


</details>

<details>
<summary>Why is a number passed to a task?</summary>


An object becomes stale and is not serialized; a number always gives fresh data.


</details>

<details>
<summary>How to retry when an external service fails?</summary>


With a growing pause, a random addition and a limit of attempts.


</details>

<details>
<summary>Is `atomic` possible in `async def`?</summary>


No; the transaction is moved into a function under `sync_to_async`.


</details>

## Code review checklist

- No blocking calls in `async def`.
- Tasks are enqueued after a commit.
- A repeated run is safe.
- External calls have a time limit.
- Failed tasks are visible in monitoring.

## Related materials

- [Middleware, signals, cache](../09-middleware-signals-cache/overview.en.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Asynchrony in FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Django: ASGI deployment](https://docs.djangoproject.com/en/6.1/howto/deployment/asgi/)
- [Django: tasks reference](https://docs.djangoproject.com/en/6.1/ref/tasks/)
