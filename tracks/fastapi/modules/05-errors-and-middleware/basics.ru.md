---
title: "05 · Ошибки и middleware: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Ошибки и middleware: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-dependencies/basics.ru.md), [статусы ответа](../03-pydantic-models/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Покупатель «Лавки чая» заказывает пять пачек, а на складе три. Это не поломка сервера: клиент должен узнать, что случилось и сколько осталось. Кроме того, каждому ответу нужен идентификатор запроса для поиска в логах, а веб-витрине на другом адресе — разрешение обращаться к API. К концу модуля читатель умеет:

- отвечать на ожидаемые ошибки;
- отделять бизнес-ошибки от HTTP;
- писать middleware и настраивать CORS.

## Модель: луковица

**Middleware** — слой вокруг приложения: получает запрос до обработчика и ответ после него. Слои вложены, как у луковицы.

```mermaid
flowchart LR
  C[client] --> A[middleware A] --> B[middleware B] --> H[handler]
  H --> B2[B after] --> A2[A after] --> C2[client]
```

**Обработчик исключений** (exception handler) — функция, которая получает брошенное исключение и строит из него ответ.

## Ошибки

Файл `main.py`:

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.responses import JSONResponse

app = FastAPI()
STOCK = {"sencha": 3}


class OutOfStock(Exception):
    def __init__(self, product: str, left: int):
        self.product, self.left = product, left


@app.exception_handler(OutOfStock)
def out_of_stock(request: Request, error: OutOfStock):
    return JSONResponse(
        status_code=409,
        content={"code": "out_of_stock", "product": error.product, "left": error.left},
    )


def reserve(product: str, quantity: int) -> int:
    """Business logic: knows nothing about HTTP."""
    left = STOCK.get(product, 0)
    if quantity > left:
        raise OutOfStock(product, left)
    return left - quantity


@app.get("/reserve/{product}")
def reserve_product(product: str, quantity: int = 1):
    if product not in STOCK:
        raise HTTPException(404, "no such product")
    return {"left": reserve(product, quantity)}
```

Файл `calls.py`:

```python
from fastapi.testclient import TestClient

from main import app

client = TestClient(app)
for url in ("/reserve/sencha", "/reserve/puer", "/reserve/sencha?quantity=5",
            "/reserve/sencha?quantity=two", "/nowhere"):
    response = client.get(url)
    print(response.status_code, response.json())
```

```bash
python calls.py
```

```text
200 {'left': 2}
404 {'detail': 'no such product'}
409 {'code': 'out_of_stock', 'product': 'sencha', 'left': 3}
422 {'detail': [{'type': 'int_parsing', 'loc': ['query', 'quantity'], 'msg': 'Input should be a valid integer, unable to parse string as an integer', 'input': 'two'}]}
404 {'detail': 'Not Found'}
```

Разбор по строкам вывода:

- 200: всё в порядке.
- 404 из `HTTPException`: тело `{"detail": ...}`.
- 409 из своего исключения. Функция `reserve` ничего не знает о HTTP, поэтому её можно вызвать из консольной команды или фоновой задачи.
- 422 построил сам FastAPI: проверка входа происходит до обработчика.
- 404 для неизвестного адреса: маршрута нет.

Как выбрать статус: 400 — запрос нельзя понять, 401 — неизвестно, кто это, 403 — нельзя, 404 — нет такого, 409 — противоречит текущему состоянию, 422 — данные не прошли проверку, 500 — ошибка самого сервера.

## Middleware

```python
import time

from fastapi import FastAPI, Request
from fastapi.testclient import TestClient

app = FastAPI()
log: list[str] = []


@app.middleware("http")
async def timing(request: Request, call_next):
    log.append("timing: before")
    start = time.perf_counter()
    response = await call_next(request)
    response.headers["X-Duration-Ms"] = f"{(time.perf_counter() - start) * 1000:.1f}"
    log.append("timing: after")
    return response


@app.middleware("http")
async def request_id(request: Request, call_next):
    log.append("request_id: before")
    request.state.request_id = request.headers.get("X-Request-ID", "generated-1")
    response = await call_next(request)
    response.headers["X-Request-ID"] = request.state.request_id
    log.append("request_id: after")
    return response


@app.get("/ping")
def ping(request: Request):
    log.append(f"handler {request.state.request_id}")
    return "pong"


