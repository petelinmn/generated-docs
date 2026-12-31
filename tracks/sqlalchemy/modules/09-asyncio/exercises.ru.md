---
title: "Упражнения: 09 · Асинхронный доступ"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 09-asyncio
part: 2
tags: [sqlalchemy, asyncio, async-await, asyncpg, streaming]
versions: "SQLAlchemy 2.1, asyncpg 0.31, aiosqlite; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 09 · Асинхронный доступ

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Список без N+1

**Задача:** верните словари `{"customer": …, "teas": […]}` для всех заказов двумя запросами.

<details>
<summary>Решение</summary>


```python
async def report(session):
    statement = select(Order).options(selectinload(Order.lines)).order_by(Order.id)
    return [{"customer": o.customer, "teas": [l.tea for l in o.lines]} for o in await session.scalars(statement)]
```

Первый запрос читает заказы, второй — позиции всех заказов сразу.


</details>

## 2. Предел параллельности

**Задача:** обработайте тысячу номеров, но держите не больше пяти сессий.

<details>
<summary>Подсказка</summary>


`asyncio.Semaphore` вокруг создания сессии.


</details>

<details>
<summary>Решение</summary>


```python
limit = asyncio.Semaphore(5)


async def handle(number):
    async with limit, new_session.begin() as session:
        order = await session.get(Order, number)
        order.customer = order.customer.strip()


async with asyncio.TaskGroup() as group:
    for number in numbers:
        group.create_task(handle(number))
```

Без предела лишние задачи ждали бы соединения и упали бы через `pool_timeout`.


</details>

## 3. Найти забытую загрузку

**Задача:** сделайте так, чтобы ленивая загрузка обнаруживалась в тестах с понятным сообщением.

<details>
<summary>Решение</summary>


```python
lines: Mapped[list["Line"]] = relationship(lazy="raise", cascade="all, delete-orphan")
```

Обращение без явной загрузки даст `'Order.lines' is not available due to lazy='raise'` и в синхронном, и в асинхронном коде.


</details>
