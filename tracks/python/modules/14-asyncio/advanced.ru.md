---
title: "Asyncio: продвинутая теория"
lang: ru
track: python
kind: module
doc: advanced
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Asyncio: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры запускались на Python 3.15.2.

## TaskGroup

```python
import asyncio


async def fetch(n: int) -> int:
    await asyncio.sleep(0.1 * n)
    if n == 2:
        raise ConnectionError(f"task {n} failed")
    return n


async def main() -> None:
    async with asyncio.TaskGroup() as tg:          # 3.11+: structured concurrency
        t1 = tg.create_task(fetch(1))
        t3 = tg.create_task(fetch(3))
    print("all done:", t1.result(), t3.result())

    try:
        async with asyncio.TaskGroup() as tg:
            tasks = [tg.create_task(fetch(n)) for n in (1, 2, 3)]
    except* ConnectionError as eg:
        print("errors:", [str(e) for e in eg.exceptions])
        print("task 3 cancelled:", tasks[2].cancelled())


asyncio.run(main())
```

```text
all done: 1 3
errors: ['task 2 failed']
task 3 cancelled: True
```

`asyncio.TaskGroup` (3.11+) — **структурная конкурентность**: блок `async with` не завершится, пока не завершатся все задачи. Если одна задача падает, остальные отменяются, а ошибки собираются в `ExceptionGroup` и обрабатываются через `except*` ([06 · Исключения](../06-exceptions-and-context-managers/advanced.ru.md#exceptiongroup-и-except)).

## Тайм-ауты

```python
import asyncio


async def slow() -> str:
    await asyncio.sleep(10)
    return "never"


async def main() -> None:
    try:
        async with asyncio.timeout(0.2):            # 3.11+
            await slow()
    except TimeoutError:
        print("timed out")

    try:
        await asyncio.wait_for(slow(), timeout=0.2)
    except TimeoutError:
        print("wait_for timed out too")


asyncio.run(main())
```

```text
timed out
wait_for timed out too
```

`asyncio.timeout(сек)` (3.11+) отменяет всё, что выполняется в блоке, и превращает отмену в `TimeoutError`. `wait_for` — старый вариант для одной корутины. Тайм-аут нужен у каждого сетевого вызова.

## Отмена

```python
import asyncio


async def worker() -> None:
    try:
        while True:
            await asyncio.sleep(0.05)
    except asyncio.CancelledError:
        print("  worker: cleaning up")
        raise                                      # always re-raise
    finally:
        print("  worker: finally")


async def main() -> None:
    task = asyncio.create_task(worker())
    await asyncio.sleep(0.1)
    task.cancel()
    try:
        await task
    except asyncio.CancelledError:
        print("main: task cancelled =", task.cancelled())


asyncio.run(main())
```

```text
  worker: cleaning up
  worker: finally
main: task cancelled = True
```

`task.cancel()` поднимает `CancelledError` в точке, где задача ждёт. Задача может освободить ресурсы в `except`/`finally`, но исключение нужно пробросить — иначе отмена потеряется ([экспертная теория](expert.ru.md#проглоченная-отмена)).

## Semaphore

```python
import asyncio

active = 0
peak = 0


async def download(n: int, limit: asyncio.Semaphore) -> int:
    global active, peak
    async with limit:                              # at most 3 at a time
        active += 1
        peak = max(peak, active)
        await asyncio.sleep(0.05)
        active -= 1
        return n


async def main() -> None:
    limit = asyncio.Semaphore(3)
    results = await asyncio.gather(*(download(n, limit) for n in range(10)))
    print(len(results), "downloads, peak concurrency:", peak)


asyncio.run(main())
```

```text
10 downloads, peak concurrency: 3
```

`Semaphore(n)` пропускает в блок не больше `n` задач одновременно — так ограничивают нагрузку на сервер или число открытых соединений. Примитивы синхронизации asyncio: `Lock`, `Semaphore`, `Event`, `Condition`, `Barrier`.

## Queue

```python
import asyncio


async def producer(q: asyncio.Queue) -> None:
    for n in range(6):
        await q.put(n)                             # waits if the queue is full
    print("producer: all queued")


async def consumer(name: str, q: asyncio.Queue, out: list) -> None:
    while True:
        n = await q.get()
        await asyncio.sleep(0.01)
        out.append((name, n * n))
        q.task_done()


async def main() -> None:
    q: asyncio.Queue[int] = asyncio.Queue(maxsize=2)
    out: list = []
    workers = [asyncio.create_task(consumer(f"w{i}", q, out)) for i in range(2)]
    await producer(q)
    await q.join()                                 # wait until every item is processed
    for w in workers:
        w.cancel()
    print(sorted(v for _, v in out))


asyncio.run(main())
```

```text
producer: all queued
[0, 1, 4, 9, 16, 25]
```

`asyncio.Queue` связывает производителей и потребителей. `maxsize` даёт обратное давление: производитель ждёт, если очередь полна. `task_done` + `join` — ждать обработки всех элементов. С Python 3.13 есть `Queue.shutdown()`.

## to_thread

```python
import asyncio
import hashlib
import time


def blocking_hash(data: bytes) -> str:             # a blocking / CPU call
    time.sleep(0.2)
    return hashlib.sha256(data).hexdigest()[:8]


async def main() -> None:
    start = time.perf_counter()
    results = await asyncio.gather(*(asyncio.to_thread(blocking_hash, bytes([i])) for i in range(3)))
    print(results, f"{time.perf_counter() - start:.1f}s")


asyncio.run(main())
```

```text
['6e340b9c', '4bf5122f', 'dbc1b4c9'] 0.2s
```

`asyncio.to_thread(func, *args)` выполняет блокирующую функцию в пуле потоков, не останавливая цикл событий. Для CPU-тяжёлого кода — `loop.run_in_executor(ProcessPoolExecutor(), ...)` ([15 · Потоки и процессы](../15-concurrency/overview.ru.md)).

## Асинхронные итераторы и контекстные менеджеры

```python
import asyncio
from contextlib import asynccontextmanager


async def ticker(n: int):                          # an async generator
    for i in range(n):
        await asyncio.sleep(0.01)
        yield i


@asynccontextmanager
async def connection(name: str):
    print(f"  open {name}")
    try:
        yield name
    finally:
        print(f"  close {name}")


async def main() -> None:
    async with connection("db") as conn:
        values = [i async for i in ticker(3)]      # async comprehension
        print(conn, values)


asyncio.run(main())
```

```text
  open db
db [0, 1, 2]
  close db
```

| Синтаксис | Протокол |
|---|---|
| `async for x in it` | `__aiter__`, `__anext__` |
| `async with cm` | `__aenter__`, `__aexit__` |
| `async def` + `yield` | асинхронный генератор |
| `[x async for x in it]` | асинхронное включение |
| `@asynccontextmanager` | менеджер из асинхронного генератора |

## as_completed

```python
import asyncio


async def job(name: str, delay: float) -> str:
    await asyncio.sleep(delay)
    return name


async def main() -> None:
    jobs = [job("slow", 0.3), job("fast", 0.1), job("medium", 0.2)]
    for next_done in asyncio.as_completed(jobs):   # in completion order
        print(await next_done)


asyncio.run(main())
```

```text
fast
medium
slow
```

`as_completed` выдаёт результаты в порядке готовности — удобно показывать прогресс или обрабатывать первые ответы сразу.

## Реальный HTTP

Сетевые запросы делают асинхронным клиентом — например, httpx:

```python
import asyncio

import httpx


async def fetch_status(client: httpx.AsyncClient, url: str) -> tuple[str, int]:
    response = await client.get(url, timeout=10)
    return url, response.status_code


async def main(urls: list[str]) -> None:
    limits = httpx.Limits(max_connections=10)
    async with httpx.AsyncClient(limits=limits) as client:   # one client, a connection pool
        async with asyncio.TaskGroup() as tg:
            tasks = [tg.create_task(fetch_status(client, u)) for u in urls]
    for t in tasks:
        print(*t.result())
```

Один клиент на всё приложение переиспользует соединения; `TaskGroup` и лимиты пула контролируют конкурентность.

## Best practices

- Одна точка входа `asyncio.run(main())`.
- `TaskGroup` вместо голых `create_task` и `gather`.
- Тайм-аут на каждую внешнюю операцию.
- Ограничение конкурентности `Semaphore` или лимитами клиента.
- Никаких блокирующих вызовов: асинхронные библиотеки или `to_thread`.
- `CancelledError` всегда пробрасывать.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- Рецепт: асинхронный скрапер
- [19 · Веб на FastAPI](../19-web-fastapi/overview.ru.md)

## Источники

- [asyncio: Task Groups](https://docs.python.org/3/library/asyncio-task.html#task-groups)
- [asyncio: Timeouts](https://docs.python.org/3/library/asyncio-task.html#timeouts)
- [asyncio: Synchronization Primitives](https://docs.python.org/3/library/asyncio-sync.html)
- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [asyncio.to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
- [PEP 525: Asynchronous Generators](https://peps.python.org/pep-0525/)
