---
title: "12 · Asynchrony and background tasks: basics"
lang: en
track: django
kind: module
doc: basics
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Asynchrony and background tasks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [views](../02-views-urls-templates/basics.en.md), [asyncio](../../../python/modules/14-asyncio/basics.en.md) · **Time:** ~1 h

## What this module is about

When an order is placed, the "Tea Stall" asks three delivery services for prices and sends a receipt. The customer waits all this time. By the end of the module the reader can:

- ask the services at the same time;
- move sending the receipt into a **background task**.

## Model: a waiter

A synchronous waiter stands at the kitchen while a dish is cooked. An **asynchronous** one leaves the order and serves other tables while waiting. And a **background task** is a note to the dishwasher: the waiter pinned it to the board and returned to the guest at once; when the dishes are washed is not the guest's concern.

```mermaid
flowchart LR
  B[browser] --> V[view]
  V -->|gather| A1[courier] & A2[post] & A3[pickup]
  V -->|enqueue| Q[(queue)]
  V -->|answer at once| B
  Q --> W[worker process]
  W --> M[letter]
```

## Setup

The folder `shop` with an empty `__init__.py`. `shop/models.py`:

```python
from django.db import models


class Order(models.Model):
    email = models.EmailField()
    total = models.PositiveIntegerField()
```

`settings.py`:

```python
SECRET_KEY = "only-for-experiments"
ROOT_URLCONF = "web"
ALLOWED_HOSTS = ["testserver"]
INSTALLED_APPS = ["shop"]
DATABASES = {"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}}
TASKS = {"default": {"BACKEND": "django.tasks.backends.immediate.ImmediateBackend"}}
```

`project.py` prepares the database for the experiments:

```python
import os

import django

os.environ["DJANGO_SETTINGS_MODULE"] = "settings"
django.setup()

from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
```

## An asynchronous view

`web.py`:

```python
import asyncio
import time

from django.http import JsonResponse, StreamingHttpResponse
from django.urls import path

from shop.models import Order


async def ask(service, seconds):
    await asyncio.sleep(seconds)  # stands for a call over the network
    return service


async def delivery(request):
    offers = await asyncio.gather(ask("courier", 0.3), ask("post", 0.3), ask("pickup", 0.3))
    orders = await Order.objects.acount()
    return JsonResponse({"offers": offers, "orders": orders})


def delivery_sync(request):
    offers = []
    for service in ("courier", "post", "pickup"):
        time.sleep(0.3)
        offers.append(service)
    return JsonResponse({"offers": offers, "orders": Order.objects.count()})


async def progress(request):
    async def steps():
        for step in ("accepted", "packed", "sent"):
            yield f"data: {step}\n\n"
            await asyncio.sleep(0.1)

    return StreamingHttpResponse(steps(), content_type="text/event-stream")


urlpatterns = [
    path("delivery/", delivery),
    path("delivery-sync/", delivery_sync),
    path("progress/", progress),
]
```

`first.py`:

```python
import asyncio
import time

import project  # noqa: F401

from django.test import AsyncClient

from shop.models import Order

Order.objects.all().delete()


async def main():
    order = await Order.objects.acreate(email="anna@example.com", total=900)
    print([o.email async for o in Order.objects.filter(pk=order.pk)])

    client = AsyncClient()
    for address in ("/delivery-sync/", "/delivery/"):
        started = time.perf_counter()
        response = await client.get(address)
        print(address, response.json(), f"{time.perf_counter() - started:.1f} s")


asyncio.run(main())
```

Walkthrough:

- The synchronous variant waited for the services in turn: 0.9 s. The asynchronous one at the same time: 0.3 s. `asyncio.sleep` stands in place of a network call, in a project it is `httpx.AsyncClient`.
- In asynchronous code the ORM is called with the `a` methods or through `async for`.
- There is a gain because the program **waits**. Asynchrony does not speed a heavy computation up.

## A background task

Since Django 6.0 there are built-in tasks. `shop/tasks.py`:

```python
from django.tasks import task

from shop.models import Order


@task
def send_receipt(order_id):
    order = Order.objects.get(pk=order_id)
    return f"receipt for {order.total} sent to {order.email}"
```

`task_demo.py`:

```python
import project  # noqa: F401

from shop.models import Order
from shop.tasks import send_receipt

order = Order.objects.create(email="anna@example.com", total=900)
result = send_receipt.enqueue(order.pk)
print(result.status, "|", result.return_value)

failed = send_receipt.enqueue(0)
print(failed.status, "|", failed.errors[0].exception_class_path)
```

```bash
python task_demo.py
```

```text
SUCCESSFUL | receipt for 900 sent to anna@example.com
FAILED | shop.models.Order.DoesNotExist
```

Walkthrough:

- `@task` turns a function into a task, `enqueue` puts it into the queue and returns a record of the result.
- The **number** of the order is passed and not the object: arguments are stored in JSON, and by the time of running the order may have changed.
- `ImmediateBackend` runs a task at once in the same process: handy for development. A real queue is in the [advanced theory](advanced.en.md).
- The error of the task did not break the calling code but got into the result.

## When to use

| Criterion | An asynchronous view | A background task | A schedule |
|---|---|---|---|
| the customer needs the answer now | yes | no | no |
| survives a server restart | no | yes, if the queue is stored | yes |
| needs a separate process | no | yes | yes |

## Try it yourself

<details>
<summary>Replace `asyncio.sleep` with `time.sleep` inside `ask`. How long does `/delivery/` take?</summary>


0.9 s: `time.sleep` does not give control back, and everything else stands too.


</details>

<details>
<summary>Pass the `order` itself to `enqueue`. What happens?</summary>


An error: a model object cannot be written to JSON.


</details>

## Beginner mistakes

- ❌ `requests.get` in an `async def` → ✅ `httpx.AsyncClient`.
- ❌ A `Thread(target=send).start()` in a view → ✅ a task: the thread dies together with the process.
- ❌ `ImmediateBackend` on a production server → ✅ a queue with a worker.

## Summary

- `async` is needed when several things are waited for at once.
- Long work goes into a task, the answer comes right away.
- Numbers are passed to a task and not objects.

**Next:** what to run all this with on a server: [module 13](../13-deployment/overview.en.md).

## Related materials

- [Middleware, signals, cache](../09-middleware-signals-cache/overview.en.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Asynchrony in FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Django: asynchronous support](https://docs.djangoproject.com/en/6.1/topics/async/)
- [Django: tasks](https://docs.djangoproject.com/en/6.1/topics/tasks/)
