---
title: "12 · Asynchrony and background tasks"
lang: en
track: django
kind: module
doc: overview
slug: 12-async-and-tasks
part: 3
levels: [1, 2, 3, 4]
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Asynchrony and background tasks

🌐 [Русский](overview.ru.md) · **English**

> An asynchronous view waits for several external answers at once. A background task takes long work out of a request: the customer gets the answer right away, and the letter leaves later.

## In short

The module shows `async def` in Django, the asynchronous ORM, the built-in `django.tasks`, a queue in the database with a separate worker, and protection from repetitions.

## Key ideas

- Asynchrony speeds up waiting, not computing.
- The ORM is called with methods with the letter `a`: `aget`, `acount`, `acreate`.
- Django describes tasks, and a separate process runs them.
- A task is enqueued after the transaction is committed.
- A task may run twice: it must withstand that.

## Minimal example

```python
from django.tasks import task

from shop.models import Order


@task
def send_receipt(order_id):
    order = Order.objects.get(pk=order_id)
    return f"receipt for {order.total} sent to {order.email}"
```

## When to use it and when not

| Work | Means |
|---|---|
| several external calls in one response | `async def` and `gather` |
| a letter, a report, processing a picture | a background task |
| long connections, a stream of events | ASGI |
| an ordinary page with a database | a synchronous view |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | asynchronous views and `django.tasks` tasks |
| [2. Advanced](advanced.en.md) | a queue in the database and a worker, retries, `on_commit`, a streaming response |
| [3. Expert](expert.en.md) | crossing between the worlds, choosing a queue, reliability, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn django 12-async-and-tasks level 5` |
| 6. Tests | not created yet — `/learn django 12-async-and-tasks level 6` |

## Related materials

- [Middleware, signals, cache](../09-middleware-signals-cache/overview.en.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Asynchrony in FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)
- [12 · ASGI and FastAPI internals (FastAPI)](../../../fastapi/modules/12-asgi-internals/overview.en.md)
