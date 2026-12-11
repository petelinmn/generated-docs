---
title: "httpx"
lang: ru
track: python
kind: library
doc: overview
slug: httpx
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-11
---

# httpx

🌐 **Русский** · [English](overview.en.md)

> httpx — HTTP-клиент для Python с синхронным и асинхронным API, пулом соединений, тайм-аутами и транспортами для тестов.

## Коротко

httpx повторяет привычный API requests (`get`, `post`, `json=`, `params=`), но добавляет `AsyncClient` для asyncio, HTTP/2 и строгие тайм-ауты по умолчанию. Запросы делают через `Client`, который держит пул соединений и общие настройки. Для тестов сеть подменяют `MockTransport`. С 2026 года Pydantic развивает форк **httpx2** с тем же API.

## Ключевые идеи

- `with httpx.Client(base_url=...) as client:` — одно соединение на много запросов.
- 4xx/5xx — не исключения; `raise_for_status()` делает их ошибками.
- Тайм-аут 5 секунд по умолчанию, перенаправления выключены.
- `AsyncClient` + `asyncio.gather` + семафор — параллельные запросы.
- `MockTransport` и `ASGITransport` — тесты без сети.

## Минимальный пример

`fake.py`:

```python
import json

import httpx


def fake_api(request: httpx.Request) -> httpx.Response:
    """A stand-in for a real server: the examples run without the network."""
    if request.url.path == "/users/1":
        return httpx.Response(200, json={"id": 1, "name": "Ann"})
    if request.url.path == "/search":
        return httpx.Response(200, json={"q": request.url.params.get("q"), "page": request.url.params.get("page")})
    if request.url.path == "/echo":
        return httpx.Response(201, json={"got": json.loads(request.content), "auth": request.headers.get("authorization")})
    return httpx.Response(404, json={"error": "not found"})


transport = httpx.MockTransport(fake_api)
```

```python
import httpx

from fake import transport

with httpx.Client(base_url="https://api.example.com", transport=transport) as client:
    r = client.get("/users/1")
    print(r.status_code, r.headers["content-type"], r.json())
    r = client.get("/search", params={"q": "python", "page": 2})
    print(r.url, r.json())
    r = client.post("/echo", json={"title": "hi"}, headers={"Authorization": "Bearer t0ken"})
    print(r.status_code, r.json())
```

```text
200 application/json {'id': 1, 'name': 'Ann'}
https://api.example.com/search?q=python&page=2 {'q': 'python', 'page': '2'}
201 {'got': {'title': 'hi'}, 'auth': 'Bearer t0ken'}
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| HTTP-запросы в синхронном и асинхронном коде | httpx (или httpx2) |
| Только синхронный простой скрипт | requests тоже подходит |
| Очень высокая нагрузка в asyncio | aiohttp |
| Повторы при сбоях | httpx + tenacity |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запросы, ответы и ошибки, `Client`, параметры, заголовки, JSON, тайм-ауты |
| [2. Продвинутая теория](advanced.ru.md) | асинхронный клиент, параллельные запросы с ограничением, потоковая загрузка, хуки событий, аутентификация, тесты с `MockTransport` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [14 · Asyncio](../../modules/14-asyncio/overview.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md) — тесты через `TestClient`/`ASGITransport`
- Рецепт: асинхронный парсер
- Аналоги: [C#: Refit — типизированный HTTP-клиент](../../../csharp/libraries/refit/overview.ru.md)
- [tenacity](../tenacity/overview.ru.md) — повторы запросов
- [Beautiful Soup](../beautifulsoup/overview.ru.md) — разбор загруженного HTML
