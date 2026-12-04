---
title: "Фоновые задачи: минимальное решение"
lang: ru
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

# Фоновые задачи: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, FastAPI 0.165, Starlette 1.10 (для `TestClient` установлен `httpx2`). **Время:** ~30 мин.

## Задача

Регистрация пользователя должна отвечать сразу, а письмо — отправляться позже и не задерживать ответ. Общая форма задачи: ответить быстро, а долгую работу сделать «в стороне».

## Фоновые задачи FastAPI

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

- `BackgroundTasks` передаётся в обработчик как параметр; `add_task(func, *args)` откладывает вызов на **после** отправки ответа (в журнале сначала `handler finished`, потом письмо).
- Синхронная функция выполняется в пуле потоков, `async def` — в цикле событий.
- Клиент получил `201` независимо от того, что будет с задачей.

Что при ошибке в задаче:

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

Клиент уже получил успех; ошибка остаётся на стороне сервера (в журнале). Поэтому задача должна сама логировать неудачу и не рассчитывать на то, что кто-то увидит исключение.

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

`asyncio.create_task` запускает корутину «в стороне». Цикл событий держит только слабую ссылку на задачу, поэтому сохраняйте её (множество + `add_done_callback(discard)`), иначе задачу может удалить сборщик мусора раньше срока. Это поведение описано в документации `asyncio.create_task`.

## Блокирующий код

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

Синхронная тяжёлая функция внутри `async def` замораживает все остальные корутины. `asyncio.to_thread` отправляет её в поток, и цикл продолжает работать (тики идут, пока считается отчёт).

## Ошибки новичка

- Считать, что фоновая задача «гарантированно выполнится»: перезапуск процесса её убьёт.
- Блокировать цикл событий (`time.sleep`, `requests`, тяжёлые вычисления) в `async def`.
- Не хранить ссылку на задачу из `create_task`.
- Запускать долгую (минуты) работу как `BackgroundTasks`: нет статуса, повторов, ограничения нагрузки.
- Игнорировать ошибки фоновой задачи.

## Связанные материалы

- [Production](advanced.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md)

## Источники

- [FastAPI: Background Tasks](https://fastapi.tiangolo.com/tutorial/background-tasks/)
- [asyncio: create_task](https://docs.python.org/3/library/asyncio-task.html#asyncio.create_task)
- [asyncio: to_thread](https://docs.python.org/3/library/asyncio-task.html#asyncio.to_thread)
