---
title: "Веб на FastAPI: базовая теория"
lang: ru
track: python
kind: module
doc: basics
slug: 19-web-fastapi
part: 3
tags: [fastapi,web-api,pydantic,dependency-injection,openapi,asgi]
versions: "FastAPI 0.165, Pydantic 2.14, Python 3.15"
status: draft
updated: 2026-12-04
---

# Веб на FastAPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [09 · Аннотации типов](../09-type-hints/basics.ru.md). Примеры запускались на Python 3.15.2, FastAPI 0.165, Pydantic 2.14; запросы — через `TestClient`, без сервера.

## Первое приложение

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/hello/{name}")
def hello(name: str, excited: bool = False) -> dict[str, str]:
    return {"message": f"Hello, {name}{'!' if excited else '.'}"}


client = TestClient(app)                     # calls the app in-process, no server needed
print(client.get("/hello/Ann").json())
print(client.get("/hello/Ann?excited=true").json())
```

```text
{'message': 'Hello, Ann.'}
{'message': 'Hello, Ann!'}
```

Декоратор `@app.get(path)` регистрирует обработчик для метода и пути. Возвращаемое значение сериализуется в JSON. `TestClient` вызывает приложение напрямую — так пишут тесты. В Starlette 1.10 (с ней проверялись примеры) ему нужен пакет `httpx2`: с обычным `httpx` он работает, но выдаёт `StarletteDeprecationWarning` с советом установить `httpx2`.

## Параметры пути и запроса

```python
from typing import Annotated

from fastapi import FastAPI, Path, Query
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/items/{item_id}")
def read_item(
    item_id: Annotated[int, Path(ge=1)],
    q: Annotated[str | None, Query(max_length=20)] = None,
    tags: Annotated[list[str], Query()] = [],
) -> dict:
    return {"item_id": item_id, "q": q, "tags": tags}


client = TestClient(app)
print(client.get("/items/5?q=red&tags=a&tags=b").json())
r = client.get("/items/abc")
print(r.status_code, r.json()["detail"][0]["type"], r.json()["detail"][0]["loc"])
r = client.get("/items/0")
print(r.status_code, r.json()["detail"][0]["msg"])
```

```text
{'item_id': 5, 'q': 'red', 'tags': ['a', 'b']}
422 int_parsing ['path', 'item_id']
422 Input should be greater than or equal to 1
```

- Имя из `{item_id}` в пути — параметр пути; остальные простые параметры — параметры строки запроса.
- `Annotated[int, Path(ge=1)]`, `Query(max_length=…)` добавляют ограничения; `list[str]` в запросе — повторяющийся параметр.
- Значение без умолчания — обязательно; `= None` — необязательно.
- Ошибка преобразования или ограничения — ответ **422** со списком ошибок.

## Тело запроса

```python
from fastapi import FastAPI, status
from fastapi.testclient import TestClient
from pydantic import BaseModel, Field


class ItemIn(BaseModel):
    name: str = Field(min_length=1)
    price: float = Field(gt=0)
    tags: list[str] = []


class ItemOut(BaseModel):
    id: int
    name: str
    price: float


app = FastAPI()
DB: dict[int, ItemIn] = {}


@app.post("/items", status_code=status.HTTP_201_CREATED)
def create_item(item: ItemIn) -> ItemOut:          # the return type is the response model
    item_id = len(DB) + 1
    DB[item_id] = item
    return ItemOut(id=item_id, **item.model_dump())


client = TestClient(app)
r = client.post("/items", json={"name": "Pen", "price": 1.5, "tags": ["office"]})
print(r.status_code, r.json())
r = client.post("/items", json={"name": "", "price": -1})
print(r.status_code, [(e["loc"], e["type"]) for e in r.json()["detail"]])
```

```text
201 {'id': 1, 'name': 'Pen', 'price': 1.5}
422 [(['body', 'name'], 'string_too_short'), (['body', 'price'], 'greater_than')]
```

Параметр с типом модели Pydantic читается из JSON-тела. `status_code=201` задаёт код успешного ответа, тип возврата — модель ответа.

## Модель ответа

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class UserOut(BaseModel):
    id: int
    email: str


app = FastAPI()
USERS = {1: {"id": 1, "email": "ann@example.com", "password_hash": "x9f..."}}


@app.get("/users/{user_id}", response_model=UserOut)
def get_user(user_id: int) -> dict:
    return USERS[user_id]                      # extra fields are filtered out by UserOut


print(TestClient(app).get("/users/1").json())
```

