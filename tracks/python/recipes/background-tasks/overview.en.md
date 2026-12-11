---
title: "Background tasks"
lang: en
track: python
kind: recipe
doc: overview
slug: background-tasks
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-11
---

# Background tasks

🌐 [Русский](overview.ru.md) · **English**

> Recipe: how to do work "outside the request" — from `BackgroundTasks` in FastAPI to a queue with workers and task status, and when that is no longer enough.

## In short

Sending an email, building a report, calling a slow API must not hold up the response to the client. There are three levels of solution: a background task inside the process ([FastAPI](../../modules/19-web-fastapi/overview.en.md) `BackgroundTasks`, `asyncio.create_task`), your own queue with workers in the same application, and an external task queue (Celery, RQ, arq) with a broker. The more important it is not to lose a task, the higher the level.

## Key ideas

- A background task runs after the response and is lost on a process restart.
- Blocking code goes to a thread (`asyncio.to_thread`), otherwise the whole event loop stands still.
- A `202 Accepted` response + an identifier + status polling.
- The queue is bounded; on overflow — 503 and `Retry-After`.
- A worker must not die from a task's error; retries and a dead-letter queue.
- "At least once" delivery requires idempotent handlers; an outbox saves from losing messages.

## Minimal example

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

## When to use and when not

| Situation | Choice |
|---|---|
| Short non-critical work after the response | `BackgroundTasks` |
| Longer work, status needed, loss unacceptable, one service | a queue with workers and a status store |
| Several machines, a schedule, retries, monitoring | Celery, RQ, arq, Dramatiq with a broker |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | FastAPI `BackgroundTasks`, `asyncio.create_task`, blocking code in a thread, when a background task is not the answer |
| [2. Advanced theory](advanced.en.md) | a queue with workers in the lifespan, task status (202 + polling), retries, queue overflow, graceful shutdown, tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md) · [14 · Asyncio](../../modules/14-asyncio/overview.en.md) · [15 · Concurrency](../../modules/15-concurrency/overview.en.md)
- [Recipe: an async scraper](../async-scraper/overview.en.md)
- Analogues: [C#: background jobs](../../../csharp/recipes/background-jobs/overview.en.md)
