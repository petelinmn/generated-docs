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
updated: 2026-12-24
---

# httpx: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [06 · Exceptions](../../modules/06-exceptions-and-context-managers/basics.en.md), [09 · Type hints](../../modules/09-type-hints/basics.en.md) · **Time:** ~1.5 h

## What this library is about

The orders service from the [FastAPI module](../../modules/19-web-fastapi/basics.en.md) accepts requests. But it also calls other services itself: a payment gateway, a delivery service, an external catalogue. For such calls an HTTP client is needed: a library that builds a request, sends it over the network and parses the response. The standard `urllib` is inconvenient for this, and the popular `requests` has no `async`. `httpx` solves both problems: the same clear interface, synchronous and asynchronous modes, timeouts by default.

By the end the reader can:

- send `GET`/`POST` with parameters, JSON and headers;
- tell network errors, timeouts and responses with a 4xx/5xx code apart;
- configure a shared client: the server address, authorisation, timeouts;
- test code without a network using `MockTransport`.

## How an HTTP client works

An analogy: a courier. You give them an address and the contents of a parcel (method, path, body), they go, wait at the door and return a reply with a note of the result (a status code). The courier may fail to arrive (the network is unavailable), wait too long (a timeout) or bring back a refusal (404, 503). The client must react to these cases differently.

```mermaid
flowchart LR
    A["client.get(...)"] --> B{"Connection established?"}
    B -->|no| C["TransportError / ConnectError"]
    B -->|yes| D{"Response in time?"}
    D -->|no| E["TimeoutException"]
    D -->|yes| F["Response: code + body"]
    F -->|"raise_for_status()"| G{"Code 4xx/5xx?"}
    G -->|yes| H["HTTPStatusError"]
    G -->|no| I["r.json()"]
```

New terms:

- **HTTP client** — a program or library that sends requests to a server and receives responses.
- **Status code** — a number in the response: 2xx success, 3xx redirect, 4xx client error, 5xx server error.
- **Timeout** — the maximum wait time of one stage of a request.
- **Transport** — the layer that actually transmits the request; `MockTransport` replaces the network with a function for tests.
- **Retry** — resending a request after a temporary error.

Installation: `pip install httpx`. So that the examples work without the network, the "server" is replaced with a function through `MockTransport`. They were run on Python 3.15.2, httpx 0.29:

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

## A scenario: a client for the orders service

The external orders service sometimes answers `503` (overloaded). The client must: pass a token, limit waiting, treat `404` as a normal outcome ("no such order"), repeat the request on `5xx` and give up after a given number of attempts. For the demonstration the "server" is a function whose first two calls return `503`.

```python
import httpx

calls = {"n": 0}


def fake_api(request: httpx.Request) -> httpx.Response:
    calls["n"] += 1
    if request.url.path == "/orders/1":
        if calls["n"] < 3:                       # first two calls fail, like a flaky server
            return httpx.Response(503, json={"error": "busy"})
        return httpx.Response(200, json={"id": 1, "status": "paid"})
    if request.url.path == "/orders/2":
        return httpx.Response(404, json={"error": "not found"})
    return httpx.Response(500)


class ShopClient:
    def __init__(self, transport: httpx.BaseTransport, token: str) -> None:
        self._client = httpx.Client(
            base_url="https://shop.example.com",
            headers={"Authorization": f"Bearer {token}"},
            timeout=httpx.Timeout(10.0, connect=3.0),
            transport=transport,
        )

    def get_order(self, order_id: int, attempts: int = 3) -> dict | None:
        for attempt in range(1, attempts + 1):
            try:
                r = self._client.get(f"/orders/{order_id}")
                r.raise_for_status()
                return r.json()
            except httpx.HTTPStatusError as e:
                code = e.response.status_code
                if code == 404:
                    return None                  # a normal "no such order" outcome
                if code < 500 or attempt == attempts:
                    raise
                print(f"attempt {attempt}: server said {code}, retrying")
            except httpx.TransportError:
                if attempt == attempts:
                    raise
        return None

    def close(self) -> None:
        self._client.close()


shop = ShopClient(httpx.MockTransport(fake_api), token="t0ken")
print(shop.get_order(1))
print(shop.get_order(2))
calls["n"] = 0
try:
    shop.get_order(1, attempts=2)
except httpx.HTTPStatusError as e:
    print("gave up:", e.response.status_code)
shop.close()
```

```text
attempt 1: server said 503, retrying
attempt 2: server said 503, retrying
{'id': 1, 'status': 'paid'}
None
attempt 1: server said 503, retrying
gave up: 503
```

### Walkthrough

- The first attempt got `503`, the second too, the third `200`: the client printed two retry messages and returned the order dictionary. The calling code did not learn about the failures.
- Order `2` is a `404`: the `HTTPStatusError` exception is caught, the method returned `None`. "No such order" is a regular result, not an accident.
- In the second call with `attempts=2` the server again answers `503` twice: after the last attempt the exception is propagated (`raise`), and `gave up: 503` is seen outside. Retries without a limit would turn a failure into infinite waiting.
- `4xx` errors other than `404` are not retried (`code < 500`): a request rejected as invalid gives the same result when repeated.
- Common settings (address, token, timeout) are set once in the `Client` constructor: the calling code needs only `get_order(1)`.
- In real code a growing pause is added between attempts; a ready solution is the [tenacity](../tenacity/overview.en.md) library.

