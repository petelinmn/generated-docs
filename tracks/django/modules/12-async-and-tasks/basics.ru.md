---
title: "12 · Асинхронность и фоновые задачи: базовая теория"
lang: ru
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

# 12 · Асинхронность и фоновые задачи: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [представления](../02-views-urls-templates/basics.ru.md), [asyncio](../../../python/modules/14-asyncio/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

При оформлении заказа «Лавка чая» спрашивает цены у трёх служб доставки и отправляет чек. Покупатель ждёт всё это время. К концу модуля читатель умеет:

- опрашивать службы одновременно;
- выносить отправку чека в **фоновую задачу** (background task).

## Модель: официант

Синхронный официант стоит у кухни, пока готовится блюдо. **Асинхронный** оставляет заказ и обслуживает другие столы, пока ждёт. А **фоновая задача** — записка посудомойке: официант приколол её к доске и сразу вернулся к гостю; когда посуду вымоют, гостя уже не касается.

```mermaid
flowchart LR
  B[browser] --> V[view]
  V -->|gather| A1[courier] & A2[post] & A3[pickup]
  V -->|enqueue| Q[(queue)]
  V -->|answer at once| B
  Q --> W[worker process]
  W --> M[letter]
```

## Подготовка

Папка `shop` с пустым `__init__.py`. `shop/models.py`:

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

`project.py` готовит базу для опытов:

```python
import os

import django

os.environ["DJANGO_SETTINGS_MODULE"] = "settings"
django.setup()

from django.core.management import call_command

call_command("migrate", run_syncdb=True, verbosity=0)
```

## Асинхронное представление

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

Разбор:

- Синхронный вариант ждал службы по очереди: 0,9 с. Асинхронный — одновременно: 0,3 с. `asyncio.sleep` стоит на месте сетевого вызова, в проекте там `httpx.AsyncClient`.
- ORM в асинхронном коде вызывают методами с `a` или через `async for`.
- Выигрыш есть, потому что программа **ждёт**. Тяжёлый расчёт асинхронность не ускорит.

## Фоновая задача

С Django 6.0 есть встроенные задачи. `shop/tasks.py`:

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

Разбор:

- `@task` превращает функцию в задачу, `enqueue` ставит её в очередь и возвращает запись о результате.
- Передан **номер** заказа, а не объект: аргументы хранятся в JSON, а к моменту выполнения заказ мог измениться.
- `ImmediateBackend` выполняет задачу сразу, в том же процессе: удобно для разработки. Настоящая очередь — в [продвинутой теории](advanced.ru.md).
- Ошибка задачи не сломала вызвавший код, а попала в результат.

## Когда использовать

| Критерий | Асинхронное представление | Фоновая задача | Расписание |
|---|---|---|---|
| ответ нужен покупателю сейчас | да | нет | нет |
| переживает перезапуск сервера | нет | да, если очередь хранится | да |
| нужен отдельный процесс | нет | да | да |

## Попробуйте сами

<details>
<summary>Замените `asyncio.sleep` на `time.sleep` внутри `ask`. Сколько займёт `/delivery/`?</summary>


0,9 с: `time.sleep` не отдаёт управление, и всё остальное тоже стоит.


</details>

<details>
<summary>Передайте в `enqueue` сам `order`. Что произойдёт?</summary>


Ошибка: объект модели нельзя записать в JSON.


</details>

## Ошибки новичка

- ❌ `requests.get` в `async def` → ✅ `httpx.AsyncClient`.
- ❌ Поток `Thread(target=send).start()` в представлении → ✅ задача: поток погибнет вместе с процессом.
- ❌ `ImmediateBackend` на рабочем сервере → ✅ очередь с обработчиком.

## Итоги

- `async` нужен, когда ждут сразу нескольких.
- Долгое уходит в задачу, ответ приходит сразу.
- В задачу передают номера, а не объекты.

**Дальше:** чем запускать всё это на сервере — [модуль 13](../13-deployment/overview.ru.md).

## Связанные материалы

- [Middleware, сигналы, кэш](../09-middleware-signals-cache/overview.ru.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Асинхронность в FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)

## Источники

- [Django: asynchronous support](https://docs.djangoproject.com/en/6.1/topics/async/)
- [Django: tasks](https://docs.djangoproject.com/en/6.1/topics/tasks/)
