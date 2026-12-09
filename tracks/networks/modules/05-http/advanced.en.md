---
title: "HTTP: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 05-http
part: 2
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Persistent connections (keep-alive)

Every new TCP connection costs a handshake ([TCP and UDP](../03-tcp-and-udp/overview.en.md)). HTTP/1.0 closed the connection after the response by default; HTTP/1.1 keeps it open and lets many requests flow through it. A loopback server counts from which client ports requests arrived:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


def make(version):
    peers = set()

    class H(BaseHTTPRequestHandler):
        protocol_version = version

        def do_GET(self):
            peers.add(self.client_address[1])
            body = b"hello"
            self.send_response(200)
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            if self.command == "GET":
                self.wfile.write(body)

        do_HEAD = do_GET

        def log_message(self, *a):
            pass

    s = ThreadingHTTPServer(("127.0.0.1", 0), H)
    threading.Thread(target=s.serve_forever, daemon=True).start()
    return s, peers


for version in ("HTTP/1.0", "HTTP/1.1"):
    s, peers = make(version)
    c = http.client.HTTPConnection("127.0.0.1", s.server_address[1])
    for _ in range(3):
        c.request("GET", "/")
        c.getresponse().read()
    print(version, "TCP connections for 3 requests:", len(peers))
    c.request("HEAD", "/")
    r = c.getresponse()
    print("HEAD", r.status, r.getheader("content-LENGTH"), r.read())
    c.close()
    s.shutdown()
```

```text
HTTP/1.0 TCP connections for 3 requests: 3
HEAD 200 5 b''
HTTP/1.1 TCP connections for 3 requests: 1
HEAD 200 5 b''
```

Three requests to an HTTP/1.0 server needed three connections, to HTTP/1.1 one. The response to `HEAD` contains `Content-Length: 5` but no body: the headers describe what `GET` would have returned.

## How to find the end of the body

The client must work out where the response ends when the connection stays open. There are three ways: `Content-Length` (the length is known in advance), **chunked** (`Transfer-Encoding: chunked`, when the length is not known in advance) and closing the connection. A chunked body consists of pieces: the size in hexadecimal, `\r\n`, the data, `\r\n`; a zero size ends the body.

```python
def parse_chunked(raw: bytes) -> bytes:
    body, pos = b"", 0
    while True:
        eol = raw.index(b"\r\n", pos)
        size = int(raw[pos:eol], 16)
        pos = eol + 2
        if size == 0:
            return body
        body += raw[pos:pos + size]
        pos += size + 2


wire = b"5\r\nhello\r\n7\r\n, world\r\n0\r\n\r\n"
print(parse_chunked(wire))

def encode_chunked(parts):
    return b"".join(f"{len(p):x}\r\n".encode() + p + b"\r\n" for p in parts) + b"0\r\n\r\n"

print(encode_chunked([b"hello", b", world"]) == wire)
```

```text
b'hello, world'
True
```

## Conditional requests and ETag

An `ETag` is a "fingerprint" of a resource version. The client remembers it and sends it in `If-None-Match` on the next request. If the version has not changed, the server answers `304 Not Modified` with no body and saves traffic:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

ETAG = '"v1"'


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        not_modified = self.headers.get("If-None-Match") == ETAG
        body = b"" if not_modified else b"payload"
        self.send_response(304 if not_modified else 200)
        self.send_header("ETag", ETAG)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/x")
r = c.getresponse()
etag = r.getheader("ETag")
print(r.status, r.read(), etag)
c.request("GET", "/x", headers={"If-None-Match": etag})
r = c.getresponse()
print(r.status, r.read())
server.shutdown()
```

```text
200 b'payload' "v1"
304 b''
```

A similar mechanism works with dates: `Last-Modified` and `If-Modified-Since`.

## Caching

`Cache-Control` controls how long a client or intermediate cache (proxy, CDN) may use a response without contacting the server:

| Directive | Meaning |
|---|---|
| `max-age=N` | the response is fresh for N seconds |
| `no-cache` | may be stored, but must be checked with the server before use |
| `no-store` | do not save anywhere |
| `public` / `private` | may be stored in a shared cache, or only in the user's cache |
| `immutable` | the resource will not change while it is fresh |

A simple freshness model:

```python
def parse_cache_control(value):
    out = {}
    for part in value.split(","):
        k, _, v = part.strip().partition("=")
        out[k.lower()] = int(v) if v.isdigit() else (v or True)
    return out


def is_fresh(headers, age_seconds):
    cc = parse_cache_control(headers.get("Cache-Control", ""))
    if "no-store" in cc or "no-cache" in cc:
        return False
    return age_seconds < cc.get("max-age", 0)


h = {"Cache-Control": "public, max-age=60"}
print(parse_cache_control(h["Cache-Control"]))
print([is_fresh(h, t) for t in (0, 59, 60, 61)])
print(is_fresh({"Cache-Control": "no-cache, max-age=60"}, 1))
```

```text
{'public': True, 'max-age': 60}
[True, True, False, False]
False
```

`no-cache` means "revalidate", not "do not cache": to forbid storage use `no-store`. For static files with a hash in the name (`app.3f9a1c.js`) set a long `max-age`, and for HTML a short one or `no-cache`.

## Ranges and redirects

