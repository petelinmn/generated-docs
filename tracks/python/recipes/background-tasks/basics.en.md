---
title: "Background tasks: the minimal solution"
lang: en
track: python
kind: recipe
doc: basics
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-24
---

# Background tasks: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 19 · Web with FastAPI](../../modules/19-web-fastapi/basics.en.md), [module 14 · asyncio](../../modules/14-asyncio/basics.en.md), [the logging recipe](../logging-setup/overview.en.md) · **Time:** ~30 min.

## What this recipe is about

A web request must answer quickly: a user will not wait ten seconds while the service sends an email, builds a report or calls a slow third-party API. The solution is to answer at once and do the long work "on the side". The recipe shows three ways to do this in Python (FastAPI background tasks, `asyncio` tasks, moving blocking code to a thread) and explains what none of them guarantees.

By the end of the recipe the reader can:

- defer work to the moment after the response is sent;
- start `asyncio` tasks and not lose references to them;
- not block the event loop with heavy code;
- give the client the status of background work and record its errors.

## How background tasks work

An analogy: an order in a restaurant. The waiter takes the order and at once says "accepted" (the response to the client), and the kitchen cooks the dish after that. The client does not stand at the stove. But if the kitchen burns down, the order is lost, and the waiter will not know unless a way to report is agreed: for example, a board with order states.

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Handler
    participant B as Background task
    C->>A: POST /orders/7/receipt
    A->>A: create job_id, status queued
    A-->>C: 202 + job_id
    A->>B: run after the response
    B->>B: send the receipt
    B->>B: status done or failed
    C->>A: GET /jobs/job_id
    A-->>C: status
```

New terms:

- **Background task** — work performed after the response to a client or in parallel with it.
- **Code 202 Accepted** — "the request is accepted, but processing is not finished yet".
- **Job identifier (job id)** — the key by which the client asks about the result.
- **Polling** — the client's periodic requests about a task's state.
- **Event loop** — the `asyncio` scheduler; a blocking call inside it stops all other coroutines.

The examples were run on Python 3.15.2, FastAPI 0.165, Starlette 1.10 (`httpx2` is installed for `TestClient`).

## The task

User registration must answer at once, and the email must be sent later without delaying the response. The general shape of the task: respond quickly and do the long work "on the side".

## FastAPI background tasks

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

log: list[str] = []
app = FastAPI()


def send_welcome_email(to: str) -> None:
    log.append(f"email to {to}")             # a slow call in real life


@app.post("/signup", status_code=201)
def signup(email: str, background: BackgroundTasks) -> dict:
    log.append("handler finished")
    background.add_task(send_welcome_email, email)   # runs AFTER the response is sent
    return {"ok": True}


with TestClient(app) as client:
    response = client.post("/signup", params={"email": "ann@example.org"})
    print(response.status_code, response.json())
print(log)
```

```text
201 {'ok': True}
['handler finished', 'email to ann@example.org']
```

- `BackgroundTasks` is passed to the handler as a parameter; `add_task(func, *args)` defers the call until **after** the response is sent (the log shows `handler finished` first, then the email).
- A synchronous function runs in the thread pool, `async def` — in the event loop.
- The client got `201` regardless of what happens to the task.

What happens on an error in the task:

```python
from fastapi import BackgroundTasks, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


def failing_task() -> None:
    raise RuntimeError("the task failed after the response")


@app.post("/go")
def go(background: BackgroundTasks) -> dict:
    background.add_task(failing_task)
    return {"accepted": True}


with TestClient(app, raise_server_exceptions=False) as client:
    response = client.post("/go")
print(response.status_code, response.json())     # the client already got a success
```

```text
200 {'accepted': True}
```

The client has already received success; the error stays on the server side (in the log). So the task must log its own failure and not rely on someone seeing the exception.

## Tasks in asyncio

```python
import asyncio

background: set[asyncio.Task] = set()      # a strong reference keeps the task from being garbage collected


def spawn(coro) -> asyncio.Task:
    task = asyncio.create_task(coro)
    background.add(task)
    task.add_done_callback(background.discard)
    return task


async def main() -> None:
    results = []

    async def job(n: int) -> None:
        await asyncio.sleep(0.01)
        results.append(n)

    for n in range(3):
        spawn(job(n))
    print("tasks running:", len(background))
    await asyncio.gather(*background)
    print("results:", sorted(results), "| left:", len(background))


asyncio.run(main())
```

