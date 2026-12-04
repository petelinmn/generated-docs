---
title: "httpx: advanced"
lang: en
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

# httpx: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md) and the same `fake.py`. The examples were run on Python 3.15.2, httpx 0.29.

## The async client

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

`AsyncClient` mirrors the `Client` API with `await`. 20 requests of 0.1 s with a semaphore of 5 took about 0.4 s — four "waves". Without a limit it is easy to bring down someone else's server or hit API limits.

## Streaming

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

`client.stream()` does not read the whole body: `iter_bytes`, `iter_text`, `iter_lines`; in async — `aiter_bytes` and so on.

## Event hooks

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

The `request` and `response` hooks are called for every request — logging, metrics, `raise_for_status` on all responses.

## Authentication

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

A `(user, password)` tuple is Basic; your own `httpx.Auth` class handles tokens, request signing, refreshing a token on 401.

## Tests without the network

`MockTransport` (see `fake.py`) replaces the network with a function. For an ASGI application — `ASGITransport`, requests go straight into the application:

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

- One long-lived client per application (created in the lifespan), not per request.
- Explicit timeouts and `raise_for_status()`.
- Limited concurrency and retries with backoff (tenacity).
- Tests through transports or respx, without the real network.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [14 · Asyncio](../../modules/14-asyncio/advanced.en.md)

## Sources

- [HTTPX: Async Support](https://www.python-httpx.org/async/)
- [HTTPX: Event Hooks](https://www.python-httpx.org/advanced/event-hooks/)
- [HTTPX: Authentication](https://www.python-httpx.org/advanced/authentication/)
- [HTTPX: Transports](https://www.python-httpx.org/advanced/transports/)
