---
title: "06 · Asynchrony: basics"
lang: en
track: fastapi
kind: module
doc: basics
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Asynchrony: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-errors-and-middleware/basics.en.md), [asyncio](../../../python/modules/14-asyncio/overview.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" storefront opens a product and waits for a price from one service and the stock from another. Almost all the time the server is not computing but waiting. If it takes no other requests while waiting, ten customers line up. By the end of the module the reader can:

- choose between `def` and `async def`;
- find blocking code;
- wait for several answers at once.

## Model: one waiter and helpers

The **event loop** is one worker that advances many tasks in turn. At an `await` a task says "I am waiting" and gives up control; the loop takes the next one. This is a waiter who does not stand at the kitchen while a dish is cooking.

A **blocking call** is one that waits without `await`: `time.sleep`, an ordinary database driver, `requests`. The waiter froze at the kitchen, and the whole room waits.

For blocking code FastAPI has helpers — a **thread pool**: a handler declared with `def` goes to a separate thread.

```mermaid
flowchart TD
  R[request] --> K{handler}
  K -- "async def" --> L["event loop<br/>one thread"]
  K -- "def" --> P["thread pool"]
```

## A comparison on five requests

The `main.py` file:

```python
import asyncio
import threading
import time

from fastapi import FastAPI

app = FastAPI()


@app.get("/blocking")
async def blocking():
    time.sleep(0.2)  # wrong: stops the event loop
    return "ok"


@app.get("/threaded")
def threaded():
    time.sleep(0.2)
    return "ok"


@app.get("/awaiting")
async def awaiting():
    await asyncio.sleep(0.2)
    return "ok"


@app.get("/thread/sync")
def sync_thread():
    return threading.current_thread() is threading.main_thread()


@app.get("/thread/async")
async def async_thread():
    return threading.current_thread() is threading.main_thread()
```

Five simultaneous requests to each route, the `load.py` file:

```python
import asyncio
import time

from httpx import ASGITransport, AsyncClient

from main import app


async def main():
    transport = ASGITransport(app=app)
    async with AsyncClient(transport=transport, base_url="http://test") as client:
        for url in ("/blocking", "/threaded", "/awaiting"):
            start = time.perf_counter()
            await asyncio.gather(*(client.get(url) for _ in range(5)))
            print(f"{url:10} {time.perf_counter() - start:.1f} s")
        print("def on main thread:", (await client.get("/thread/sync")).json())
        print("async def on main thread:", (await client.get("/thread/async")).json())


asyncio.run(main())
```

```bash
python load.py
```

```text
/blocking  1.0 s
/threaded  0.3 s
/awaiting  0.2 s
def on main thread: False
async def on main thread: True
```

Walkthrough:

- `/blocking`: `time.sleep` inside `async def` stops the loop. The requests ran one after another: 5 × 0.2 s.
- `/threaded`: the same `time.sleep`, but in pool threads; the requests waited simultaneously.
- `/awaiting`: the waits overlapped in one thread.
- A `def` handler does not run on the main thread, an `async def` one does: the event loop in this program runs on the main thread.

`ASGITransport` sends requests straight into the application with no network, and `AsyncClient` allows keeping several at once.

## Parallel waits

Sequential `await` adds up the times. Independent calls are started together:

```python
import asyncio
import time

from fastapi import FastAPI, HTTPException
from fastapi.testclient import TestClient

app = FastAPI()


async def price(product: str) -> int:
    await asyncio.sleep(0.2)
    return {"sencha": 450, "assam": 300}[product]


async def stock(product: str) -> int:
    await asyncio.sleep(0.2)
    return 3


@app.get("/sequential/{product}")
async def sequential(product: str):
    return [await price(product), await stock(product)]


@app.get("/parallel/{product}")
async def parallel(product: str):
    async with asyncio.TaskGroup() as group:
        cost = group.create_task(price(product))
        left = group.create_task(stock(product))
    return [cost.result(), left.result()]


@app.get("/limited/{product}")
async def limited(product: str):
    try:
        async with asyncio.timeout(0.05):
            return await price(product)
    except TimeoutError:
        raise HTTPException(504, "price service is too slow")


with TestClient(app) as client:
    for url in ("/sequential/sencha", "/parallel/sencha"):
        start = time.perf_counter()
        print(url, client.get(url).json(), f"{time.perf_counter() - start:.1f} s")
    response = client.get("/limited/sencha")
    print(response.status_code, response.json())
```

```text
/sequential/sencha [450, 3] 0.4 s
/parallel/sencha [450, 3] 0.2 s
504 {'detail': 'price service is too slow'}
```

- Sequentially it is the sum of the delays, together the largest of them.
- `TaskGroup` waits for all tasks; if one fails, the others are cancelled.
- `asyncio.timeout` bounds the wait: a slow external service must not hold a request forever. Status 504 says that an external source did not answer.

## When to use

**`async def`** — when all waits inside are done through `await`: an asynchronous HTTP client, an asynchronous driver.

**`def`** — when the library is blocking. This is the safe default when in doubt.

| Situation | Choose | Why the other is bad |
|---|---|---|
| `httpx.AsyncClient` | `async def` | `await` cannot be written in `def` |
| an ordinary database driver | `def` | `async def` would stop the loop |
| one blocking action in an asynchronous handler | `run_in_threadpool` | a direct call blocks |
| a heavy computation | a process or a queue | threads give no parallel computation under the GIL |

## Try it yourself

<details>
<summary>Change the `/blocking` declaration to `def`. What does the measurement show?</summary>


About 0.2 s: the function goes to the thread pool.


</details>

<details>
<summary>What does `/parallel` return if `stock` raises?</summary>


The exception leaves `TaskGroup` as an `ExceptionGroup`, and the `price` task is cancelled; the client gets 500.


</details>

## Beginner mistakes

- ❌ `async def` "because it is faster" with blocking calls → ✅ `def`.
- ❌ `time.sleep` in `async def` → ✅ `await asyncio.sleep`.
- ❌ A coroutine without `await` → ✅ `await` or a task.
- ❌ Waiting with no timeout → ✅ `asyncio.timeout` or the client's timeout.

## Summary

- `async def` runs in the event loop, `def` in the thread pool.
- One blocking call in the loop delays all requests.
- Independent waits are started together and bounded in time.

**Next:** the main source of waiting is the database. Sessions and transactions in FastAPI are [module 07 in the roadmap](../../overview.en.md).

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Concurrency and async / await](https://fastapi.tiangolo.com/async/)
- [Coroutines and tasks](https://docs.python.org/3/library/asyncio-task.html)
- [HTTPX: async support](https://www.python-httpx.org/async/)
