---
title: "06 · Asynchrony: advanced"
lang: en
track: fastapi
kind: module
doc: advanced
slug: 06-async-and-concurrency
part: 2
tags: [fastapi, asyncio, event-loop, thread-pool, concurrency]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 06 · Asynchrony: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1 h

## The thread pool is limited

```python
import asyncio
import time

import anyio.to_thread
from fastapi import FastAPI
from httpx import ASGITransport, AsyncClient
from starlette.concurrency import run_in_threadpool

app = FastAPI()


@app.get("/slow")
def slow():
    time.sleep(0.2)
    return "ok"


@app.get("/mixed")
async def mixed():
    await run_in_threadpool(time.sleep, 0.2)  # blocking call from async code
    return "ok"


async def measure(client, url, count):
    start = time.perf_counter()
    await asyncio.gather(*(client.get(url) for _ in range(count)))
    print(f"{url} x{count}: {time.perf_counter() - start:.1f} s")


async def main():
    print("threads:", anyio.to_thread.current_default_thread_limiter().total_tokens)
    async with AsyncClient(transport=ASGITransport(app=app), base_url="http://test") as client:
        await measure(client, "/slow", 40)
        await measure(client, "/slow", 80)
        await measure(client, "/mixed", 40)


asyncio.run(main())
```

```text
threads: 40
/slow x40: 0.2 s
/slow x80: 0.5 s
/mixed x40: 0.2 s
```

- No more than 40 blocking functions per process run at once: 80 requests went in two waves.
- `run_in_threadpool` moves a blocking call from asynchronous code into the same pool.
- `def` dependencies also run in the pool. Raising the limit makes sense only if what is waited on withstands it: a database connection pool, for example.

## Background tasks

```python
import time

from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()
sent: list[str] = []


def send_receipt(email: str):
    time.sleep(0.1)
    sent.append(email)


@app.post("/orders", status_code=201)
def create(email: str, tasks: BackgroundTasks):
    tasks.add_task(send_receipt, email)
    return {"sent_before_response": len(sent)}


print(TestClient(app).post("/orders?email=anna@example.com").json())
print(sent)
```

```text
{'sent_before_response': 0}
['anna@example.com']
```

The response was built before the letter was sent: `sent_before_response` is 0. `BackgroundTasks` lives in the same process: on a restart the task is lost and there are no retries. Important and long work needs a task queue with separate workers.

## Shared resources

An asynchronous client and a connection pool are created once in `lifespan` and reused. Data changed across `await` is protected with `asyncio.Lock` ([exercise 2](exercises.en.md)).

## Related materials

- [Errors and middleware](../05-errors-and-middleware/overview.en.md)
- [asyncio in Python](../../../python/modules/14-asyncio/overview.en.md)
- [async/await in C#](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Starlette: thread pool](https://starlette.dev/threadpool/)
- [Background tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [Lifespan events](https://fastapi.tiangolo.com/advanced/events/)
