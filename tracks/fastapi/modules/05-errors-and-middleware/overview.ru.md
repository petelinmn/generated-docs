---
title: "05 · Ошибки и middleware"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 05-errors-and-middleware
part: 1
levels: [1, 2, 3, 4]
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Ошибки и middleware

🌐 **Русский** · [English](overview.en.md)

> Ошибки превращают в понятные ответы обработчиками исключений, а общие действия над всеми запросами выносят в middleware.

## Коротко

Модуль разбирает `HTTPException`, свои исключения, ошибки проверки, middleware и CORS.

## Ключевые идеи

- Ожидаемая ошибка — ответ со статусом 4xx и понятным телом.
- Бизнес-код бросает свои исключения, а обработчик переводит их в HTTP.
- Middleware оборачивает каждый запрос.
- Добавленная последней middleware выполняется первой.
- CORS — правило браузера, а не защита API.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Отказ в одном маршруте | `HTTPException` |
| Ошибка предметной области | своё исключение и обработчик |
| Заголовки, логи, идентификатор запроса | middleware |
| Проверка прав для части маршрутов | зависимость |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `HTTPException`, свои исключения, middleware, CORS |
| [2. Продвинутая теория](advanced.ru.md) | единый формат ошибок, порядок middleware, непредвиденные ошибки |
| [3. Экспертная теория](expert.ru.md) | чистые ASGI middleware, предел `BaseHTTPMiddleware`, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 05-errors-and-middleware level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 05-errors-and-middleware level 6` |

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Middleware в Go](../../../go-web/modules/03-middleware/overview.ru.md)
- [05 · Ошибки и проверка входа (Rust web)](../../../rust-web/modules/05-errors-and-validation/overview.ru.md)
- [12 · ASGI и устройство FastAPI (FastAPI)](../12-asgi-internals/overview.ru.md)
