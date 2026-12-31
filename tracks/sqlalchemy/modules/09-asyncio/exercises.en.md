---
title: "Exercises: 09 · Asynchronous access"
lang: en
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

# Exercises: 09 · Asynchronous access

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A list without N+1

**Task:** return dictionaries `{"customer": …, "teas": […]}` for all orders with two queries.

<details>
<summary>Solution</summary>


```python
async def report(session):
    statement = select(Order).options(selectinload(Order.lines)).order_by(Order.id)
    return [{"customer": o.customer, "teas": [l.tea for l in o.lines]} for o in await session.scalars(statement)]
```

The first query reads orders, the second the lines of all orders at once.


</details>

## 2. A limit on parallelism

**Task:** process a thousand numbers but keep no more than five sessions.

<details>
<summary>Hint</summary>


`asyncio.Semaphore` around creating a session.


</details>

<details>
<summary>Solution</summary>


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

Without a limit the extra tasks would wait for a connection and fail after `pool_timeout`.


</details>

## 3. Finding forgotten loading

**Task:** make lazy loading be found in tests with a clear message.

<details>
<summary>Solution</summary>


```python
lines: Mapped[list["Line"]] = relationship(lazy="raise", cascade="all, delete-orphan")
```

An access without explicit loading gives `'Order.lines' is not available due to lazy='raise'` in both synchronous and asynchronous code.


</details>
