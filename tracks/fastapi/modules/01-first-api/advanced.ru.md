---
title: "01 · Первое API: продвинутая теория"
lang: ru
track: fastapi
kind: module
doc: advanced
slug: 01-first-api
part: 1
tags: [fastapi, routing, openapi, uvicorn, http]
versions: "FastAPI 0.170; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Первое API: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Порядок маршрутов

Маршруты проверяются в порядке объявления, выигрывает первый подходящий. Постоянный путь объявляют раньше пути с параметром.

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/users/{user_id}")
def by_id(user_id: str):
    return f"user {user_id}"


@app.get("/users/me")
def me():
    return "current user"  # never reached


client = TestClient(app)
print(client.get("/users/me").json())
```

```text
user me
```

## Метаданные операции

Всё, что помогает читать документацию, задаётся в декораторе и докстринге. Маршруты для служебных целей убирают из схемы.

```python
from enum import Enum

from fastapi import FastAPI

app = FastAPI()


class Tag(str, Enum):
    catalog = "catalog"


@app.get("/products", tags=[Tag.catalog], summary="List products", response_description="All products")
def list_products():
    """Return every product in the catalog."""
    return []


@app.get("/old", deprecated=True)
def old():
    return []


@app.get("/health", include_in_schema=False)
def health():
    return {"ok": True}


paths = app.openapi()["paths"]
print(sorted(paths))
operation = paths["/products"]["get"]
for key in ["tags", "summary", "description", "operationId"]:
    print(f"{key}: {operation[key]}")
print("deprecated:", paths["/old"]["get"]["deprecated"])
```

```text
['/old', '/products']
tags: ['catalog']
summary: List products
description: Return every product in the catalog.
operationId: list_products_products_get
deprecated: True
```

- Докстринг становится `description`.
- `operationId` строится из имени функции, пути и метода; генераторы клиентов делают из него имя метода.
- `include_in_schema=False` скрывает маршрут из документации, но он продолжает работать — это не защита.

## HEAD, OPTIONS и слеш на конце

На `HEAD` отвечает обработчик `GET`, если отдельного нет. Когда заголовки можно получить дешевле, чем строить тело, объявляют свой обработчик `app.head`.

```python
from fastapi import FastAPI, Response
from fastapi.testclient import TestClient

app = FastAPI()


@app.get("/ping")
def ping():
    return "pong"


@app.head("/report")
def report_size():
    return Response(headers={"x-handler": "head"})


@app.get("/report")
def report():
    return Response("big report", headers={"x-handler": "get"})


@app.delete("/report", status_code=204)
def delete_report():
    return Response(status_code=204)


client = TestClient(app)
for method, url in [("HEAD", "/ping"), ("HEAD", "/report"), ("GET", "/report"), ("OPTIONS", "/ping"), ("DELETE", "/report")]:
    response = client.request(method, url)
    print(method, url, response.status_code, response.headers.get("x-handler") or response.headers.get("allow") or "")
response = client.get("/ping/", follow_redirects=False)
print("/ping/", response.status_code, response.headers.get("location"))
```

```text
HEAD /ping 200 
HEAD /report 200 head
GET /report 200 get
OPTIONS /ping 405 GET, HEAD
DELETE /report 204 
/ping/ 307 http://testserver/ping
```

- `HEAD /ping` обслужен `GET`-обработчиком; у `/report` сработал явный `HEAD`.
- `OPTIONS` без настройки CORS — 405, в `Allow` перечислены `GET` и `HEAD`.
- Путь со слешем на конце перенаправляется кодом 307, который сохраняет метод и тело. Клиент, не следующий перенаправлениям, получит не тот ответ, который ждёт. Отключается параметром `redirect_slashes=False`.
- Ответ 204 не имеет тела, поэтому возвращают `Response` без содержимого.

## Отключение документации

Публичному API не всегда нужна открытая схема.

```python
from fastapi import FastAPI
from fastapi.testclient import TestClient

app = FastAPI(docs_url=None, redoc_url=None, openapi_url=None)


@app.get("/ping")
def ping():
    return "pong"


client = TestClient(app)
for url in ["/ping", "/docs", "/openapi.json"]:
    print(url, client.get(url).status_code)
```

```text
/ping 200
/docs 404
/openapi.json 404
```

Это уменьшает видимую поверхность, но не заменяет аутентификацию.

## Запуск не для разработки

| Параметр Uvicorn | Смысл |
|---|---|
| `--host 0.0.0.0` | принимать соединения снаружи машины или контейнера; по умолчанию только `127.0.0.1` |
| `--port` | порт, по умолчанию 8000 |
| `--workers N` | несколько процессов; у каждого своя память |
| `--proxy-headers` | доверять `X-Forwarded-*` от указанных прокси |
| `--log-level` | подробность журнала |

Из-за нескольких процессов данные в переменных модуля (как `PRODUCTS`) у каждого свои: состояние хранят в базе или кэше.

## Типичные ошибки

- Изменяемое состояние в глобальной переменной в многопроцессном запуске.
- Глагол в пути (`/getProducts`) вместо ресурса и метода.
- Проблема «на сервере не открывается»: приложение слушает только `127.0.0.1` внутри контейнера.

## Связанные материалы

- [Веб-API на Python (FastAPI)](../../../python/modules/19-web-fastapi/overview.ru.md)
- [Pydantic](../../../python/libraries/pydantic/overview.ru.md)
- [Трек Django](../../../django/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)

## Источники

- [Path Operation Configuration](https://fastapi.tiangolo.com/tutorial/path-operation-configuration/)
- [Metadata and Docs URLs](https://fastapi.tiangolo.com/tutorial/metadata/)
- [Uvicorn settings](https://www.uvicorn.org/settings/)
