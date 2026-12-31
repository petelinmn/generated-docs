---
title: "05 · Ошибки и middleware: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 05 · Ошибки и middleware: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Единый формат ошибок

По умолчанию тела разные: `detail` строкой у `HTTPException`, списком у проверки, а непредвиденная ошибка даёт простой текст. Клиентам удобнее один формат, например **Problem Details** (RFC 9457).

```python
from fastapi import FastAPI, HTTPException, Request
from fastapi.exceptions import RequestValidationError
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient
from starlette.exceptions import HTTPException as StarletteHTTPException

app = FastAPI()


def problem(status: int, title: str, **extra):
    body = {"type": "about:blank", "title": title, "status": status, **extra}
    return JSONResponse(body, status_code=status, media_type="application/problem+json")


@app.exception_handler(StarletteHTTPException)
def http_error(request: Request, error: StarletteHTTPException):
    return problem(error.status_code, str(error.detail))


@app.exception_handler(RequestValidationError)
def invalid(request: Request, error: RequestValidationError):
    fields = {".".join(map(str, e["loc"])): e["msg"] for e in error.errors()}
    return problem(422, "Invalid request", errors=fields)


@app.exception_handler(Exception)
def unexpected(request: Request, error: Exception):
    return problem(500, "Internal error")


@app.get("/items/{item_id}")
def item(item_id: int):
    if item_id == 13:
        raise RuntimeError("password=secret")
    raise HTTPException(404, "no such item")


client = TestClient(app, raise_server_exceptions=False)
for url in ("/items/1", "/items/x", "/items/13", "/nowhere"):
    response = client.get(url)
    print(response.status_code, response.headers["content-type"], response.json())
```

```text
404 application/problem+json {'type': 'about:blank', 'title': 'no such item', 'status': 404}
422 application/problem+json {'type': 'about:blank', 'title': 'Invalid request', 'status': 422, 'errors': {'path.item_id': 'Input should be a valid integer, unable to parse string as an integer'}}
500 application/problem+json {'type': 'about:blank', 'title': 'Internal error', 'status': 500}
404 application/problem+json {'type': 'about:blank', 'title': 'Not Found', 'status': 404}
```

- Обработчик регистрируют на `HTTPException` из **Starlette**: тогда он ловит и 404 несуществующего маршрута.
- Обработчик `Exception` отвечает общим текстом; секрет из сообщения наружу не попал.
- `raise_server_exceptions=False` нужен тестовому клиенту: после такого обработчика Starlette всё равно пробрасывает исключение дальше, чтобы сервер его записал.

## Порядок middleware

`add_middleware` и `@app.middleware` добавляют слой **снаружи** уже добавленных. Внешними обычно делают то, что должно видеть всё: логирование. CORS ставят так, чтобы заголовки получали и ответы с ошибками, созданные внутренними слоями.

Ответ на непредвиденное исключение строится самым внешним служебным слоем (`ServerErrorMiddleware`), поэтому пользовательские middleware не добавляют заголовки к такому 500.

## Связанные материалы

- [Внедрение зависимостей](../04-dependencies/overview.ru.md)
- [Модели и ответы](../03-pydantic-models/overview.ru.md)
- [Middleware в Go](../../../go-web/modules/03-middleware/overview.ru.md)

## Источники

- [Override the default exception handlers](https://fastapi.tiangolo.com/tutorial/handling-errors/#override-the-default-exception-handlers)
- [RFC 9457: Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html)
- [Starlette: exceptions](https://starlette.dev/exceptions/)
