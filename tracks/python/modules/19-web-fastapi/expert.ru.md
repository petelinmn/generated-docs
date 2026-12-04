---
title: "Веб на FastAPI: экспертная теория"
lang: ru
track: python
kind: module
doc: expert
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Веб на FastAPI: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Python 3.15.2, FastAPI 0.165, Starlette 1.10, Pydantic 2.14.

## Справочник

| Источник параметра | Объявление |
|---|---|
| путь | имя в шаблоне, `Path(...)` |
| строка запроса | простой тип, `Query(...)` |
| тело JSON | модель Pydantic, `Body(...)` |
| форма, файлы | `Form(...)`, `File(...)`, `UploadFile` (нужен `python-multipart`) |
| заголовок, cookie | `Header(...)`, `Cookie(...)` |
| зависимость | `Depends(...)`, `Security(...)` |
| весь запрос | `request: Request` |

| Параметр декоратора маршрута | Назначение |
|---|---|
| `status_code` | код успешного ответа |
| `response_model`, `response_model_exclude_unset` | модель и фильтрация ответа |
| `response_class` | `JSONResponse`, `PlainTextResponse`, `HTMLResponse`, `StreamingResponse`, `FileResponse`, `RedirectResponse` |
| `tags`, `summary`, `description`, `deprecated` | OpenAPI |
| `dependencies` | зависимости без значения (например, проверка прав) |
| `responses` | дополнительные ответы в схеме |

```python
from fastapi import FastAPI
from fastapi.responses import PlainTextResponse, RedirectResponse
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/text", response_class=PlainTextResponse)
def text() -> str:
    return "plain"


@app.get("/old")
def old() -> RedirectResponse:
    return RedirectResponse("/text", status_code=308)


client = TestClient(app)
r = client.get("/text")
print(r.text, r.headers["content-type"])
r = client.get("/old", follow_redirects=False)
print(r.status_code, r.headers["location"])
```

```text
plain text/plain; charset=utf-8
308 /text
```

## Внутреннее устройство

- **ASGI**: приложение — это `async def app(scope, receive, send)`. Сервер (Uvicorn, Hypercorn, Granian) принимает соединения и вызывает приложение; FastAPI — это Starlette + слой зависимостей и валидации.
- **Разбор сигнатуры**: при регистрации маршрута FastAPI анализирует параметры обработчика и строит дерево зависимостей и модели Pydantic для входа и выхода — один раз, а не на каждый запрос.
- **def-обработчики** выполняются через `anyio.to_thread.run_sync` в пуле потоков (по умолчанию 40 потоков у anyio).
- **Кэш зависимостей**: одна и та же зависимость вычисляется один раз за запрос, даже если её требуют несколько мест (`use_cache=False` отключает):

```python
from typing import Annotated

from fastapi import Depends, FastAPI
from fastapi.testclient import TestClient

app = FastAPI()
calls = {"n": 0}


def settings() -> dict:
    calls["n"] += 1
    return {"env": "test"}


def repo(cfg: Annotated[dict, Depends(settings)]) -> str:
    return f"repo({cfg['env']})"


@app.get("/")
def handler(cfg: Annotated[dict, Depends(settings)], r: Annotated[str, Depends(repo)]) -> dict:
    return {"repo": r, "settings_calls_this_request": calls["n"]}


print(TestClient(app).get("/").json())
```

```text
{'repo': 'repo(test)', 'settings_calls_this_request': 1}
```

## Подвохи

### Порядок маршрутов

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/users/{user_id}")
def get_user(user_id: str) -> dict:
    return {"user_id": user_id}


@app.get("/users/me")              # never reached: the route above matches first
def me() -> dict:
    return {"user_id": "the current user"}


print(TestClient(app).get("/users/me").json())
```

```text
{'user_id': 'me'}
```

Маршруты проверяются по порядку объявления: `/users/me` нужно объявить раньше `/users/{user_id}`.

### Частичное обновление

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class Patch(BaseModel):
    name: str | None = None
    price: float | None = None


app = FastAPI()
item = {"name": "Pen", "price": 1.5}


@app.patch("/item")
def patch_item(patch: Patch) -> dict:
    item.update(patch.model_dump(exclude_unset=True))     # only fields the client sent
    return item


client = TestClient(app)
print(client.patch("/item", json={"price": 2.0}).json())
print(client.patch("/item", json={"name": None}).json())
```

```text
{'name': 'Pen', 'price': 2.0}
{'name': None, 'price': 2.0}
```

`exclude_unset=True` отличает «поле не прислали» от «прислали `null`».

### Блокировка цикла событий

```python
import time

from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/bad")
async def bad() -> dict:
    time.sleep(0.2)          # blocks the event loop: every other request waits
    return {"ok": True}


@app.get("/good")
def good() -> dict:
    time.sleep(0.2)          # a plain def runs in the thread pool
    return {"ok": True}


print(TestClient(app).get("/bad").json(), TestClient(app).get("/good").json())
```

```text
{'ok': True} {'ok': True}
```

Оба обработчика «работают», но `/bad` под нагрузкой останавливает весь процесс: пока выполняется `time.sleep`, цикл событий не обслуживает другие запросы. Тесты с одним запросом этого не покажут — нужен нагрузочный тест.

### Ещё

