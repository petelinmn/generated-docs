---
title: "httpx: продвинутая теория"
lang: ru
track: python
kind: library
doc: advanced
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# httpx: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md) и тот же `fake.py`. Примеры запускались на Python 3.15.2, httpx 0.29.

## Асинхронный клиент

```python
import asyncio

import httpx


async def handler(request: httpx.Request) -> httpx.Response:
    await asyncio.sleep(0.1)                           # a slow server
    return httpx.Response(200, json={"n": int(request.url.path.strip("/"))})


async def main() -> None:
    limit = asyncio.Semaphore(5)                       # at most 5 requests at a time
    async with httpx.AsyncClient(transport=httpx.MockTransport(handler), base_url="https://api") as client:

        async def fetch(n: int) -> int:
            async with limit:
                return (await client.get(f"/{n}")).json()["n"]

        loop = asyncio.get_running_loop()
        start = loop.time()
        results = await asyncio.gather(*(fetch(n) for n in range(20)))
        print(sum(results), "4 waves of 0.1s:", 0.35 < loop.time() - start < 0.8)


asyncio.run(main())
```

```text
190 4 waves of 0.1s: True
```

`AsyncClient` повторяет API `Client` с `await`. 20 запросов по 0,1 с с семафором на 5 заняли около 0,4 с — четыре «волны». Без ограничения легко положить чужой сервер или упереться в лимиты API.

## Потоковая загрузка

```python
import httpx


def big_file(request: httpx.Request) -> httpx.Response:
    return httpx.Response(200, content=b"x" * 1_000_000)


with httpx.Client(transport=httpx.MockTransport(big_file)) as client:
    size = chunks = 0
    with client.stream("GET", "https://files/big.bin") as r:       # the body is not read into memory
        for chunk in r.iter_bytes(chunk_size=64 * 1024):
            size += len(chunk)
            chunks += 1
    print(size, chunks)
```

```text
1000000 16
```

`client.stream()` не читает тело целиком: `iter_bytes`, `iter_text`, `iter_lines`; в async — `aiter_bytes` и т. д.

## Хуки событий

```python
import httpx

from fake import transport


def log_request(request: httpx.Request) -> None:
    print("->", request.method, request.url.path)


def log_response(response: httpx.Response) -> None:
    print("<-", response.status_code, response.request.url.path)


with httpx.Client(base_url="https://api.example.com", transport=transport,
                  event_hooks={"request": [log_request], "response": [log_response]}) as client:
    client.get("/users/1")
```

```text
-> GET /users/1
<- 200 /users/1
```

Хуки `request` и `response` вызываются для каждого запроса — логирование, метрики, `raise_for_status` во всех ответах.

## Аутентификация

```python
import httpx

from fake import transport


class TokenAuth(httpx.Auth):
    def __init__(self, token: str) -> None:
        self.token = token

    def auth_flow(self, request: httpx.Request):
        request.headers["Authorization"] = f"Bearer {self.token}"
        yield request


with httpx.Client(base_url="https://api.example.com", transport=transport, auth=TokenAuth("abc")) as client:
    print(client.post("/echo", json={}).json()["auth"])
with httpx.Client(base_url="https://api.example.com", transport=transport, auth=("ann", "pw")) as client:
    print(client.post("/echo", json={}).json()["auth"])
```

```text
Bearer abc
Basic YW5uOnB3
```

Кортеж `(user, password)` — Basic; свой класс `httpx.Auth` — токены, подпись запросов, обновление токена при 401.

## Тесты без сети

`MockTransport` (см. `fake.py`) подменяет сеть функцией. Для ASGI-приложения — `ASGITransport`, запросы идут прямо в приложение:

```python
import asyncio

import httpx
from fastapi import FastAPI

app = FastAPI()


@app.get("/ping")
def ping() -> dict:
    return {"pong": True}


async def main() -> None:
    async with httpx.AsyncClient(transport=httpx.ASGITransport(app=app), base_url="http://test") as client:
        print((await client.get("/ping")).json())


asyncio.run(main())
```

```text
{'pong': True}
```

## Best practices

- Один долгоживущий клиент на приложение (создаётся в lifespan), а не на запрос.
- Явные тайм-ауты и `raise_for_status()`.
- Ограничение параллелизма и повторы с backoff (tenacity).
- Тесты — через транспорты или respx, без реальной сети.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [14 · Asyncio](../../modules/14-asyncio/advanced.ru.md)

## Источники

- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: Event Hooks](https://www.python-httpx.org/advanced/event-hooks/)
- [HTTPX: Authentication](https://www.python-httpx.org/advanced/authentication/)
- [HTTPX: Transports](https://www.python-httpx.org/advanced/transports/)
