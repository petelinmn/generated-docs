---
title: "12 · ASGI и устройство FastAPI: экспертная теория"
lang: ru
track: fastapi
kind: module
doc: expert
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI и устройство FastAPI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Lifespan — тоже сообщения

```python
import asyncio
from contextlib import asynccontextmanager

from fastapi import FastAPI


@asynccontextmanager
async def lifespan(app):
    print("  opening")
    yield {"pool": "a pool"}
    print("  closing")


app = FastAPI(lifespan=lifespan)


async def server():
    incoming, state = asyncio.Queue(), {}

    async def send(message):
        print(message["type"], "state:", state)

    task = asyncio.create_task(app({"type": "lifespan", "state": state}, incoming.get, send))
    await incoming.put({"type": "lifespan.startup"})
    await asyncio.sleep(0.05)
    print("... serving requests ...")
    await incoming.put({"type": "lifespan.shutdown"})
    await task


asyncio.run(server())
```

```text
  opening
lifespan.startup.complete state: {'pool': 'a pool'}
... serving requests ...
  closing
lifespan.shutdown.complete state: {'pool': 'a pool'}
```

Сервер вызывает приложение один раз с типом `lifespan` и держит вызов до остановки. Словарь из `yield` попал в `state`, и сервер копирует его в `scope` каждого запроса: отсюда `request.state`. Если старт бросит исключение, сервер получит `lifespan.startup.failed` и не начнёт принимать запросы.

## Цена слоёв

```python
import asyncio
import time

from fastapi import FastAPI
from pydantic import BaseModel
from starlette.applications import Starlette
from starlette.responses import JSONResponse, Response
from starlette.routing import Route


async def bare(scope, receive, send):
    await send({"type": "http.response.start", "status": 200, "headers": []})
    await send({"type": "http.response.body", "body": b'{"id": 1}'})


async def home(request):
    return JSONResponse({"id": 1})


class Tea(BaseModel):
    id: int


fast = FastAPI(telemetry={"tracing": False, "metrics": False, "logs": False})


@fast.get("/")
async def tea() -> Tea:
    return Tea(id=1)


async def receive():
    return {"type": "http.request", "body": b"", "more_body": False}


async def send(message): ...


async def measure(app, count=3000):
    for _ in range(300):  # warm up
        await app(new_scope(), receive, send)
    best = float("inf")
    for _ in range(3):
        started = time.perf_counter()
        for _ in range(count):
            await app(new_scope(), receive, send)
        best = min(best, (time.perf_counter() - started) / count)
    return best * 1e6


def new_scope():
    return {"type": "http", "method": "GET", "path": "/", "query_string": b"", "headers": [], "http_version": "1.1"}


for name, app in (("bare ASGI", bare), ("Starlette", Starlette(routes=[Route("/", home)])), ("FastAPI", fast)):
    print(f"{name}: about {asyncio.run(measure(app)):.0f} µs per request")
```

```text
bare ASGI: about 1 µs per request
Starlette: about 14 µs per request
FastAPI: about 55 µs per request
```

Замер на одном компьютере без сети; важны не числа, а порядок. Слои стоят десятки или сотни микросекунд, запрос к базе — миллисекунды. Ускорять фреймворк имеет смысл, когда остальное уже быстро.

## Справочник сообщений

| Тип `scope` | Входящие | Исходящие |
|---|---|---|
| `http` | `http.request`, `http.disconnect` | `http.response.start`, `http.response.body` |
| `websocket` | `websocket.connect`, `.receive`, `.disconnect` | `websocket.accept`, `.send`, `.close` |
| `lifespan` | `lifespan.startup`, `.shutdown` | `….complete`, `….failed` |

## Путь запроса в FastAPI

1. Uvicorn разбирает HTTP и создаёт задачу asyncio;
2. стек middleware;
3. маршрутизатор перебирает маршруты по порядку;
4. чтение тела, если план его требует;
5. `solve_dependencies`: обход дерева, `def` — в поток, результаты запоминаются на запрос;
6. обработчик;
7. проверка и сериализация ответа;
8. отправка, затем код зависимостей после `yield`.

## Подвохи

- Заголовки в `scope` — список пар байтов в нижнем регистре: одинаковые имена могут повторяться.
- Прочитанное тело второй раз не прочесть: middleware, забравшая его, обязана подменить `receive`.
- `from __future__ import annotations` превращает аннотации в строки: модели, объявленные **внутри функции**, FastAPI может не найти.
- Маршруты перебираются линейно: `/teas/{id}` перед `/teas/new` перехватит запрос.
- Декоратор без `functools.wraps` скрывает сигнатуру, и FastAPI увидит `*args, **kwargs`.
- `contextvars`, заданные в зависимости `def`, в обработчике не видны: у потока своя копия контекста.
- Обработчик ответа, вернувший `Response`, минует проверку `response_model`.

## Вопросы с собеседований

<details>
<summary>Что такое ASGI?</summary>


Договор: `app(scope, receive, send)` и словари-сообщения.


</details>

<details>
<summary>Чем он лучше WSGI?</summary>


Ожидание не занимает поток, есть долгие соединения и WebSocket.


</details>

<details>
<summary>Как FastAPI узнаёт, откуда брать параметр?</summary>


По имени в пути, типу и явным `Query`, `Body`, `Header`, `Depends`.


</details>

<details>
<summary>Когда читается сигнатура?</summary>


При регистрации маршрута, один раз.


</details>

<details>
<summary>Что делает Starlette, а что FastAPI?</summary>


Starlette — маршруты, запрос и ответ, middleware; FastAPI — параметры, проверка, зависимости, OpenAPI.


</details>

<details>
<summary>Как выполняется `def`-обработчик?</summary>


В пуле потоков AnyIO, чтобы не остановить цикл.


</details>

<details>
<summary>Почему middleware на чистом ASGI быстрее?</summary>


Нет лишней задачи и объектов `Request`, `Response`, поток не прерывается.


</details>

<details>
<summary>Как сервер сообщает об уходе клиента?</summary>


Сообщением `http.disconnect` в `receive`.


</details>

<details>
<summary>Что быстрее: Starlette или FastAPI?</summary>


Starlette, но разница мала рядом с базой и сетью.


</details>

<details>
<summary>Зачем нужен `lifespan`?</summary>


Подготовить ресурсы до первого запроса и закрыть после последнего.


</details>

## Чек-лист code review

- Middleware пропускает `websocket` и `lifespan`.
- Прочитанное тело возвращено.
- Свои декораторы используют `wraps`.
- Частные маршруты стоят раньше общих.
- Внутренние функции FastAPI не используются.

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Асинхронность в Django](../../../django/modules/12-async-and-tasks/overview.ru.md)
- [axum, hyper и tower](../../../rust-web/modules/01-axum-hyper-tower/overview.ru.md)

## Источники

- [ASGI specification: lifespan](https://asgi.readthedocs.io/en/latest/specs/lifespan.html)
- [Starlette: middleware](https://www.starlette.io/middleware/#pure-asgi-middleware)
