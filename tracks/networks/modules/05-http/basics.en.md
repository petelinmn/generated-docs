---
title: "HTTP: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 05-http
part: 1
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-24
---

# HTTP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 03](../03-tcp-and-udp/basics.en.md) gave a reliable stream of bytes, [module 04](../04-dns/basics.en.md) the address of a server by name. HTTP is an application-layer protocol that defines what exactly to send over that stream. By the end of the module the reader can:

- parse the structure of an HTTP/1.1 request and response;
- choose a method and a status code and understand idempotence;
- use caching headers and conditional requests;
- read a URL and cookies.

## The model: a restaurant order form

**HTTP** is a text “request — response” protocol. The analogy is an order form: the request says **what to do** (the method: `GET` — fetch, `POST` — create, `PUT` — replace, `DELETE` — remove), **to what** (the path in the URL) and extra information (**headers**: content type, language, authorisation); the response has a **status code** (`2xx` — success, `3xx` — redirection, `4xx` — client error, `5xx` — server error), headers and a body. The server does not remember previous requests (the protocol is **stateless**): state is passed explicitly, for example through a **cookie**. A method is called **idempotent** if a repeat gives the same result as one execution: `GET`, `PUT`, `DELETE` — yes, `POST` — no, and this determines what can be safely retried after a timeout.

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  C->>S: GET /orders/1
  S-->>C: 200 OK + ETag "a1b2" + body
  C->>S: GET /orders/1 + If-None-Match "a1b2"
  S-->>C: 304 Not Modified (no body)
```

## Why it matters

Almost everything you open in a browser or call from code as an "API" works over HTTP. Understanding messages, methods and statuses lets you read traffic, debug integrations and design APIs that behave predictably.

## Request and response

HTTP/1.1 is a text protocol. A request consists of a request line, headers, an empty line and an optional body; lines are separated by the pair of characters `\r\n`. A response is built the same way but starts with a status line. Below is a real loopback server and a request written by hand over a socket:

```python
import socket
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer

class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        body = b"hello"
        self.send_response(200)
        self.send_header("Content-Type", "text/plain")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def log_message(self, *args):
        pass

server = HTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
port = server.server_address[1]

with socket.create_connection(("127.0.0.1", port)) as s:
    s.sendall(b"GET /hello HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n")
    raw = b""
    while chunk := s.recv(4096):
        raw += chunk
head, _, body = raw.partition(b"\r\n\r\n")
lines = head.decode().split("\r\n")
print(lines[0])
print([l for l in lines[1:] if not l.startswith(("Date", "Server"))])
print(body)
server.shutdown()
```

```text
HTTP/1.1 200 OK
['Content-Type: text/plain', 'Content-Length: 5']
b'hello'
```

The `Host` header is mandatory in HTTP/1.1: many sites can live at one address, and the server picks the right one by this header. `Content-Length` says how many bytes of body to read. The `Date` and `Server` headers are filtered out of the output because they change from run to run.

## Methods

| Method | Meaning | Safe | Idempotent |
|---|---|---|---|
| `GET` | read a resource | yes | yes |
| `HEAD` | like `GET`, but headers only | yes | yes |
| `POST` | create a resource or trigger an action | no | no |
| `PUT` | replace a resource entirely | no | yes |
| `PATCH` | change part of a resource | no | no (depends on the format) |
| `DELETE` | delete a resource | no | yes |
| `OPTIONS` | find out what is allowed | yes | yes |

A **safe** method does not change the server's state. An **idempotent** method leaves the same state after a repeat as after the first call. This matters for retries after network failures: a `PUT` can be repeated safely, while repeating a `POST` may create a duplicate.

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

orders = []          # POST appends a new order each time
profile = {}         # PUT replaces the same resource

class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def _reply(self, code, body):
        self.send_response(code)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_POST(self):
        orders.append(self.rfile.read(int(self.headers["Content-Length"])))
        self._reply(201, b"created")

    def do_PUT(self):
        profile["name"] = self.rfile.read(int(self.headers["Content-Length"]))
        self._reply(200, b"stored")

    def log_message(self, *args):
        pass

server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
for method, path in (("POST", "/orders"), ("POST", "/orders"), ("PUT", "/profile"), ("PUT", "/profile")):
    c.request(method, path, body=b"x")
    c.getresponse().read()
print(len(orders), len(profile))
server.shutdown()
```

