---
title: "httpx: базовая теория"
lang: ru
track: python
kind: library
doc: basics
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# httpx: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, httpx 0.29. Чтобы они работали без сети, «сервер» заменён функцией через `MockTransport`:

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

## Первые запросы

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

- `params=` — строка запроса, `json=` — тело JSON с нужным заголовком, `data=` — форма, `files=` — загрузка файлов, `headers=` — заголовки.
- `r.status_code`, `r.headers`, `r.text`, `r.content` (байты), `r.json()`, `r.url`.
- `httpx.get(...)` тоже есть, но в программах используют `Client`: он переиспользует соединения и хранит общие настройки (`base_url`, заголовки, авторизация).

## Ошибки

```python
import httpx

from fake import transport

with httpx.Client(base_url="https://api.example.com", transport=transport) as client:
    r = client.get("/missing")
    print(r.status_code, r.is_success, r.is_client_error)
    try:
        r.raise_for_status()
    except httpx.HTTPStatusError as e:
        print(type(e).__name__, e.response.status_code, e.request.url)


def offline(request: httpx.Request) -> httpx.Response:
    raise httpx.ConnectError("connection refused", request=request)


with httpx.Client(transport=httpx.MockTransport(offline)) as client:
    try:
        client.get("https://down.example.com")
    except httpx.RequestError as e:
        print(type(e).__name__, e.request.url)
print(issubclass(httpx.HTTPStatusError, httpx.HTTPError), issubclass(httpx.ConnectError, httpx.TransportError))
```

```text
404 False True
HTTPStatusError 404 https://api.example.com/missing
ConnectError https://down.example.com
True True
```

| Исключение | Когда |
|---|---|
| `HTTPStatusError` | `raise_for_status()` при 4xx/5xx |
| `ConnectError`, `ReadError` | сетевой сбой (`TransportError`) |
| `TimeoutException` (`ConnectTimeout`, `ReadTimeout`…) | превышен тайм-аут |
| `RequestError` | база для ошибок при отправке |
| `HTTPError` | общий предок всех выше |

## Тайм-ауты

```python
import httpx

print(httpx.Client().timeout)                         # 5 seconds by default
t = httpx.Timeout(10.0, connect=3.0)
print(t)
```

```text
Timeout(timeout=5.0)
Timeout(connect=3.0, read=10.0, write=10.0, pool=10.0)
```

У каждой фазы (подключение, чтение, запись, ожидание соединения из пула) по умолчанию 5 секунд. Без тайм-аута «зависший» сервер остановит программу навсегда.

## Частые ошибки

- `httpx.get` в цикле вместо одного `Client`.
- Не вызывать `raise_for_status()` и разбирать JSON ошибки как успех.
- Ожидать автоматического перехода по редиректу (нужен `follow_redirects=True`).
- `Client` без `with` и без `close()` — утечка соединений.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): async, потоки, хуки, тесты

## Источники

- [HTTPX: Quickstart](https://www.python-httpx.org/quickstart/)
- [HTTPX: Clients](https://www.python-httpx.org/advanced/clients/)
- [HTTPX: Exceptions](https://www.python-httpx.org/exceptions/)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
