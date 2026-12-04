---
title: "httpx: basics"
lang: en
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

# httpx: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were run on Python 3.15.2, httpx 0.29. So that they work without the network, the "server" is replaced with a function through `MockTransport`:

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

## First requests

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

- `params=` is the query string, `json=` a JSON body with the right header, `data=` a form, `files=` file uploads, `headers=` headers.
- `r.status_code`, `r.headers`, `r.text`, `r.content` (bytes), `r.json()`, `r.url`.
- `httpx.get(...)` exists too, but programs use a `Client`: it reuses connections and keeps shared settings (`base_url`, headers, auth).

## Errors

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

| Exception | When |
|---|---|
| `HTTPStatusError` | `raise_for_status()` on 4xx/5xx |
| `ConnectError`, `ReadError` | a network failure (`TransportError`) |
| `TimeoutException` (`ConnectTimeout`, `ReadTimeout`…) | a timeout exceeded |
| `RequestError` | the base for errors while sending |
| `HTTPError` | the common ancestor of all of the above |

## Timeouts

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

Each phase (connect, read, write, waiting for a pool connection) has 5 seconds by default. Without a timeout a "hung" server stops the program forever.

## Common mistakes

- `httpx.get` in a loop instead of one `Client`.
- Not calling `raise_for_status()` and parsing an error JSON as success.
- Expecting redirects to be followed automatically (`follow_redirects=True` is needed).
- A `Client` without `with` and without `close()` — leaked connections.

## Related materials

- [Advanced theory](advanced.en.md): async, streaming, hooks, tests

## Sources

- [HTTPX: Quickstart](https://www.python-httpx.org/quickstart/)
- [HTTPX: Clients](https://www.python-httpx.org/advanced/clients/)
- [HTTPX: Exceptions](https://www.python-httpx.org/exceptions/)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
