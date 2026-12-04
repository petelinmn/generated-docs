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
updated: 2026-12-04
---

# Background tasks: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, FastAPI 0.165, Starlette 1.10 (`httpx2` is installed for `TestClient`). **Time:** ~30 min.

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

## asyncio.create_task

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

## Related materials

- [Production](advanced.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md)

## Sources

- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [asyncio: create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