```text
2 1
```

Two `POST`s produced two orders, two `PUT`s one profile value.

## Status codes

The first digit sets the class:

```python
import base64

def status_class(code):
    return {1: "informational", 2: "success", 3: "redirect", 4: "client error", 5: "server error"}[code // 100]

print([(c, status_class(c)) for c in (101, 200, 204, 301, 304, 404, 429, 503)])

token = "Basic " + base64.b64encode(b"alice:s3cret").decode()
print(token)
print(base64.b64decode(token.removeprefix("Basic ")))
```

```text
[(101, 'informational'), (200, 'success'), (204, 'success'), (301, 'redirect'), (304, 'redirect'), (404, 'client error'), (429, 'client error'), (503, 'server error')]
Basic YWxpY2U6czNjcmV0
b'alice:s3cret'
```

The most common codes:

| Code | Name | When |
|---|---|---|
| 200 | OK | success |
| 201 | Created | resource created |
| 204 | No Content | success with no body |
| 301 / 302 | Moved Permanently / Found | redirection |
| 304 | Not Modified | the client's cache is up to date |
| 400 | Bad Request | the request is malformed |
| 401 | Unauthorized | authentication required |
| 403 | Forbidden | access denied |
| 404 | Not Found | no such resource |
| 429 | Too Many Requests | rate limit exceeded |
| 500 | Internal Server Error | server error |
| 503 | Service Unavailable | the server is temporarily unavailable |

The `Basic` scheme in the example merely encodes the `login:password` pair in base64 — it is not encryption, so without [TLS](../06-tls/overview.en.md) such a header can be read by any observer on the path.

## Headers

A header is a line `Name: value`; names are case-insensitive. The main ones:

- `Host` — the name of the server being addressed;
- `Content-Type` and `Content-Length` — the body's format and size;
- `Accept` — which formats the client is ready to accept;
- `Authorization` — credentials;
- `User-Agent` — the client program;
- `Location` — the address for a redirect;
- `Cache-Control`, `ETag` — caching (see the [advanced theory](advanced.en.md)).

## URLs and cookies

A resource address is split into parts; query parameters come after `?`, and the fragment (`#top`) is not sent to the server by the browser. State between requests is carried by **cookies**: the server sends a `Set-Cookie` header and the client returns the value in a `Cookie` header.

```python
from http.cookies import SimpleCookie
from urllib.parse import parse_qs, urlsplit

u = urlsplit("https://user@example.test:8443/a/b?q=dns&q=ttl&page=2#top")
print(u.scheme, u.hostname, u.port, u.path, parse_qs(u.query), u.fragment)

c = SimpleCookie()
c["sid"] = "abc123"
c["sid"]["path"] = "/"
c["sid"]["httponly"] = True
c["sid"]["samesite"] = "Lax"
c["sid"]["max-age"] = 3600
print(c.output())

req = SimpleCookie("sid=abc123; theme=dark")
print({k: m.value for k, m in req.items()})
```

```text
https example.test 8443 /a/b {'q': ['dns', 'ttl'], 'page': ['2']} top
Set-Cookie: sid=abc123; HttpOnly; Max-Age=3600; Path=/; SameSite=Lax
{'sid': 'abc123', 'theme': 'dark'}
```

Cookie attributes: `HttpOnly` hides it from JavaScript, `SameSite` restricts sending from other sites, `Max-Age` sets the lifetime, `Secure` allows sending over HTTPS only.

## Beginner mistakes

- ❌ Using `GET` for actions that change data → ✅ change state through `POST`, `PUT`, `DELETE`.
- ❌ Treating `401` and `403` as the same → ✅ `401` is "you have not identified yourself", `403` is "known, but not allowed".
- ❌ Keeping secrets in a URL → ✅ URLs end up in logs and history; send secrets in headers or the body.
- ❌ Repeating a `POST` after a timeout with no protection → ✅ an idempotency key or `PUT`.

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`http.server`, `http.client`). Run: `python app.py`. The port is chosen by the kernel; the client's connection is closed before the server is stopped.

