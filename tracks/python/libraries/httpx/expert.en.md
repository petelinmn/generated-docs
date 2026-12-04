---
title: "httpx: expert"
lang: en
track: python
kind: library
doc: expert
slug: httpx
part: 2
tags: [httpx,http-client,async-await,testing]
versions: "httpx 0.29, httpx2 2.18, Python 3.15"
status: draft
updated: 2026-12-04
---

# httpx: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The examples were run on Python 3.15.2, httpx 0.29, httpx2 2.18.

## Reference

| `Client` parameter | Default | Purpose |
|---|---|---|
| `base_url` | — | a prefix for relative paths |
| `headers`, `params`, `cookies` | — | shared by all requests |
| `auth` | — | `(user, pass)` or `httpx.Auth` |
| `timeout` | `Timeout(5.0)` | phase timeouts |
| `limits` | `max_connections=100`, `max_keepalive_connections=20` | the pool |
| `follow_redirects` | `False` | following 3xx |
| `http2` | `False` | needs the `httpx[http2]` extra |
| `verify`, `cert` | TLS verification on | certificates |
| `transport` | network | `MockTransport`, `ASGITransport`, `WSGITransport`, `HTTPTransport(retries=…)` |
| `event_hooks` | — | `request`/`response` |

```python
import httpx

limits = httpx.Limits(max_connections=50, max_keepalive_connections=10)
print(limits)
print(httpx.Client().follow_redirects)
```

```text
Limits(max_connections=50, max_keepalive_connections=10, keepalive_expiry=5.0)
False
```

## Internals

- The network layer is the httpcore library: a connection pool, keep-alive, HTTP/1.1 and HTTP/2; async code runs through anyio (asyncio or trio).
- The **transport** is the only place where I/O happens; everything else (headers, cookies, auth, redirects) sits above it. That is why replacing the transport gives full-fledged tests.
- `HTTPTransport(retries=n)` retries only failed **connections**, not 5xx responses.

## httpx2

```python
import httpx
import httpx2

print(httpx2.Client is httpx.Client, issubclass(httpx2.HTTPStatusError, httpx.HTTPError))
with httpx2.Client(transport=httpx2.MockTransport(lambda r: httpx2.Response(200, json={"ok": 1}))) as c:
    print(c.get("https://x").json())
```

```text
False False
{'ok': 1}
```

In 2026 Pydantic took over a fork of httpx 0.28.1 named **httpx2**: the public API is the same, the import is `import httpx2` (or `import httpx2 as httpx`). Differences: Python 3.11+, TLS verification against the OS certificate store (`truststore`), built-in SSE and WebSocket. The packages can be installed side by side, but their classes are **distinct**: `except httpx.HTTPError` does not catch an httpx2 error. Starlette 1.10 recommends httpx2 for `TestClient` ([19 · FastAPI](../../modules/19-web-fastapi/basics.en.md)).

## Gotchas

- **Redirects**: `r.status_code == 301` and an empty body — turn on `follow_redirects=True`.
- **A client per request** in a web service — new TLS handshakes on every call; keep one client.
- **`timeout=None`** — a request can hang forever.
- **Mixing httpx and httpx2** — distinct exception and client classes.
- **Reading the body after `stream`** without `read()` — `ResponseNotRead`.

## Trade-offs and alternatives

- **requests**: stable and ubiquitous, but synchronous only.
- **aiohttp**: faster under heavy async load, its own API, includes a server.
- **httpx2**: the continuation of httpx by Pydantic; a sensible choice for new projects on Python 3.11+.
- **urllib.request**: no dependencies, but inconvenient.

## Interview questions

<details><summary>1. How does httpx differ from requests?</summary>

The same API style, plus the async `AsyncClient`, HTTP/2 (the `http2` extra), strict default timeouts, transports for tests (`MockTransport`, `ASGITransport`). Redirects are not followed by default.

→ [basics](basics.en.md#first-requests)

</details>

<details><summary>2. Why `Client` rather than `httpx.get`?</summary>

A client reuses connections (a pool, keep-alive) and keeps the shared `base_url`, headers, auth, timeouts. Top-level functions create a connection per call.

→ [basics](basics.en.md#first-requests)

</details>

<details><summary>3. What is the default timeout?</summary>

5 seconds for each phase (connect, read, write, pool). `timeout=None` disables it — almost never needed.

→ [basics](basics.en.md#timeouts)

</details>

<details><summary>4. Does httpx raise an exception on 404?</summary>

No: the response is returned; `raise_for_status()` turns it into an error → `HTTPStatusError`. Network failures are `RequestError` (`ConnectError`, `TimeoutException`).

→ [basics](basics.en.md#errors)

</details>

<details><summary>5. How do you limit the number of concurrent requests?</summary>

An `asyncio.Semaphore` around the request and/or `httpx.Limits(max_connections=...)` on the client.

→ [advanced](advanced.en.md#the-async-client)

</details>

<details><summary>6. How do you download a large file without loading it into memory?</summary>

`client.stream(...)` and `iter_bytes()` — the body is read in chunks.

→ [advanced](advanced.en.md#streaming)

</details>

<details><summary>7. How do you test code with httpx without the network?</summary>

`httpx.MockTransport(handler)` replaces the network with a function; for ASGI applications — `ASGITransport`. There are also the respx and pytest-httpx libraries.

→ [advanced](advanced.en.md#tests-without-the-network)

</details>

<details><summary>8. What is httpx2?</summary>

A fork of httpx 0.28.1 run by Pydantic with the same public API, the `httpx2` import and Python 3.11+; the classes of the two packages are distinct, so `except httpx.HTTPError` does not catch httpx2 errors.

→ [expert](expert.en.md#httpx2)

</details>

<details><summary>9. Does httpx follow redirects?</summary>

Not by default (`follow_redirects=False`), unlike requests; it is turned on with a client or request parameter.

→ [expert](expert.en.md#reference)

</details>

<details><summary>10. How do you build your own auth scheme?</summary>

A subclass of `httpx.Auth` with an `auth_flow` generator that modifies the request and can retry it after the response (for example, refresh a token on 401).

→ [advanced](advanced.en.md#authentication)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- Recipe: an async scraper

## Sources

- [HTTPX: Resource Limits](https://www.python-httpx.org/advanced/resource-limits/)
- [HTTPX: Transports](https://www.python-httpx.org/advanced/transports/)
- [HTTPX: Requests compatibility](https://www.python-httpx.org/compatibility/)
- [HTTPX2: Migration](https://pydantic.dev/docs/httpx2/get-started/migration/)