```text
{'id': 1, 'email': 'ann@example.com'}
```

Модель ответа проверяет и **фильтрует** данные: `password_hash` не попал в JSON. Тип возврата функции работает так же; `response_model=` нужен, когда функция возвращает не ту модель (словарь, объект ORM).

## Ошибки

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient

app = FastAPI()


class OutOfStock(Exception):
    def __init__(self, sku: str) -> None:
        self.sku = sku


@app.exception_handler(OutOfStock)
async def out_of_stock_handler(request: Request, exc: OutOfStock) -> JSONResponse:
    return JSONResponse(status_code=409, content={"error": "out_of_stock", "sku": exc.sku})


@app.get("/orders/{order_id}")
def get_order(order_id: int) -> dict:
    if order_id != 1:
        raise HTTPException(status_code=404, detail="Order not found")
    return {"id": 1}


@app.post("/buy/{sku}")
def buy(sku: str) -> dict:
    raise OutOfStock(sku)


client = TestClient(app)
r = client.get("/orders/7")
print(r.status_code, r.json())
r = client.post("/buy/pen-1")
print(r.status_code, r.json())
```

```text
404 {'detail': 'Order not found'}
409 {'error': 'out_of_stock', 'sku': 'pen-1'}
```

`HTTPException` — ответ с нужным кодом и `detail`. Свои исключения предметной области превращают в ответы обработчиками `@app.exception_handler`.

## OpenAPI и документация

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient
from pydantic import BaseModel


class Item(BaseModel):
    name: str
    price: float


app = FastAPI(title="Shop API", version="1.0.0")


@app.post("/items", tags=["items"], summary="Create an item")
def create_item(item: Item) -> Item:
    return item


spec = TestClient(app).get("/openapi.json").json()
print(spec["openapi"], spec["info"])
print(list(spec["paths"]), list(spec["paths"]["/items"]))
print(sorted(spec["components"]["schemas"]))
```

```text
3.1.0 {'title': 'Shop API', 'version': '1.0.0'}
['/items'] ['post']
['HTTPValidationError', 'Item', 'ValidationError']
```

Схема строится из типов автоматически. `/docs` — Swagger UI, `/redoc` — ReDoc: в них можно отправлять запросы из браузера.

## Запуск

```console
$ uv add "fastapi[standard]"
$ uv run fastapi dev main.py        # development: auto-reload, http://127.0.0.1:8000/docs
$ uv run fastapi run main.py        # production mode: no reload, listens on 0.0.0.0
$ uv run uvicorn main:app --workers 4
```

`fastapi dev` и `fastapi run` входят в `fastapi[standard]` и запускают ASGI-сервер Uvicorn. Команды запуска сервера в этом материале не выполнялись — приложения проверялись через `TestClient`.

## Частые ошибки

- Обязательный параметр забыли передать → 422, а не 500: читайте `detail`.
- Возвращать объект с секретными полями без модели ответа.
- Изменяемое состояние в глобальных переменных вместо БД — теряется при нескольких воркерах.
- `async def` с блокирующими вызовами (см. [продвинутую теорию](advanced.ru.md#async-def-и-def)).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): зависимости, lifespan, тесты
- [C#: ASP.NET Core Minimal API](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)

## Источники

- [FastAPI: First Steps](https://fastapi.tiangolo.com/tutorial/first-steps/)
- [FastAPI: Query Parameters and String Validations](https://fastapi.tiangolo.com/tutorial/query-params-str-validations/)
- [FastAPI: Request Body](https://fastapi.tiangolo.com/tutorial/body/)
- [FastAPI: Response Model](https://fastapi.tiangolo.com/tutorial/response-model/)
- [FastAPI: Handling Errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
- [FastAPI CLI](https://fastapi.tiangolo.com/fastapi-cli/)
