---
title: "12 · Asynchrony and background tasks: advanced"
lang: en
track: django
kind: module
doc: advanced
slug: 12-async-and-tasks
part: 3
tags: [django, asgi, async-await, background-tasks, message-queue]
versions: "Django 6.1, django-tasks-db 0.13; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · Asynchrony and background tasks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## A queue and a worker

Django describes tasks but gives no **worker**. The package `django-tasks-db` keeps the queue in the same database and adds the command `db_worker`. `settings.py`:

```python
SECRET_KEY = "only-for-experiments"
INSTALLED_APPS = ["shop", "django_tasks_db"]
DATABASES = {"default": {"ENGINE": "django.db.backends.sqlite3", "NAME": "shop.sqlite3"}}
TASKS = {"default": {"BACKEND": "django_tasks_db.DatabaseBackend"}}
```

`shop/models.py`:

```python
from django.db import models


class Order(models.Model):
    email = models.EmailField()
    total = models.PositiveIntegerField()
    receipt_sent = models.BooleanField(default=False)
```

`shop/tasks.py`:

```python
from django.tasks import task

from shop.models import Order


@task(takes_context=True)
def send_receipt(context, order_id):
    # only one of the repeated runs gets the right to send
    if not Order.objects.filter(pk=order_id, receipt_sent=False).update(receipt_sent=True):
        return "already sent"
    return f"sent on attempt {context.attempt}"
```

`place.py` places orders:

```python
import django

django.setup()

from django.db import transaction
from django.tasks import default_task_backend

from shop.models import Order
from shop.tasks import send_receipt


def place(total, fail=False):
    with transaction.atomic():
        order = Order.objects.create(email="anna@example.com", total=total)
        transaction.on_commit(lambda: ids.append(send_receipt.enqueue(order.pk).id))
        if fail:
            raise RuntimeError("payment failed")
    return order


ids = []
order = place(900)
ids.append(send_receipt.enqueue(order.pk).id)  # a duplicate, as after a repeated request
try:
    place(100, fail=True)
except RuntimeError as error:
    print(error)

print("queued:", [default_task_backend.get_result(i).status for i in ids])
open("ids.txt", "w").write("\n".join(ids))
```

`results.py` reads the results:

```python
import django

django.setup()

from django.tasks import default_task_backend

for line in open("ids.txt"):
    result = default_task_backend.get_result(line.strip())
    print(result.status, "|", result.return_value)
```

```bash
export DJANGO_SETTINGS_MODULE=settings PYTHONPATH=.
django-admin migrate --run-syncdb --verbosity 0
python place.py
django-admin db_worker --batch --no-startup-delay --verbosity 0  # another process
python results.py
```

```text
payment failed
queued: [TaskResultStatus.READY, TaskResultStatus.READY]
SUCCESSFUL | sent on attempt 1
SUCCESSFUL | already sent
```

Walkthrough:

- After `place.py` both tasks wait with the status `READY`: only another process ran them. `--batch` ends it when the queue is empty; on a server it works permanently.
- There is **no** task for the order with a cancelled payment: `on_commit` would fire only on a commit. Without it a worker could start before the commit and not find the order.
- The repeated task did not send a receipt. The property "a second run does no harm" is called **idempotency**. A conditional `update` gives the right to exactly one.
- The price of this order: if the process dies between the mark and the sending, the receipt is lost. For money a separate status "being sent" is kept and stuck ones are checked.

## Synchronous inside asynchronous

```python
import asyncio

import project  # noqa: F401

from asgiref.sync import sync_to_async

from shop.models import Order


async def main():
    try:
        Order.objects.count()
    except Exception as error:
        print(type(error).__name__ + ":", error)
    print(type(await sync_to_async(Order.objects.count)()).__name__)


asyncio.run(main())
```

The synchronous ORM in an event loop is forbidden: it would stop all requests of the process. `sync_to_async` runs a function in a separate thread. The reverse crossing is `async_to_sync`. `atomic` transactions do not work asynchronously: the whole block is moved into a synchronous function and wrapped.

## A streaming response

```python
import asyncio

import project  # noqa: F401

from django.test import AsyncClient


async def main():
    response = await AsyncClient().get("/progress/")
    async for part in response.streaming_content:
        print(part)


asyncio.run(main())
```

These are **Server-Sent Events**: the server sends parts as they get ready. Such a connection lives long; under WSGI it would occupy a whole thread, so an ASGI server is needed.

## Related materials

- [Middleware, signals, cache](../09-middleware-signals-cache/overview.en.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.en.md)
- [Asynchrony in FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.en.md)
- [RabbitMQ](../../../rabbitmq/overview.en.md)

## Sources

- [Django: tasks reference](https://docs.djangoproject.com/en/6.1/ref/tasks/)
- [django-tasks-db](https://github.com/RealOrangeOne/django-tasks-db)
- [Django: async safety](https://docs.djangoproject.com/en/6.1/topics/async/#async-safety)
