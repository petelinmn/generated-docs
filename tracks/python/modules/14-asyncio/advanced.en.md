---
title: "Asyncio: advanced"
lang: en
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

# Asyncio: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). The examples were run on Python 3.15.2.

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

`asyncio.TaskGroup` (3.11+) is **structured concurrency**: the `async with` block does not finish until all tasks finish. If one task fails, the others are cancelled, and the errors are collected into an `ExceptionGroup` handled with `except*` ([06 · Exceptions](../06-exceptions-and-context-managers/advanced.en.md#exceptiongroup-and-except)).

## Timeouts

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

`asyncio.timeout(seconds)` (3.11+) cancels everything running in the block and turns the cancellation into `TimeoutError`. `wait_for` is the older option for a single coroutine. Every network call needs a timeout.

## Cancellation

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

`task.cancel()` raises `CancelledError` at the point where the task waits. The task may release resources in `except`/`finally`, but the exception must be re-raised — otherwise the cancellation is lost ([expert theory](expert.en.md#swallowed-cancellation)).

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

`Semaphore(n)` lets at most `n` tasks into the block at once — this is how load on a server or the number of open connections is limited. asyncio synchronization primitives: `Lock`, `Semaphore`, `Event`, `Condition`, `Barrier`.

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

`asyncio.Queue` connects producers and consumers. `maxsize` gives backpressure: the producer waits if the queue is full. `task_done` + `join` — wait until every item is processed. Since Python 3.13 there is `Queue.shutdown()`.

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

`asyncio.to_thread(func, *args)` runs a blocking function in a thread pool without stopping the event loop. For CPU-heavy code — `loop.run_in_executor(ProcessPoolExecutor(), ...)` ([15 · Threads and processes](../15-concurrency/overview.en.md)).

## Async iterators and context managers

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

| Syntax | Protocol |
|---|---|
| `async for x in it` | `__aiter__`, `__anext__` |
| `async with cm` | `__aenter__`, `__aexit__` |
| `async def` + `yield` | an async generator |
| `[x async for x in it]` | an async comprehension |
| `@asynccontextmanager` | a manager from an async generator |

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

`as_completed` yields results in completion order — handy to show progress or handle the first responses right away.

## Real HTTP

Network requests are made with an async client — for example, httpx:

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

One client for the whole application reuses connections; `TaskGroup` and the pool limits control concurrency.

## Best practices

- One entry point `asyncio.run(main())`.
- `TaskGroup` instead of bare `create_task` and `gather`.
- A timeout on every external operation.
- Limiting concurrency with a `Semaphore` or the client's limits.
- No blocking calls: async libraries or `to_thread`.
- Always re-raise `CancelledError`.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- Recipe: an async scraper
- [19 · Web with FastAPI](../19-web-fastapi/overview.en.md)

## Sources

- [asyncio: Task Groups](https://docs.python.org/3/library/asyncio-task.html#task-groups)
- [asyncio: Timeouts](https://docs.python.org/3/library/asyncio-task.html#timeouts)
- [asyncio: Synchronization Primitives](https://docs.python.org/3/library/asyncio-sync.html)
- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [asyncio.to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
- [PEP 525: Asynchronous Generators](https://peps.python.org/pep-0525/)
