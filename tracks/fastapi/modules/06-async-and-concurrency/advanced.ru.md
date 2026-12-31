---
title: "06 · Асинхронность: продвинутая теория"
lang: ru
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

# 06 · Асинхронность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Пул потоков ограничен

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

- Одновременно выполняется не больше 40 блокирующих функций на процесс: 80 запросов прошли двумя волнами.
- `run_in_threadpool` выносит блокирующий вызов из асинхронного кода в тот же пул.
- В пуле идут и зависимости `def`. Увеличивать лимит имеет смысл, только если это выдержит то, чего ждут: например, пул соединений базы.

## Фоновые задачи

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

Ответ построен до отправки письма: `sent_before_response` равно 0. `BackgroundTasks` живёт в том же процессе: при перезапуске задача пропадёт, повторов нет. Для важного и долгого нужна очередь задач с отдельными исполнителями.

## Общие ресурсы

Асинхронный клиент и пул соединений создают один раз в `lifespan` и переиспользуют. Изменяемые данные между `await` защищают `asyncio.Lock` ([упражнение 2](exercises.ru.md)).

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [asyncio в Python](../../../python/modules/14-asyncio/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Starlette: thread pool](https://starlette.dev/threadpool/)
- [Background tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [Lifespan events](https://fastapi.tiangolo.com/advanced/events/)