The `Range` header asks for part of a resource: the server answers `206 Partial Content` and `Content-Range`. This is how resumed downloads and video seeking work. A redirect is set by a 3xx code and the `Location` header:

| Code | Method in the next request | Cache |
|---|---|---|
| 301 | usually changes to `GET` | permanent |
| 302 | usually changes to `GET` | temporary |
| 307 | preserved | temporary |
| 308 | preserved | permanent |

```python
import http.client
import threading
import urllib.error
import urllib.request
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

DATA = b"0123456789"


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def _send(self, code, body=b"", headers=()):
        self.send_response(code)
        for k, v in headers:
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path == "/old":
            self._send(301, headers=[("Location", "/new")])
        elif self.path == "/new":
            self._send(200, b"new page", [("X-Method", "GET")])
        elif self.path == "/data":
            rng = self.headers.get("Range")
            if rng:
                start, end = rng.removeprefix("bytes=").split("-")
                s, e = int(start), int(end)
                self._send(206, DATA[s:e + 1], [("Content-Range", f"bytes {s}-{e}/{len(DATA)}")])
            else:
                self._send(200, DATA, [("Accept-Ranges", "bytes")])

    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path == "/form":
            self._send(302, headers=[("Location", "/new")])
        elif self.path == "/form307":
            self._send(307, headers=[("Location", "/post-target")])
        else:
            self._send(200, b"posted " + self.command.encode(), [("X-Method", "POST")])

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
base = f"http://127.0.0.1:{server.server_address[1]}"

c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/old")
r = c.getresponse(); r.read()
print(r.status, r.getheader("Location"))
c.request("GET", "/data", headers={"Range": "bytes=2-5"})
r = c.getresponse()
print(r.status, r.getheader("Content-Range"), r.read())

resp = urllib.request.urlopen(base + "/old")
print(resp.status, resp.url.removeprefix(base), resp.read())

req = urllib.request.Request(base + "/form", data=b"a=1", method="POST")
resp = urllib.request.urlopen(req)
print(resp.status, resp.url.removeprefix(base), resp.headers["X-Method"])

req = urllib.request.Request(base + "/form307", data=b"a=1", method="POST")
try:
    urllib.request.urlopen(req)
except urllib.error.HTTPError as e:
    print("HTTPError", e.code)
server.shutdown()
```

```text
301 /new
206 bytes 2-5/10 b'2345'
200 /new b'new page'
200 /new GET
HTTPError 307
```

`urllib` turned a `POST` after `302` into a `GET`, and on `307` (where the method must be preserved) raised an error without repeating the request. To redirect a form while keeping the method the server must use 307 or 308, and the client decides for itself whether repeating the body is safe.

## CORS

By the same-origin policy a browser does not let a page from one origin read responses of another. **CORS** (Cross-Origin Resource Sharing) is the way the server permits this through headers. For "non-simple" requests (for example `PUT` or `Authorization`) the browser first sends a **preflight** — an `OPTIONS` request asking what is allowed.

```python
ALLOWED = {"https://app.example.test"}


def cors_headers(origin, method):
    """Headers the server sends back; an empty dict means the browser will block the response."""
    if origin not in ALLOWED:
        return {}
    headers = {"Access-Control-Allow-Origin": origin, "Vary": "Origin"}
    if method == "OPTIONS":                          # preflight request
        headers["Access-Control-Allow-Methods"] = "GET, POST, PUT, DELETE"
        headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization"
        headers["Access-Control-Max-Age"] = "600"
    return headers


print(cors_headers("https://app.example.test", "GET"))
print(cors_headers("https://evil.example.test", "GET"))
print(sorted(cors_headers("https://app.example.test", "OPTIONS")))
```

```text
{'Access-Control-Allow-Origin': 'https://app.example.test', 'Vary': 'Origin'}
{}
['Access-Control-Allow-Headers', 'Access-Control-Allow-Methods', 'Access-Control-Allow-Origin', 'Access-Control-Max-Age', 'Vary']
```

CORS protects the user in the browser, not the server: a `curl` request is not subject to it. Do not reflect any `Origin` without checking, and do not combine `Access-Control-Allow-Origin: *` with credentials.

## Best practices

- Retry automatically only idempotent requests; for `POST` use an idempotency key.
- Always set `Content-Type`, and use correct status codes in API responses.
- Cache static files for long, versioning file names, and dynamic content briefly or with `ETag`.
- Set timeouts for connecting and reading; do not rely on waiting forever.
- Reuse connections (a pool) instead of opening a new one for every request.

## Common mistakes

- ❌ Confusing `no-cache` and `no-store` → ✅ `no-cache` allows storing but requires validation.
- ❌ Returning `200` with an error message in the body → ✅ use 4xx and 5xx.
- ❌ Opening a connection for every request → ✅ a pool of keep-alive connections.
- ❌ Allowing CORS for all origins together with cookies → ✅ an explicit list of origins.

## Comparison with other tracks

- In [Python](../../../python/overview.en.md) the `http.client` used in the examples works at a low level; application code usually uses libraries such as `httpx` with a connection pool.
- In [system design](../../../system-design/overview.en.md) caching by `Cache-Control` and `ETag` is the basis of how CDNs and reverse proxies work.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md)

## Sources

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [MDN: CORS](https://developer.mozilla.org/en-US/docs/Web/HTTP/CORS)
- [Python: urllib.request](https://docs.python.org/3/library/urllib.request.html)