## Why a `Client` rather than `httpx.get`

The function `httpx.get(url)` creates a connection, makes one request and closes it. For a one-off script this is enough. But for a service that makes hundreds of requests, each new connection costs time: the TCP and TLS handshake takes longer than the request itself. A `Client` keeps a connection pool and reuses connections, and also stores shared settings: the base address, headers, authorisation, timeouts and cookies. So the rule is simple: one `Client` for the lifetime of the program or of the handling, closed through `with` or `close()`.

The second question is what to count as an error. By default `httpx` does **not** raise an exception for a `404` or `503` response: this is a correct HTTP response, and the code must decide what to do with it. The `raise_for_status()` method turns 4xx/5xx into `HTTPStatusError` when needed. Network failures and timeouts arrive as exceptions at once, because there is no response at all. The two branches (`HTTPStatusError` and `TransportError`) in the scenario reflect this difference.

The third question is redirects. The client does not follow them automatically (unlike `requests`): a `301` response arrives as is until `follow_redirects=True` is given. This protects against unexpected jumps to other addresses but requires switching the flag on when it is needed.

## Timeouts, retries and idempotency

A timeout is always needed: without it a hung server stops the calling thread forever. In `httpx` by default each stage (connection, read, write, waiting for a free connection from the pool) is given 5 seconds; the values are changed through `httpx.Timeout`, as in the scenario. For fast internal services the timeout is reduced, for heavy reports increased, but never switched off.

Not every request can be repeated. `GET`, `PUT` and `DELETE` are idempotent by definition: a repeat gives the same state, and the client can safely send them again. `POST` creates a new resource, and a repeat after a timeout risks creating a duplicate: the server may have processed the first request while the response was lost. So for `POST` with retries an idempotency key is used (a header by which the server recognises a repeat), or only connection errors are retried, when the request certainly did not arrive.

Finally, the response of an external service is untrusted data. Validate the response structure with the same Pydantic models ([the pydantic library](../pydantic/overview.en.md)) instead of accessing dictionary keys blindly: then a format change on the service side leads to a clear validation error rather than a `KeyError` deep in the program.

## When to use what

| Task | Tool | Why |
|---|---|---|
| a service calls other services | `httpx.Client` | a connection pool, timeouts, shared settings |
| many parallel requests | `httpx.AsyncClient` ([module 14](../../modules/14-asyncio/basics.en.md)) | network waiting does not block the rest |
| a one-off request in a script | `httpx.get` | simpler, no setup |
| the code is already written on `requests`, no async needed | `requests` | nothing to change |
| downloading pages and parsing HTML | httpx + [BeautifulSoup](../beautifulsoup/overview.en.md) | the client fetches, the parser parses |
| an unstable server | httpx + retries ([tenacity](../tenacity/overview.en.md)) | temporary errors do not break the work |
| tests without a network | `MockTransport` | fast and deterministic |

Comparison: in .NET the analogue is `HttpClient` with `IHttpClientFactory` ([ASP.NET Core](../../../aspnet-core/overview.en.md)); both there and here the client is created once and reused, and retries are moved into a separate layer.

## Try it yourself

1. Request `/old` through a client with a `MockTransport` that answers `301` with the header `location: /new`. What code arrives? What changes with `follow_redirects=True`?
2. Close the client and make a request. What happens?
3. Call `r.json()` on a response with plain text. Which exception?
4. Why does `404` in the scenario return `None` while `503` is propagated?

<details>
<summary>Answers</summary>

1. `301` and the header `location: /new` arrive. With `follow_redirects=True` the client goes to `/new`, returns `200` with the body `new page`, and `r.history` has one element.
2. `RuntimeError: Cannot send a request, as the client has been closed.`
3. `JSONDecodeError`: the body is not JSON; a response should be checked before parsing.
4. `404` means "no such resource" — an answer to the client's question and a regular result. `503` is a failure that the calling code must see when retries are over: hiding it would pass off an error as an empty result.

</details>

## Common mistakes

- `httpx.get` in a loop instead of one `Client`.
- Not calling `raise_for_status()` and parsing an error JSON as success.
- Expecting redirects to be followed automatically (`follow_redirects=True` is needed).
- A `Client` without `with` and without `close()` — leaked connections.

## Summary

- `httpx` is an HTTP client with synchronous and asynchronous interfaces; `params=`, `json=`, `headers=` build the request.
- One `Client` per program: a connection pool and shared settings (address, token, timeouts).
- 4xx/5xx codes are not exceptions until `raise_for_status()` is called; network failures and timeouts are exceptions at once.
- Redirects must be enabled explicitly, the default timeout is 5 seconds.
- `MockTransport` lets you test code without a network.

**Next:** the [advanced level](advanced.en.md) shows `AsyncClient`, streaming downloads and hooks, and the [tenacity](../tenacity/overview.en.md) library moves retries out of the client code.

## Related materials

- [Advanced theory](advanced.en.md): async, streaming, hooks, tests

## Sources

- [HTTPX: Quickstart](https://www.python-httpx.org/quickstart/)
- [HTTPX: Clients](https://www.python-httpx.org/advanced/clients/)
- [HTTPX: Exceptions](https://www.python-httpx.org/exceptions/)
- [HTTPX: Timeouts](https://www.python-httpx.org/advanced/timeouts/)