response = TestClient(app).get("/ping", headers={"X-Request-ID": "abc"})
print(log)
print(response.headers["x-request-id"], "x-duration-ms" in response.headers)
```

```text
['request_id: before', 'timing: before', 'handler abc', 'timing: after', 'request_id: after']
abc True
```

- `call_next` передаёт запрос дальше и возвращает ответ. Код до него выполняется «на входе», после — «на выходе».
- `request_id` объявлена **позже**, поэтому стала внешним слоем: она первой встретила запрос и последней увидела ответ.
- `request.state` — место для данных текущего запроса.
- Без `await call_next` обработчик не выполнится.

## CORS

Браузер не отдаёт скрипту страницы ответ с другого адреса (**origin**: схема, хост и порт), пока сервер это не разрешит заголовками. Это и есть CORS (Cross-Origin Resource Sharing). Перед «непростым» запросом браузер шлёт **preflight** — запрос `OPTIONS` с вопросом, разрешён ли метод и заголовки.

```python
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
from fastapi.testclient import TestClient

app = FastAPI()
app.add_middleware(
    CORSMiddleware,
    allow_origins=["https://shop.example"],
    allow_methods=["GET", "POST"],
    allow_headers=["Authorization"],
)


@app.get("/products")
def products():
    return ["sencha"]


client = TestClient(app)
for origin in ("https://shop.example", "https://evil.example"):
    response = client.get("/products", headers={"Origin": origin})
    print(origin, response.status_code, response.headers.get("access-control-allow-origin"))

preflight = client.options("/products", headers={
    "Origin": "https://shop.example",
    "Access-Control-Request-Method": "POST",
    "Access-Control-Request-Headers": "Authorization",
})
print(preflight.status_code, preflight.headers["access-control-allow-methods"])
```

```text
https://shop.example 200 https://shop.example
https://evil.example 200 None
200 GET, POST
```

Чужой origin получил статус 200: сервер запрос выполнил, но заголовка разрешения нет, и браузер не отдаст ответ скрипту. Программы вроде `curl` CORS не проверяют, поэтому он не заменяет аутентификацию.

## Когда использовать

**Middleware подходит** для того, что касается всех запросов и не зависит от конкретного маршрута: логи, заголовки, идентификаторы, сжатие.

**Не подходит**, когда нужно передать значение в обработчик или проверять права только на части маршрутов — это [зависимости](../04-dependencies/basics.ru.md).

| Нужно | Middleware | Зависимость | Обработчик исключений |
|---|---|---|---|
| действие на каждый запрос | да | возможно | нет |
| значение в обработчик | через `request.state` | да | нет |
| превратить исключение в ответ | неудобно | нет | да |

## Попробуйте сами

<details>
<summary>Поменяйте местами объявления `timing` и `request_id`. Что будет в начале `log`?</summary>


`timing: before`: теперь `timing` объявлена позже и стала внешней.


</details>

<details>
<summary>Добавьте `quantity=0` к `/reserve/sencha`. Что вернётся и почему это плохо?</summary>


200 и `left: 3`: бронирование нуля пачек принято. Правило «количество от 1» задают в параметре: `Query(ge=1)`.


</details>

## Ошибки новичка

- ❌ `return {"error": ...}` со статусом 200 → ✅ статус 4xx.
- ❌ Текст внутреннего исключения в ответе → ✅ общий текст, подробности в лог.
- ❌ `HTTPException` в бизнес-логике → ✅ своё исключение.
- ❌ `allow_origins=["*"]` «чтобы заработало» → ✅ перечень адресов.

## Итоги

- Ожидаемые ошибки имеют статус и понятное тело.
- Свои исключения отделяют правила от протокола.
- Middleware — вложенные слои вокруг приложения.
- CORS разрешает браузеру читать ответы, но не защищает API.

**Дальше:** `timing` объявлена через `async def`, а обработчики — через `def`. Разница между ними влияет на то, сколько запросов сервер выдержит: [модуль 06](../06-async-and-concurrency/overview.ru.md).

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Middleware в Go](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [Handling errors](https://fastapi.tiangolo.com/tutorial/handling-errors/)
- [Middleware](https://fastapi.tiangolo.com/tutorial/middleware/)
- [CORS](https://fastapi.tiangolo.com/tutorial/cors/)
