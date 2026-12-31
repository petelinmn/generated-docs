---
title: "12 · ASGI и устройство FastAPI"
lang: ru
track: fastapi
kind: module
doc: overview
slug: 12-asgi-internals
part: 3
levels: [1, 2, 3, 4]
tags: [fastapi, asgi, starlette, dependency-injection, introspection]
versions: "FastAPI 0.170, Starlette 1.11; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 12 · ASGI и устройство FastAPI

🌐 **Русский** · [English](overview.en.md)

> ASGI-приложение — функция с тремя аргументами: `scope`, `receive`, `send`. Starlette добавляет к ней маршруты и middleware, а FastAPI — разбор сигнатур, проверку и документацию.

## Коротко

Модуль вызывает приложение без сервера, строит за сотню строк мини-FastAPI и показывает, что происходит с запросом внутри настоящего.

## Ключевые идеи

- Сервер и приложение обмениваются словарями-сообщениями.
- Сигнатура читается один раз, при импорте, и превращается в план.
- На запрос план только исполняется.
- Обработчик `def` уходит в пул потоков, `async def` выполняется в цикле.
- Middleware — такая же ASGI-функция вокруг другой.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Уровень |
|---|---|
| обычный API | FastAPI |
| прокси, веб-сокеты без схем | Starlette |
| middleware без накладных расходов | чистый ASGI |
| понять странное поведение | читать сообщения ASGI |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | протокол ASGI руками: scope, receive, send |
| [2. Продвинутая теория](advanced.ru.md) | свой мини-FastAPI: сигнатура, проверка, маршруты |
| [3. Экспертная теория](expert.ru.md) | путь запроса внутри, lifespan, цена слоёв, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn fastapi 12-asgi-internals level 5` |
| 6. Тесты | пока не создан — `/learn fastapi 12-asgi-internals level 6` |

## Связанные материалы

- [Ошибки и middleware](../05-errors-and-middleware/overview.ru.md)
- [Асинхронность и конкурентность](../06-async-and-concurrency/overview.ru.md)
- [Асинхронность в Django](../../../django/modules/12-async-and-tasks/overview.ru.md)
- [axum, hyper и tower](../../../rust-web/modules/01-axum-hyper-tower/overview.ru.md)
