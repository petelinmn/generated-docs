---
title: "12 · Асинхронность и фоновые задачи"
lang: ru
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

# 12 · Асинхронность и фоновые задачи

🌐 **Русский** · [English](overview.en.md)

> Асинхронное представление ждёт несколько внешних ответов одновременно. Фоновая задача уносит долгую работу из запроса: покупатель получает ответ сразу, а письмо уходит потом.

## Коротко

Модуль показывает `async def` в Django, асинхронный ORM, встроенные задачи `django.tasks`, очередь в базе с отдельным обработчиком и защиту от повторов.

## Ключевые идеи

- Асинхронность ускоряет ожидание, а не вычисления.
- ORM вызывают методами с буквой `a`: `aget`, `acount`, `acreate`.
- Django описывает задачи, а выполняет их отдельный процесс.
- Задачу ставят после фиксации транзакции.
- Задача может выполниться дважды: она должна это выдержать.

## Минимальный пример

```python
from django.tasks import task

from shop.models import Order


@task
def send_receipt(order_id):
    order = Order.objects.get(pk=order_id)
    return f"receipt for {order.total} sent to {order.email}"
```

## Когда использовать и когда нет

| Работа | Средство |
|---|---|
| несколько внешних вызовов в одном ответе | `async def` и `gather` |
| письмо, отчёт, обработка картинки | фоновая задача |
| долгие соединения, поток событий | ASGI |
| обычная страница с базой | синхронное представление |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | асинхронные представления и задачи `django.tasks` |
| [2. Продвинутая теория](advanced.ru.md) | очередь в базе и обработчик, повторы, `on_commit`, потоковый ответ |
| [3. Экспертная теория](expert.ru.md) | переходы между мирами, выбор очереди, надёжность, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 12-async-and-tasks level 5` |
| 6. Тесты | пока не создан — `/learn django 12-async-and-tasks level 6` |

## Связанные материалы

- [Middleware, сигналы, кэш](../09-middleware-signals-cache/overview.ru.md)
- [Asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- [Асинхронность в FastAPI](../../../fastapi/modules/06-async-and-concurrency/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [12 · ASGI и устройство FastAPI (FastAPI)](../../../fastapi/modules/12-asgi-internals/overview.ru.md)