```text
tasks running: 3
results: [0, 1, 2] | left: 0
```

`asyncio.create_task` starts a coroutine "on the side". The event loop holds only a weak reference to a task, so keep it (a set + `add_done_callback(discard)`), otherwise the garbage collector may remove the task early. This behavior is described in the `asyncio.create_task` documentation.

## Blocking code

```python
import asyncio
import time


def blocking_report(n: int) -> str:
    time.sleep(0.05)                       # blocking: would freeze the event loop if called directly
    return f"report {n}"


async def ticker(ticks: list[int]) -> None:
    for i in range(5):
        ticks.append(i)
        await asyncio.sleep(0.01)


async def main() -> None:
    ticks: list[int] = []
    tick_task = asyncio.create_task(ticker(ticks))
    report = await asyncio.to_thread(blocking_report, 1)    # runs in a worker thread
    await tick_task
    print(report, "| the loop kept ticking:", ticks)


asyncio.run(main())
```

```text
report 1 | the loop kept ticking: [0, 1, 2, 3, 4]
```

A heavy synchronous function inside `async def` freezes all the other coroutines. `asyncio.to_thread` sends it to a thread and the loop keeps working (the ticks go on while the report is computed).

## Beginner mistakes

- Assuming a background task "is guaranteed to run": a process restart kills it.
- Blocking the event loop (`time.sleep`, `requests`, heavy computation) in `async def`.
- Not keeping a reference to the task from `create_task`.
- Running long (minutes) work as `BackgroundTasks`: no status, retries, load limiting.
- Ignoring errors of a background task.

## A scenario: an order receipt with a status

A client asks for a receipt for an order to be sent. The service answers `202` with a job identifier; sending is done after the response and records the result (`done` or `failed`); the client asks the status by the identifier. The task's error must not vanish: it is written to the log with a traceback and reflected in the status.

```python
import logging
import sys
import uuid

from fastapi import BackgroundTasks, FastAPI, HTTPException
from fastapi.testclient import TestClient

logging.basicConfig(level=logging.INFO, format="%(levelname)s %(message)s", stream=sys.stdout)
logging.getLogger("httpx").setLevel(logging.WARNING)   # silence the test client's own request log
log = logging.getLogger("shop")
app = FastAPI()
JOBS: dict[str, str] = {}                     # job id -> queued | done | failed


def send_receipt(job_id: str, order_id: int) -> None:
    """Slow work. It records its own outcome: nobody else will see the exception."""
    try:
        if order_id < 0:
            raise ValueError("unknown order")
        JOBS[job_id] = "done"
        log.info("receipt for order %d sent", order_id)
    except Exception:
        JOBS[job_id] = "failed"
        log.exception("receipt for order %d failed", order_id)


@app.post("/orders/{order_id}/receipt", status_code=202)
def request_receipt(order_id: int, background: BackgroundTasks) -> dict:
    job_id = uuid.uuid4().hex[:8]
    JOBS[job_id] = "queued"
    background.add_task(send_receipt, job_id, order_id)
    return {"job_id": job_id}


@app.get("/jobs/{job_id}")
def job_status(job_id: str) -> dict:
    if job_id not in JOBS:
        raise HTTPException(404, "unknown job")
    return {"job_id": job_id, "status": JOBS[job_id]}


with TestClient(app) as client:
    ok = client.post("/orders/7/receipt")
    bad = client.post("/orders/-1/receipt")
    print(ok.status_code, bad.status_code)
    print(client.get(f"/jobs/{ok.json()['job_id']}").json()["status"])
    print(client.get(f"/jobs/{bad.json()['job_id']}").json()["status"])
    print(client.get("/jobs/nope").status_code)
```

Output (the path in the traceback is shortened to `a.py`):

```text
INFO receipt for order 7 sent
ERROR receipt for order -1 failed
Traceback (most recent call last):
  File "a.py", line 19, in send_receipt
    raise ValueError("unknown order")
ValueError: unknown order
202 202
done
failed
404
```

### Walkthrough

