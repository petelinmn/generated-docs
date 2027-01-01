---
title: "12 · ASGI и устройство FastAPI: базовая теория"
lang: ru
track: fastapi
kind: module
doc: basics
slug: 12-asgi-internals
part: 3
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI и устройство FastAPI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [асинхронность](../06-async-and-concurrency/basics.ru.md), [middleware](../05-errors-and-middleware/expert.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Обработчик `def tea(tea_id: int)` почему-то получает число из адреса, а Uvicorn почему-то умеет запускать и FastAPI, и Django. Магии нет: есть договорённость о трёх аргументах. К концу модуля читатель умеет:

- объяснить, как сервер разговаривает с приложением;
- вызвать приложение без сервера.

## Модель: почтовое окошко

**ASGI** (Asynchronous Server Gateway Interface) — правила окошка между сервером и приложением. На каждый запрос сервер передаёт конверт с обратным адресом (`scope`), щель, откуда брать письма (`receive`), и щель, куда их опускать (`send`). Что происходит за окошком, сервер не знает. Поэтому серверы и фреймворки взаимозаменяемы.

```mermaid
sequenceDiagram
  participant U as Uvicorn
  participant A as application
  U->>A: app(scope, receive, send)
  A->>U: await receive()
  U-->>A: http.request, body
  A->>U: send http.response.start, 200
  A->>U: send http.response.body
```

## Подготовка

```bash
python -m pip install fastapi
```

## Приложение без фреймворка

Файл `raw.py`:

```python
import asyncio
import json


async def app(scope, receive, send):
    """A complete web application without any framework."""
    if scope["type"] != "http":
        return
    message = await receive()
    body = json.loads(message["body"] or "null")
    answer = json.dumps({"method": scope["method"], "path": scope["path"], "body": body}).encode()
    await send({"type": "http.response.start", "status": 200, "headers": [(b"content-type", b"application/json")]})
    await send({"type": "http.response.body", "body": answer})


async def main():
    """Plays the role of the server."""
    scope = {"type": "http", "method": "POST", "path": "/orders", "query_string": b"", "headers": []}

    async def receive():
        return {"type": "http.request", "body": b'{"tea": "Sencha"}', "more_body": False}

    async def send(message):
        print(message)

    await app(scope, receive, send)


if __name__ == "__main__":
    asyncio.run(main())
```

```bash
python raw.py
```

```text
{'type': 'http.response.start', 'status': 200, 'headers': [(b'content-type', b'application/json')]}
{'type': 'http.response.body', 'body': b'{"method": "POST", "path": "/orders", "body": {"tea": "Sencha"}}'}
```

Разбор:

- `scope` описывает запрос: метод, путь, строка запроса, заголовки. Все значения сети — байты.
- Тело приходит отдельно, через `receive`, и может прийти частями: тогда `more_body` равно `True`.
- Ответ — два сообщения: начало со статусом и тело. Частей тела может быть много, на этом построены [потоки](../11-websockets-and-streaming/basics.ru.md).
- Это настоящее приложение: `uvicorn raw:app` запустит его.

## FastAPI — тоже такая функция

Файл `fast.py`:

```python
import asyncio

from fastapi import FastAPI

app = FastAPI()


@app.get("/teas/{tea_id}")
def tea(tea_id: int, q: str = ""):
    return {"id": tea_id, "q": q}


async def call(path, query=b""):
    scope = {"type": "http", "method": "GET", "path": path, "query_string": query, "headers": []}

    async def receive():
        return {"type": "http.request", "body": b"", "more_body": False}

    async def send(message):
        print(message.get("status", ""), message.get("body", b"").decode())

    await app(scope, receive, send)


asyncio.run(call("/teas/7", b"q=green"))
asyncio.run(call("/teas/seven"))
```

```bash
python fast.py
```

```text
200 
 {"id":7,"q":"green"}
422 
 {"detail":[{"type":"int_parsing","loc":["path","tea_id"],"msg":"Input should be a valid integer, unable to parse string as an integer","input":"seven"}]}
```

`app` вызван теми же тремя аргументами. Разница в том, что путь `7` превратился в число, `seven` — в ответ `422`, а словарь — в JSON. Кто это делает:

| Слой | Добавляет |
|---|---|
| Uvicorn | сокеты, разбор HTTP, вызов приложения |
| Starlette | маршруты, `Request`, `Response`, middleware |
| Pydantic | проверку и преобразование |
| FastAPI | чтение сигнатур, зависимости, OpenAPI |

## Когда использовать

| Критерий | FastAPI | Starlette | Чистый ASGI |
|---|---|---|---|
| проверка данных | да | вручную | вручную |
| документация | да | нет | нет |
| кода на адрес | мало | средне | много |

## Попробуйте сами

<details>
<summary>Уберите первое `send` в `raw.py`. Что сделает настоящий сервер?</summary>


Uvicorn сочтёт ответ неверным: тело раньше начала. Клиент получит `500`, в журнале будет ошибка протокола.


</details>

<details>
<summary>Почему в `raw.py` проверяется `scope["type"]`?</summary>


Тем же вызовом приходят `lifespan` и `websocket`. У них другие сообщения.


</details>

## Ошибки новичка

- ❌ Считать, что `request.body()` уже в памяти → ✅ тело читается по частям.
- ❌ Искать магию в декораторе → ✅ он только регистрирует функцию.

## Итоги

- ASGI — договор о трёх аргументах и словарях.
- Сервер не знает о фреймворке, и наоборот.
- FastAPI складывается из понятных слоёв.

**Дальше:** как запускать всё это под нагрузкой — [модуль 13](../13-production/overview.ru.md).

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Асинхронность в Django](../../../django/modules/12-async-and-tasks/overview.ru.md)
- [axum, hyper и tower](../../../rust-web/modules/01-axum-hyper-tower/overview.ru.md)

## Источники

- [ASGI specification: HTTP](https://asgi.readthedocs.io/en/latest/specs/www.html)
- [Starlette: applications](https://www.starlette.io/applications/)
