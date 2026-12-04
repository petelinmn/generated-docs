---
title: "Фоновые задачи: production"
lang: ru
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

# Фоновые задачи: production

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [минимум](basics.ru.md). Примеры запускались на Python 3.15.2, FastAPI 0.165.

## Очередь и статус задачи

Когда работа длинная и клиенту нужен результат, строят очередь: запрос ставит задачу и сразу получает `202 Accepted` с идентификатором, воркеры берут задачи из очереди, клиент опрашивает статус.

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

- `lifespan` создаёт ограниченную очередь и запускает воркеров при старте, а при остановке дожидается принятых задач (`queue.join()`) и отменяет воркеров.
- Воркер оборачивает работу в `try/except`: ошибка задачи пишется в статус `failed`, воркер живёт дальше; `task_done()` — в `finally`.
- Статус хранится в `JOBS` (в реальности — база или Redis: словарь теряется при перезапуске и не виден другим процессам).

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

## Переполнение очереди

Очередь ограничена (`maxsize=2`): при переполнении `put_nowait` бросает `QueueFull`, и обработчик отвечает `503` с `Retry-After`. Это обратное давление: лучше отказать, чем копить задачи без конца и упасть по памяти.

## Повторы и мёртвая очередь

Для временных ошибок воркер повторяет задачу с паузой ([tenacity](../../libraries/tenacity/overview.ru.md)); после исчерпания попыток задача уходит в «мёртвую очередь» (dead-letter) для ручного разбора. Повтор допустим только для идемпотентной работы:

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

## Тесты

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

Тесты ждут нужного статуса с таймаутом, а не `sleep` на глаз; `TestClient` как контекстный менеджер запускает `lifespan` — воркеры работают.

## Лучшие практики

- Задача должна быть идемпотентной и передавать ссылки (id), а не тяжёлые данные.
- Статус и результаты — в общем хранилище, не в памяти процесса.
- Ограничивать очередь и число воркеров; отказ лучше деградации.
- Логировать начало, конец, ошибки с идентификатором задачи ([логирование](../logging-setup/overview.ru.md)).
- Корректная остановка: перестать принимать, дождаться, отменить воркеры.

## Связанные материалы

- [Основы](basics.ru.md) · [Масштаб и грани](expert.ru.md)
- [14 · Asyncio](../../modules/14-asyncio/overview.ru.md)
- Рецепт: аутентификация в FastAPI

## Источники

- [FastAPI: Lifespan Events](https://fastapi.tiangolo.com/advanced/events/)
- [asyncio: Queues](https://docs.python.org/3/library/asyncio-queue.html)
- [MDN: 202 Accepted](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/202)
- [MDN: 503 Service Unavailable, Retry-After](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Status/503)
- [FastAPI: Testing Events (lifespan)](https://fastapi.tiangolo.com/advanced/testing-events/)