## A scenario: an orders API with caching and request retries

A small HTTP server keeps orders in memory and supports `GET`, `POST`, `PUT`, `DELETE`. A client checks two protocol properties important for reliable integrations: conditional requests with `ETag` (the client does not download an unchanged response again) and the behaviour of methods on a retry after a timeout (`POST` creates duplicates, `PUT` does not). The server and the client run in one process on loopback.

`app.py`:

```python
import hashlib
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, HTTPServer

ORDERS = {1: {"item": "book", "qty": 1}}
NEXT_ID = [2]

class Api(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=b"", headers=()):
        self.send_response(status)
        for k, v in headers:
            self.send_header(k, v)
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        if body and self.command != "HEAD":
            self.wfile.write(body)

    def order_id(self):
        try:
            return int(self.path.rsplit("/", 1)[1])
        except ValueError:
            return None

    def read_json(self):
        return json.loads(self.rfile.read(int(self.headers.get("Content-Length", 0))))

    def do_GET(self):
        oid = self.order_id()
        if self.path.startswith("/orders/") and oid in ORDERS:
            body = json.dumps(ORDERS[oid], sort_keys=True).encode()
            etag = '"' + hashlib.sha256(body).hexdigest()[:8] + '"'
            if self.headers.get("If-None-Match") == etag:
                return self.reply(304, headers=[("ETag", etag)])
            return self.reply(200, body, [("Content-Type", "application/json"),
                                          ("ETag", etag), ("Cache-Control", "max-age=60")])
        self.reply(404)

    def do_POST(self):                      # not idempotent: every call creates
        if self.path != "/orders":
            return self.reply(404)
        oid = NEXT_ID[0]
        NEXT_ID[0] += 1
        ORDERS[oid] = self.read_json()
        self.reply(201, headers=[("Location", f"/orders/{oid}")])

    def do_PUT(self):                       # idempotent: same call, same result
        oid = self.order_id()
        existed = oid in ORDERS
        ORDERS[oid] = self.read_json()
        self.reply(204 if existed else 201)

    def do_DELETE(self):
        self.reply(204 if ORDERS.pop(self.order_id(), None) is not None else 404)

    def log_message(self, *args):
        pass

server = HTTPServer(("127.0.0.1", 0), Api)
threading.Thread(target=server.serve_forever, daemon=True).start()
conn = http.client.HTTPConnection("127.0.0.1", server.server_port)

def call(method, path, body=None, headers=None):
    data = json.dumps(body) if body is not None else None
    conn.request(method, path, data, headers or {})
    r = conn.getresponse()
    return r.status, r.read(), r

status, body, r = call("GET", "/orders/1")
etag = r.getheader("ETag")
print("GET:", status, body.decode(), "| Cache-Control:", r.getheader("Cache-Control"))
status, body, _ = call("GET", "/orders/1", headers={"If-None-Match": etag})
print("GET with If-None-Match:", status, "body bytes:", len(body))
print("GET unknown:", call("GET", "/orders/99")[0])

# a client retries after a timeout: POST duplicates, PUT does not
for _ in range(2):
    call("POST", "/orders", {"item": "pen", "qty": 3})
posted = [k for k, v in ORDERS.items() if v["item"] == "pen"]
print("two POST retries created", len(posted), "orders")
for _ in range(2):
    print("PUT retry:", call("PUT", "/orders/50", {"item": "ink", "qty": 1})[0])
print("orders with item ink:", sum(1 for v in ORDERS.values() if v["item"] == "ink"))

# the cached copy becomes stale when the resource changes
call("PUT", "/orders/1", {"item": "book", "qty": 2})
status, body, _ = call("GET", "/orders/1", headers={"If-None-Match": etag})
print("after update, old ETag:", status, body.decode())
print("DELETE twice:", call("DELETE", "/orders/50")[0], call("DELETE", "/orders/50")[0])
conn.close()
server.shutdown()
```

