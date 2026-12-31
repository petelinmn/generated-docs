---
title: "Упражнения: 06 · Асинхронность"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 06 · Асинхронность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ограничить одновременность

**Задача:** выполните 10 вызовов так, чтобы одновременно шли не больше трёх.

<details>
<summary>Подсказка</summary>


`asyncio.Semaphore`.


</details>

<details>
<summary>Решение</summary>


```python
import asyncio


async def fetch(n: int, limit: asyncio.Semaphore, active: list[int]) -> int:
    async with limit:
        active[0] += 1
        active[1] = max(active[1], active[0])
        await asyncio.sleep(0.05)
        active[0] -= 1
        return n * n


async def main():
    limit, active = asyncio.Semaphore(3), [0, 0]
    result = await asyncio.gather(*(fetch(n, limit, active) for n in range(10)))
    print(result)
    print("max in flight:", active[1])


asyncio.run(main())
```

```text
[0, 1, 4, 9, 16, 25, 36, 49, 64, 81]
max in flight: 3
```


</details>

## 2. Гонка в одном потоке

**Задача:** покажите, что счётчик теряет изменения между `await`, и исправьте.

<details>
<summary>Подсказка</summary>


`asyncio.Lock`.


</details>

<details>
<summary>Решение</summary>


```python
import asyncio

counter = 0


async def unsafe():
    global counter
    value = counter
    await asyncio.sleep(0)
    counter = value + 1


async def safe(lock: asyncio.Lock):
    async with lock:
        await unsafe()


async def main():
    global counter
    await asyncio.gather(*(unsafe() for _ in range(100)))
    print("without lock:", counter)
    counter, lock = 0, asyncio.Lock()
    await asyncio.gather(*(safe(lock) for _ in range(100)))
    print("with lock:", counter)


asyncio.run(main())
```

```text
without lock: 1
with lock: 100
```

Все задачи прочитали 0 до первой записи: потоки для гонки не нужны.


</details>

## 3. Блокирующая библиотека

**Задача:** асинхронный обработчик вызывает блокирующую `render_pdf(order)`. Исправьте.

<details>
<summary>Подсказка</summary>


Вынесите вызов в поток.


</details>

<details>
<summary>Решение</summary>


```python
pdf = await run_in_threadpool(render_pdf, order)
```

Если построение нагружает процессор надолго, потоки не помогут: задачу отдают отдельному процессу.


</details>
