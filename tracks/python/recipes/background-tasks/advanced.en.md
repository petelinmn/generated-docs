---
title: "Background tasks: production"
lang: en
track: python
kind: recipe
doc: advanced
slug: background-tasks
part: 2
tags: [background-tasks,task-queue,fastapi,asyncio,idempotency,outbox]
versions: "Python 3.15, FastAPI 0.165"
status: draft
updated: 2026-12-04
---

# Background tasks: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [minimum](basics.en.md). The examples were run on Python 3.15.2, FastAPI 0.165.

## A queue and task status

When the work is long and the client needs the result, a queue is built: a request enqueues a task and at once gets `202 Accepted` with an identifier, workers take tasks from the queue, the client polls the status.

`jobs_app.py`:

```python
import asyncio
from contextlib import asynccontextmanager

from fastapi import FastAPI, HTTPException

JOBS: dict[str, dict] = {}


async def process(payload: str) -> str:
    await asyncio.sleep(0.01)
    if payload == "bad":
        raise ValueError("cannot process 'bad'")
    return payload.upper()


async def worker(queue: asyncio.Queue) -> None:
    while True:
        job_id = await queue.get()
        job = JOBS[job_id]
        try:
            job["status"] = "running"
            job["result"] = await process(job["payload"])
            job["status"] = "done"
        except Exception as e:                   # a failing job must not kill the worker
            job["status"], job["error"] = "failed", str(e)
        finally:
            queue.task_done()


@asynccontextmanager
async def lifespan(app: FastAPI):
    app.state.queue = asyncio.Queue(maxsize=2)          # bounded: backpressure
    workers = [asyncio.create_task(worker(app.state.queue)) for _ in range(2)]
    yield
    await app.state.queue.join()                         # finish accepted jobs
    for w in workers:
        w.cancel()


app = FastAPI(lifespan=lifespan)


@app.post("/jobs", status_code=202)
async def create_job(payload: str) -> dict:
    job_id = str(len(JOBS) + 1)
    JOBS[job_id] = {"status": "queued", "payload": payload}
    try:
        app.state.queue.put_nowait(job_id)
    except asyncio.QueueFull:
        del JOBS[job_id]
        raise HTTPException(503, "queue is full, try later", headers={"Retry-After": "5"})
    return {"id": job_id}


@app.get("/jobs/{job_id}")
async def get_job(job_id: str) -> dict:
    job = JOBS.get(job_id)
    if job is None:
        raise HTTPException(404, "no such job")
    return {k: v for k, v in job.items() if k != "payload"}
```

- `lifespan` creates a bounded queue and starts workers at startup, and at shutdown waits for accepted tasks (`queue.join()`) and cancels the workers.
- A worker wraps the work in `try/except`: a task's error is written into the status `failed`, the worker lives on; `task_done()` — in `finally`.
- The status is kept in `JOBS` (in reality — a database or Redis: a dict is lost on restart and is not visible to other processes).

```python
import time

from fastapi.testclient import TestClient

from jobs_app import app

with TestClient(app) as client:
    created = client.post("/jobs", params={"payload": "hello"})
    print(created.status_code, created.json())
    bad = client.post("/jobs", params={"payload": "bad"}).json()["id"]
    time.sleep(0.2)                                       # give the workers time
    print(client.get("/jobs/1").json())
    print(client.get(f"/jobs/{bad}").json())
    print(client.get("/jobs/99").status_code)
```

```text
202 {'id': '1'}
{'status': 'done', 'result': 'HELLO'}
{'status': 'failed', 'error': "cannot process 'bad'"}
404
```

## Queue overflow

The queue is bounded (`maxsize=2`): on overflow `put_nowait` raises `QueueFull`, and the handler answers `503` with `Retry-After`. This is backpressure: better to refuse than to pile up tasks endlessly and run out of memory.

## Retries and a dead-letter queue

For temporary errors the worker retries the task with a wait ([tenacity](../../libraries/tenacity/overview.en.md)); after the attempts are exhausted the task goes to a dead-letter queue for manual handling. A retry is acceptable only for idempotent work:

```python
import asyncio

processed: dict[str, str] = {}
calls = 0


async def handle(message_id: str, payload: str) -> str:
    """Idempotent: a repeated delivery returns the first result and does no work."""
    global calls
    if message_id in processed:
        return processed[message_id]
    calls += 1
    processed[message_id] = payload.upper()
    return processed[message_id]


async def main() -> None:
    await asyncio.gather(handle("m1", "a"), handle("m2", "b"))
    await handle("m1", "a")                                 # a redelivery
    print(processed, "| real work done:", calls)


asyncio.run(main())
```

```text
{'m1': 'A', 'm2': 'B'} | real work done: 2
```

## Tests

`test_jobs.py`:

```python
import time

from fastapi.testclient import TestClient

from jobs_app import JOBS, app


def wait_for(client, job_id, status, timeout=2.0):
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        body = client.get(f"/jobs/{job_id}").json()
        if body["status"] == status:
            return body
        time.sleep(0.01)
    raise AssertionError(f"job {job_id} did not reach {status}: {body}")


def test_job_completes():
    JOBS.clear()
    with TestClient(app) as client:
        job_id = client.post("/jobs", params={"payload": "abc"}).json()["id"]
        assert wait_for(client, job_id, "done")["result"] == "ABC"


def test_failed_job_does_not_kill_the_worker():
    JOBS.clear()
    with TestClient(app) as client:
        bad = client.post("/jobs", params={"payload": "bad"}).json()["id"]
        good = client.post("/jobs", params={"payload": "ok"}).json()["id"]
        assert wait_for(client, bad, "failed")["error"].startswith("cannot process")
        assert wait_for(client, good, "done")["result"] == "OK"
```

```console
$ pytest -q
..                                                                       [100%]
2 passed
```

The tests wait for the needed status with a timeout rather than a guessed `sleep`; `TestClient` as a context manager starts the `lifespan` — the workers run.

## Best practices

- A task must be idempotent and pass references (ids), not heavy data.
- Status and results — in a shared store, not in process memory.
- Limit the queue and the number of workers; refusal is better than degradation.
- Log the start, end, errors with the task identifier ([logging](../logging-setup/overview.en.md)).
- Graceful shutdown: stop accepting, wait, cancel the workers.

## Related materials

- [Basics](basics.en.md) · [Scale and edges](expert.en.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)
- Recipe: authentication in FastAPI

## Sources

- [FastAPI: Lifespan Events](https://fastapi.tiangolo.com/advanced/events/)
- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [MDN: 202 Accepted](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/202)
- [MDN: 503 Service Unavailable, Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/503)
- [FastAPI: Testing Events (lifespan)](https://fastapi.tiangolo.com/advanced/testing-events/)
