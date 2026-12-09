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
updated: 2026-12-09
---

# HTTP: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md) · **Time:** ~1.5 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [Python: http.server](https://docs.python.org/3/library/http.server.html)
- [Python: http.cookies](https://docs.python.org/3/library/http.cookies.html)
