---
title: "Упражнения: 05 · Ошибки и middleware"
lang: ru
track: fastapi
kind: module
doc: exercises
slug: 05-errors-and-middleware
part: 1
tags: [fastapi, error-handling, middleware, cors, problem-details]
versions: "FastAPI 0.170; Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-30
---

# Упражнения: 05 · Ошибки и middleware

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Иерархия ошибок

**Задача:** один обработчик для семейства бизнес-ошибок с разными статусами.

<details>
<summary>Подсказка</summary>


Общий базовый класс с атрибутом `status`.


</details>

<details>
<summary>Решение</summary>


```python
from fastapi import FastAPI, Request
from fastapi.responses import JSONResponse
from fastapi.testclient import TestClient

app = FastAPI()


class DomainError(Exception):
    status = 400


class NotFound(DomainError):
    status = 404


class Conflict(DomainError):
    status = 409


@app.exception_handler(DomainError)
def domain_error(request: Request, error: DomainError):
    return JSONResponse({"error": type(error).__name__, "message": str(error)}, error.status)


@app.get("/orders/{pk}")
def order(pk: int):
    if pk == 1:
        raise Conflict("already paid")
    raise NotFound(f"order {pk}")


client = TestClient(app)
for pk in (1, 2):
    response = client.get(f"/orders/{pk}")
    print(response.status_code, response.json())
```

```text
409 {'error': 'Conflict', 'message': 'already paid'}
404 {'error': 'NotFound', 'message': 'order 2'}
```


</details>

## 2. Лимит тела

**Задача:** отклонять большие тела кодом 413.

<details>
<summary>Подсказка</summary>


Проверьте `content-length` и верните ответ, не вызывая `call_next`.


</details>

<details>
<summary>Решение</summary>


```python
from fastapi import FastAPI, Request
from fastapi.responses import PlainTextResponse
from fastapi.testclient import TestClient

app = FastAPI()


@app.middleware("http")
async def limit_body(request: Request, call_next):
    if int(request.headers.get("content-length", 0)) > 100:
        return PlainTextResponse("too large", status_code=413)
    return await call_next(request)


@app.post("/notes")
def notes(note: dict):
    return note


client = TestClient(app)
print(client.post("/notes", json={"t": "ok"}).status_code)
print(client.post("/notes", json={"t": "x" * 200}).status_code)
```

```text
200
413
```

Это защита от случайных больших запросов; от намеренных — лимит на прокси.


</details>

## 3. Идентификатор в логах

**Задача:** добавьте идентификатор запроса во все записи логов.

<details>
<summary>Подсказка</summary>


`contextvars.ContextVar` и фильтр логирования.


</details>

<details>
<summary>Решение</summary>


```python
current = ContextVar("request_id", default="-")


class RequestIdFilter(logging.Filter):
    def filter(self, record):
        record.request_id = current.get()
        return True
```

Middleware перед `call_next` выполняет `current.set(...)`: значение, заданное выше по цепочке, видно обработчику.


</details>
