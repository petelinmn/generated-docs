---
title: "httpx"
lang: en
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

🌐 [Русский](overview.ru.md) · **English**

> httpx is an HTTP client for Python with sync and async APIs, a connection pool, timeouts and transports for tests.

## In short

httpx follows the familiar requests API (`get`, `post`, `json=`, `params=`) but adds `AsyncClient` for asyncio, HTTP/2 and strict default timeouts. Requests go through a `Client` that holds a connection pool and shared settings. In tests the network is replaced with `MockTransport`. Since 2026 Pydantic develops the **httpx2** fork with the same API.

## Key ideas

- `with httpx.Client(base_url=...) as client:` — one connection for many requests.
- 4xx/5xx are not exceptions; `raise_for_status()` makes them errors.
- A 5-second timeout by default, redirects off.
- `AsyncClient` + `asyncio.gather` + a semaphore — concurrent requests.
- `MockTransport` and `ASGITransport` — tests without the network.

## Minimal example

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

## When to use and when not

| Task | Choice |
|---|---|
| HTTP requests in sync and async code | httpx (or httpx2) |
| Only a simple synchronous script | requests is fine too |
| Very high load in asyncio | aiohttp |
| Retries on failures | httpx + tenacity |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | requests, responses and errors, `Client`, parameters, headers, JSON, timeouts |
| [2. Advanced theory](advanced.en.md) | the async client, concurrent requests with a limit, streaming, event hooks, authentication, tests with `MockTransport` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | runnable examples; exercise solutions are in the [exercises](exercises.en.md) |
| [6. Tests](code/tests/) | `uv run pytest` checks |

## Related materials

- [14 · Asyncio](../../modules/14-asyncio/overview.en.md)
- [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md) — tests through `TestClient`/`ASGITransport`
- Recipe: an async scraper
- Analogues: [C#: Refit — a typed HTTP client](../../../csharp/libraries/refit/overview.en.md)
- [tenacity](../tenacity/overview.en.md) — retrying requests
- [Beautiful Soup](../beautifulsoup/overview.en.md) — parsing the fetched HTML