- `TestClient` без `with` не выполняет lifespan — ресурсы из `app.state` будут отсутствовать.
- Несколько воркеров Uvicorn — это несколько процессов: глобальные переменные и кэши в памяти у каждого свои.
- `BackgroundTasks` задерживает освобождение ресурсов зависимостей с `yield` до завершения задачи.
- Большие загрузки читайте потоково (`UploadFile`, `request.stream()`), а не целиком в память.

## Компромиссы и альтернативы

- **FastAPI / Django REST framework / Flask / Litestar**: FastAPI — типы и async; Django — «батарейки» (ORM, админка, авторизация); Litestar — похожий подход с большей встроенной функциональностью.
- **Валидация в Pydantic или в БД**: Pydantic проверяет форму данных, ограничения целостности (уникальность) — только БД.
- **Синхронный или асинхронный стек**: async выигрывает при множестве медленных внешних вызовов; при CPU-нагрузке и синхронных драйверах `def` проще и не медленнее.
- **REST или GraphQL/gRPC**: FastAPI — для REST/JSON; для других протоколов есть Strawberry (GraphQL) и grpcio.

## Вопросы с собеседований

<details><summary>1. Что такое FastAPI и на чём он построен?</summary>

ASGI-фреймворк для HTTP API: маршрутизация и запросы — Starlette, валидация и схемы — Pydantic. Типы параметров функций описывают и валидацию, и документацию OpenAPI.

→ [basics](basics.ru.md#первое-приложение)

</details>

<details><summary>2. Как FastAPI понимает, откуда брать параметр?</summary>

Имя из шаблона пути → параметр пути; простой тип → параметр запроса; модель Pydantic → тело запроса; `Header`, `Cookie`, `Depends` — явно.

→ [basics](basics.ru.md#параметры-пути-и-запроса)

</details>

<details><summary>3. Что вернёт FastAPI при невалидном запросе?</summary>

422 Unprocessable Content со списком ошибок `detail`: `type`, `loc`, `msg`, `input`.

→ [basics](basics.ru.md#параметры-пути-и-запроса)

</details>

<details><summary>4. Зачем `response_model` или тип возврата?</summary>

Валидация и **фильтрация** ответа: лишние поля (например, хеш пароля) не попадут в JSON; модель видна в OpenAPI.

→ [basics](basics.ru.md#модель-ответа)

</details>

<details><summary>5. Когда писать `async def`, а когда `def`?</summary>

`async def` — если внутри только неблокирующие `await`-вызовы. Блокирующий код (синхронные драйверы, `time.sleep`, тяжёлые вычисления) — в `def`: FastAPI выполнит его в пуле потоков. Блокирующий вызов в `async def` останавливает все запросы.

→ [advanced](advanced.ru.md#async-def-и-def)

</details>

<details><summary>6. Что такое зависимость в FastAPI?</summary>

Функция (или класс), результат которой FastAPI вычисляет перед обработчиком и передаёт параметром: сессия БД, текущий пользователь, пагинация. Зависимости вкладываются друг в друга и кэшируются в пределах запроса.

→ [advanced](advanced.ru.md#зависимости)

</details>

<details><summary>7. Как освободить ресурс после запроса?</summary>

Зависимость с `yield`: код после `yield` выполняется после обработчика (в `finally` — даже при ошибке).

→ [advanced](advanced.ru.md#зависимости-с-yield)

</details>

<details><summary>8. Как подменить зависимость в тестах?</summary>

`app.dependency_overrides[original] = fake` и `TestClient`; после теста — `clear()`.

→ [advanced](advanced.ru.md#тесты)

</details>

<details><summary>9. Чем lifespan лучше `@app.on_event`?</summary>

Один контекстный менеджер для запуска и остановки: ресурсы создаются и закрываются в одном месте; `on_event` устарел.

→ [advanced](advanced.ru.md#lifespan)

</details>

<details><summary>10. Подходит ли `BackgroundTasks` для тяжёлых задач?</summary>

Нет: задача выполняется в том же процессе после ответа и теряется при перезапуске. Для надёжных и долгих задач — очередь (Celery, arq, RQ).

→ [advanced](advanced.ru.md#фоновые-задачи)

</details>

<details><summary>11. Почему маршрут `/users/me` может не срабатывать?</summary>

Маршруты проверяются по порядку объявления: если раньше объявлен `/users/{user_id}`, он перехватит `me`. Конкретные пути объявляют раньше параметризованных.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>12. Как реализовать PATCH с частичным обновлением?</summary>

Все поля модели необязательные, а при обновлении — `model_dump(exclude_unset=True)`: так отличают «не прислали» от «прислали null».

→ [expert](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [14 · Asyncio](../14-asyncio/expert.ru.md)
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [FastAPI: Path Operation Configuration](https://fastapi.tiangolo.com/tutorial/path-operation-configuration/)
- [FastAPI: Custom Response](https://fastapi.tiangolo.com/advanced/custom-response/)
- [FastAPI: Sub-dependencies (using the cache)](https://fastapi.tiangolo.com/tutorial/dependencies/sub-dependencies/)
- [FastAPI: Body - Updates (partial updates)](https://fastapi.tiangolo.com/tutorial/body-updates/)
- [FastAPI: Path Parameters (order matters)](https://fastapi.tiangolo.com/tutorial/path-params/#order-matters)
- [ASGI specification](https://asgi.readthedocs.io/en/latest/specs/main.html)
- [Starlette: Thread pool](https://www.starlette.io/threadpool/)
