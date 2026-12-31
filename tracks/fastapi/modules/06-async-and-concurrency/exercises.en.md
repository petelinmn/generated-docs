---
title: "Exercises: 06 · Asynchrony"
lang: en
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

# Exercises: 06 · Asynchrony

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Limit concurrency

**Task:** make 10 calls so that no more than three run at once.

<details>
<summary>Hint</summary>


`asyncio.Semaphore`.


</details>

<details>
<summary>Solution</summary>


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

## 2. A race in one thread

**Task:** show that a counter loses updates across `await`, and fix it.

<details>
<summary>Hint</summary>


`asyncio.Lock`.


</details>

<details>
<summary>Solution</summary>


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

All tasks read 0 before the first write: no threads are needed for a race.


</details>

## 3. A blocking library

**Task:** an asynchronous handler calls a blocking `render_pdf(order)`. Fix it.

<details>
<summary>Hint</summary>


Move the call to a thread.


</details>

<details>
<summary>Solution</summary>


```python
pdf = await run_in_threadpool(render_pdf, order)
```

If rendering loads the processor for long, threads do not help: the task goes to a separate process.


</details>