```text
GET: 200 {"item": "book", "qty": 1} | Cache-Control: max-age=60
GET with If-None-Match: 304 body bytes: 0
GET unknown: 404
two POST retries created 2 orders
PUT retry: 201
PUT retry: 204
orders with item ink: 1
after update, old ETag: 200 {"item": "book", "qty": 2}
DELETE twice: 204 404
```

### Walkthrough

- The first `GET` returns `200`, a JSON body and two headers: `ETag` — a fingerprint of the resource version, `Cache-Control: max-age=60` — permission to keep the response for a minute without asking the server.
- The repeated `GET` with `If-None-Match: <ETag>` gets `304 Not Modified` without a body (`body bytes: 0`): the client uses its own copy, and the network saves the transfer of data. An unknown order — `404`.
- Two retries of `POST /orders` created two orders: the method is not idempotent, and a client that did not get a response does not know whether the first call was executed. Two retries of `PUT /orders/50` gave `201` (created) and `204` (existed, replaced) and one `ink` order: an idempotent method is safe to retry. For `POST` the same effect is given by an idempotency key that the client sends in a header.
- After the order was changed the old `ETag` no longer matched, so the server answered `200` with the new body: a conditional request does not return stale data. A repeated `DELETE` gives `204`, then `404`: the method is idempotent by state (the order is gone), but the response status differs.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| a public API, web pages | HTTP: universal and supported everywhere | a home-made protocol |
| immutable, often read data | `Cache-Control` and `ETag`, a [CDN](../11-load-balancing-and-cdn/overview.en.md) | requesting the full response every time |
| retrying a request after a timeout | idempotent methods (`PUT`, `DELETE`) or an idempotency key for `POST` | a blind retry of `POST` |
| a permanent two-way stream of events | WebSocket, SSE ([module 09](../09-realtime-and-rpc/overview.en.md)) | polling once a second |
| many small requests | HTTP/2 and HTTP/3 ([module 07](../07-http2-http3/overview.en.md)) | HTTP/1.1 without keep-alive |
| protecting transfer | HTTPS ([module 06](../06-tls/overview.en.md)) | HTTP over an open network |

Comparison with analogues: HTTP/1.1 is text, one connection serves requests in turn; HTTP/2 multiplexes requests in binary, HTTP/3 moves them to QUIC. A REST API is an agreement on how to use methods and statuses; gRPC and GraphQL use HTTP as a transport but define their own formats ([module 09](../09-realtime-and-rpc/overview.en.md)). For checking the security of web applications see [application security](../../../application-security/overview.en.md).

## Try it yourself

1. Send `GET /orders/1` without `If-None-Match`. What status and how many body bytes?
2. Run `PUT /orders/1` with the same content that is already stored and repeat `GET` with the old `ETag`. What status?
3. Replace the retries of `PUT /orders/50` with `POST /orders`. How many `ink` orders are there?

<details>
<summary>Answers</summary>

1. `200` and the full body (26 bytes): without the conditional header the server does not know that the client already has a copy.
2. `304`: the `ETag` is computed from the content, and it has not changed, so the fingerprint is the same. A write without changes does not invalidate the cache.
3. Two: each `POST` creates a new order. Idempotence is a property of the method and of the server implementation, not of the client.

</details>

## Summary

- A request consists of a method, a path, headers and an optional body; a response — of a status code, headers and a body.
- The method defines meaning and idempotence: `GET`, `PUT`, `DELETE` are safe to repeat.
- The status class tells who is at fault: 4xx — the client, 5xx — the server.
- `ETag` and `If-None-Match` allow not downloading an unchanged response (`304`); `Cache-Control` permits keeping the response.
- HTTP keeps no state: a session is passed by a cookie or a token.

**Next:** how to protect this exchange with encryption — TLS — is in [module 06](../06-tls/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [Python: http.server](https://docs.python.org/3/library/http.server.html)
- [Python: http.cookies](https://docs.python.org/3/library/http.cookies.html)