- The handler returns `202` right after queueing the task: `BackgroundTasks.add_task` defers the `send_receipt` call until the response is sent. The status is `queued` at first.
- By the time of the status request (in the test `TestClient` waits for the background work to finish) the task of order `7` gave `done` and the task of order `-1` gave `failed`. The log shows the record `receipt for order 7 sent` and the error with a traceback for `-1`.
- The task itself catches exceptions (`try/except Exception`) and records the outcome. This is the key rule: a background function is called by the framework, and there is no caller who would see the error.
- Without catching, behaviour is worse. A check: if `try/except` is removed, on a server the client still gets `202` and the status stays `queued` forever; in a `TestClient` with default settings the exception also surfaces in the test itself (`raise_server_exceptions=True`), which does not happen on a real server.
- `GET /jobs/nope` gives `404`: an unknown identifier is a regular client error, not a server failure.
- The state is kept in the `JOBS` dictionary in the process's memory: on a restart or with several workers it is lost or diverges. This is acceptable for an example but not for production (see below).

## Where the built-in tools end

`BackgroundTasks` and `asyncio.create_task` do their work inside the same process as the web server. Three limits follow. First: **no guarantee of execution**. If the process is restarted (a deployment, out of memory), the tasks that were running in it vanish without a trace, and the client will never get the receipt. Second: **no retries and accounting**: a failed task will not start again by itself, and the number of simultaneously running tasks is not limited, so a burst of requests may overload the service. Third: **a task shares resources with handlers** — heavy work slows down answers to new requests.

So built-in tools suit short and non-critical actions: sending a notification, writing an event to analytics, resetting a cache. If work must not be lost, lasts minutes or must be repeated on failures, a task queue with separate worker processes (Celery, RQ, Arq) or a message broker ([RabbitMQ](../../../rabbitmq/overview.en.md), [Kafka](../../../kafka/overview.en.md)) is used: the job is first reliably written to a queue and a worker takes it, performs it and confirms. The state of tasks is then kept in a database or Redis ([module 20](../../modules/20-databases/basics.en.md)), not in a process dictionary.

For retries on temporary failures inside a task [tenacity](../../libraries/tenacity/overview.en.md) fits. Only idempotent actions may be retried: a receipt sent twice is a nuisance, and a charge made twice is an accident.

## When to use what

| Task | Solution | Why |
|---|---|---|
| an email or notification after the response, loss is not terrible | `BackgroundTasks` | simple, no infrastructure |
| several parallel calls inside a handler | `asyncio.gather` / `TaskGroup` ([module 14](../../modules/14-asyncio/basics.en.md)) | the response waits for the result |
| a heavy synchronous function in `async def` | `asyncio.to_thread` | does not block the event loop |
| CPU computation | processes ([module 15](../../modules/15-concurrency/basics.en.md)) | threads are limited by the GIL |
| the task must not be lost, retries are needed | a task queue or a broker | reliability and accounting |
| a periodic schedule | a scheduler (cron, Celery beat) | a task by time, not by request |

Comparison: in .NET the analogues are `IHostedService`/`BackgroundService` and `Channel<T>` inside a process, and for reliable jobs Hangfire or a message broker ([ASP.NET Core](../../../aspnet-core/overview.en.md)). The division is the same: light actions in the process, critical ones through a queue.

## Try it yourself

1. Remove `try/except` from `send_receipt`. What does the client get and what status stays with the task on a real server?
2. What happens to `JOBS` if two server workers are started?
3. Why is the response `202` and not `200` or `201`?
4. How to send a heavy synchronous report from an `async def` handler without blocking the server?

<details>
<summary>Answers</summary>

1. The client still gets `202` because the response has already been sent, and the status stays `queued` forever (checked by a run: a success response code and `queued`). In a test with the default `TestClient` the exception additionally surfaces in the test itself.
2. Each worker has its own process and its own dictionary: a status request that lands on another worker will not find the task and returns `404`. The state must be kept in an external store.
3. `202 Accepted` means "accepted, processing not finished", `200` "done", `201` "a resource created". The receipt is not sent yet, so `202` fits.
4. Call it through `await asyncio.to_thread(report, ...)` — the function runs in a thread and the event loop continues serving other requests.

</details>

## Summary

- A fast response and long work are separated: the client gets `202` and an identifier, and the work is done after the response.
- `BackgroundTasks` and `asyncio.create_task` work inside the process: without guarantees, retries and limits.
- A background function catches and records its own errors: there is no caller who would see them.
- Blocking code in `async def` is moved to `asyncio.to_thread`, a reference to a `create_task` task is kept.
- Important work needs a queue or a broker and an external state store.

**Next:** the [production level](advanced.en.md) shows queues, retries and limiting parallelism.

## Related materials

- [Production](advanced.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md)

## Sources

- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [asyncio: create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
