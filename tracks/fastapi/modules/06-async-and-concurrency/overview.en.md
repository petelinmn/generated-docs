---
title: "06 · Asynchrony"
lang: en
track: fastapi
kind: module
doc: overview
slug: 06-async-and-concurrency
part: 2
levels: [1, 2, 3, 4]
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Asynchrony

🌐 [Русский](overview.ru.md) · **English**

> FastAPI runs `async def` in the event loop and `def` in a thread pool. The choice decides whether one slow request delays all the others.

## In short

The module covers the two kinds of handlers, blocking code, parallel calls, the thread pool and background tasks.

## Key ideas

- There is one event loop: while it is busy, other requests wait.
- Blocking functions must not be called inside `async def`.
- A `def` handler runs in a separate thread.
- Independent waits are started at the same time.
- The thread pool is limited.

## Minimal example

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

## When to use it and when not

| Handler code | Declaration |
|---|---|
| Asynchronous libraries (`await`) | `async def` |
| Blocking libraries | `def` |
| Long computations | a separate process or a task queue |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `def` and `async def`, the event loop, blocking code |
| [2. Advanced](advanced.en.md) | parallel calls, the thread pool, background tasks, timeouts |
| [3. Expert](expert.en.md) | server processes and threads, cancellation, gotchas |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn fastapi 06-async-and-concurrency level 5` |
| 6. Tests | not created yet — `/learn fastapi 06-async-and-concurrency level 6` |

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)
- [12 · Asynchrony and background tasks (Django)](../../../django/modules/12-async-and-tasks/overview.en.md)
- [11 · WebSocket and streams (FastAPI)](../11-websockets-and-streaming/overview.en.md)
- [13 · Production (FastAPI)](../13-production/overview.en.md)
