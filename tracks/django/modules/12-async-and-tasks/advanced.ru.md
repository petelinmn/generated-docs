---
title: "12 · Асинхронность и фоновые задачи: продвинутая теория"
lang: ru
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

# 12 · Асинхронность и фоновые задачи: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Очередь и обработчик

Django описывает задачи, но **обработчика** (worker) не даёт. Пакет `django-tasks-db` хранит очередь в той же базе и добавляет команду `db_worker`. `settings.py`:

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

`place.py` оформляет заказы:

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

`results.py` читает результаты:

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

Разбор:

- После `place.py` обе задачи ждут со статусом `READY`: их выполнил только другой процесс. `--batch` завершает его, когда очередь пуста; на сервере он работает постоянно.
- Для заказа с отменённой оплатой задачи **нет**: `on_commit` сработал бы только при фиксации. Без него обработчик мог бы начать раньше фиксации и не найти заказ.
- Повторная задача чек не отправила. Свойство «второй запуск не вредит» называется **идемпотентностью** (idempotency). Условный `update` даёт право ровно одному.
- Плата такого порядка: если процесс упадёт между отметкой и отправкой, чек пропадёт. Для денег хранят отдельный статус «отправляется» и проверяют зависшие.

## Синхронное внутри асинхронного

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

Синхронный ORM в цикле событий запрещён: он остановил бы все запросы процесса. `sync_to_async` выполняет функцию в отдельном потоке. Обратный переход — `async_to_sync`. Транзакции `atomic` асинхронно не работают: блок целиком выносят в синхронную функцию и оборачивают.

## Потоковый ответ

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

Это **Server-Sent Events**: сервер присылает части по мере готовности. Такое соединение живёт долго; под WSGI оно заняло бы поток целиком, поэтому нужен ASGI-сервер.

## Связанные материалы

- [Middleware, сигналы, кэш](../09-middleware-signals-cache/overview.ru.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Асинхронность в FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)

## Источники

- [Django: tasks reference](https://docs.djangoproject.com/en/6.1/ref/tasks/)
- [django-tasks-db](https://github.com/RealOrangeOne/django-tasks-db)
- [Django: async safety](https://docs.djangoproject.com/en/6.1/topics/async/#async-safety)
