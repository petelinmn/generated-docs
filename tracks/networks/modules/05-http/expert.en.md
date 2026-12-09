---
title: "HTTP: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 05-http
part: 3
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

HTTP is split into two layers. **Semantics** (methods, statuses, headers) is described in RFC 9110 and is common to all versions. The **wire format** depends on the version: in HTTP/1.1 (RFC 9112) it is text, in HTTP/2 binary frames within one connection, in HTTP/3 frames over QUIC. An application written against the semantics does not notice the version.

Parsing an HTTP/1.1 message works like this: the request line is read, then headers up to an empty line, then the body, whose length is determined by strict rules: first `Transfer-Encoding: chunked`, otherwise `Content-Length`, otherwise a request has no body, while a response body lasts until the connection closes.

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Cache or proxy
    participant S as Server
    C->>P: GET /app.js
    P->>S: GET /app.js
    S-->>P: 200, ETag "v1", max-age=60
    P-->>C: 200 (cached for 60 s)
    C->>P: GET /app.js (90 s later, If-None-Match "v1")
    P->>S: GET /app.js, If-None-Match "v1"
    S-->>P: 304 Not Modified
    P-->>C: 200 from cache (refreshed)
```

## Reference

### Protocol versions

| Version | Transport | Format | Features |
|---|---|---|---|
| HTTP/1.0 | TCP | text | a connection per request by default |
| HTTP/1.1 | TCP | text | keep-alive, chunked, mandatory `Host`, pipelining (almost unused in practice) |
| HTTP/2 | TCP + TLS | binary frames | stream multiplexing, header compression (HPACK) |
| HTTP/3 | QUIC (UDP) | binary frames | no head-of-line blocking at the transport level, fast connection setup |

HTTP/2 and HTTP/3 are covered in detail in a separate module of the track.

### Methods and properties

| Method | Safe | Idempotent | Request body | Cacheable |
|---|---|---|---|---|
| GET | yes | yes | not expected | yes |
| HEAD | yes | yes | no | yes |
| POST | no | no | yes | rarely |
| PUT | no | yes | yes | no |
| DELETE | no | yes | allowed but non-standard | no |
| PATCH | no | no | yes | no |
| OPTIONS | yes | yes | rarely | no |
| TRACE | yes | yes | no | no |
| CONNECT | no | no | no | no |

`CONNECT` opens a tunnel through a proxy (for HTTPS through a proxy); `TRACE` is usually disabled.

### Additional status codes

| Code | Name | Meaning |
|---|---|---|
| 100 | Continue | you may send the body (with `Expect: 100-continue`) |
| 101 | Switching Protocols | switch to another protocol, for example WebSocket |
| 202 | Accepted | accepted, processed later |
| 206 | Partial Content | part of a resource by `Range` |
| 307 / 308 | Temporary / Permanent Redirect | redirect preserving the method |
| 405 | Method Not Allowed | the resource does not support the method (`Allow` lists the allowed ones) |
| 409 | Conflict | a conflict with the resource's state |
| 410 | Gone | the resource is permanently removed |
| 412 | Precondition Failed | a condition was not met (`If-Match`) |
| 413 | Content Too Large | the body is too large |
| 415 | Unsupported Media Type | unsupported `Content-Type` |
| 422 | Unprocessable Content | the syntax is valid, the content is not accepted |
| 502 | Bad Gateway | the gateway got a bad response from an upstream server |
| 504 | Gateway Timeout | the upstream server did not answer in time |

### Header groups

| Group | Headers |
|---|---|
| Body | `Content-Type`, `Content-Length`, `Content-Encoding`, `Content-Language` |
| Negotiation | `Accept`, `Accept-Encoding`, `Accept-Language` |
| Caching | `Cache-Control`, `ETag`, `Last-Modified`, `Expires`, `Age`, `Vary` |
| Conditions | `If-None-Match`, `If-Match`, `If-Modified-Since`, `If-Range` |
| Security | `Authorization`, `Strict-Transport-Security`, `Content-Security-Policy` |
| Proxies | `Via`, `X-Forwarded-For`, `Forwarded` |
| State | `Cookie`, `Set-Cookie` |

### Limits

HTTP defines no maximum URL or header length: limits are set by implementations (servers often restrict the request line and all headers to a few kilobytes). RFC 9110 recommends supporting request lines of at least 8000 octets.

## Gotchas

### Repeated headers are folded, but `Set-Cookie` must not be

Several headers with the same name are equivalent to one with values separated by commas. The exception is `Set-Cookie`: a value may contain a comma (in the `Expires` date), so it must be read one by one:

```python
import http.client
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        self.send_response(200)
        self.send_header("Set-Cookie", "a=1")
        self.send_header("Set-Cookie", "b=2")
        self.send_header("Content-Length", "0")
        self.end_headers()

    def log_message(self, *args):
        pass


server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
threading.Thread(target=server.serve_forever, daemon=True).start()
c = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
c.request("GET", "/")
r = c.getresponse()
print(r.getheader("set-cookie"))          # repeated headers are folded with ", "
print(r.headers.get_all("Set-Cookie"))    # but cookies must be read one by one
server.shutdown()
```

```text
a=1, b=2
['a=1', 'b=2']
```

### `Content-Length` counts bytes, not characters

```python
from urllib.parse import quote, quote_plus, urlencode

text = "привет"
print(len(text), len(text.encode("utf-8")))           # Content-Length counts bytes, not characters
print(quote("a b/c"), quote_plus("a b/c"))             # space: %20 in a path, + in a form
print(urlencode({"q": "dns ttl", "lang": "ru"}))
print(quote("привет"))
```

```text
6 12
a%20b/c a+b%2Fc
q=dns+ttl&lang=ru
%D0%BF%D1%80%D0%B8%D0%B2%D0%B5%D1%82
```

Six Cyrillic characters are twelve bytes in UTF-8. If you give the length in characters, the body will be cut off or the connection will hang. A space is encoded as `%20` in a path and as `+` in a form body; the `/` character is encoded only by `quote_plus`.

### Extra bytes after the body stay on the connection

The server reads the body exactly by the declared length; it takes the rest as the start of the next request:

```python
import socket
import threading

received = []


def server(listener):
    conn, _ = listener.accept()
    conn.settimeout(1)
    data = b""
    try:
        while chunk := conn.recv(4096):
            data += chunk
    except socket.timeout:
        pass
    received.append(data)
    conn.close()


listener = socket.socket()
listener.bind(("127.0.0.1", 0))
listener.listen()
t = threading.Thread(target=server, args=(listener,))
t.start()
c = socket.create_connection(listener.getsockname())
# Content-Length says 3 bytes, but we send 5: the server reads the body by the declared length
c.sendall(b"POST / HTTP/1.1\r\nHost: x\r\nContent-Length: 3\r\n\r\nabcde")
c.close()
t.join()
head, _, rest = received[0].partition(b"\r\n\r\n")
declared = int(head.split(b"Content-Length: ")[1].split(b"\r\n")[0])
print("body per Content-Length:", rest[:declared], "leftover on the connection:", rest[declared:])
```

```text
body per Content-Length: b'abc' leftover on the connection: b'de'
```

A disagreement about length between a front proxy and a server is the basis of **request smuggling**: when `Content-Length` and `Transfer-Encoding` are both given, the links in the chain parse request boundaries differently. Modern servers reject such messages, and proxies normalize them.

### Other

- `301` is cached by browsers for a long time: a mistaken permanent redirect is hard to "roll back".
- A `200` response with a `{"error": ...}` body breaks caches, monitoring and clients that go by the status.
- `Vary: Origin` is mandatory when `Access-Control-Allow-Origin` depends on the origin, otherwise a shared cache will serve someone else's header.
- Proxies and load balancers drop idle connections sooner than the client thinks they are alive: a request on such a connection fails and has to be repeated on a new one (hence the importance of idempotency).

## Trade-offs and alternatives

- **REST over HTTP vs RPC** (gRPC and others): HTTP is universal, cacheable and easy to debug; RPC gives strict contracts and binary efficiency.
- **Polling vs Server-Sent Events and WebSocket**: polling is simple but wastes requests; SSE and WebSocket hold a connection for events (a separate module).
- **A long `max-age` vs fast updates**: versioning file names gives both.
- **Cookies vs tokens in a header**: cookies are sent by the browser automatically (CSRF protection is needed), tokens in `Authorization` are set by code.

## Interview questions

**1. How does a safe method differ from an idempotent one?**

<details><summary>Answer</summary>

A safe one does not change server state (`GET`, `HEAD`, `OPTIONS`). An idempotent one leaves the same state after a repeat as after the first call (`PUT`, `DELETE` and all the safe ones). `POST` is neither.

</details>

**2. How does `PUT` differ from `POST`?**

<details><summary>Answer</summary>

`PUT` replaces a resource at a known address and is idempotent. `POST` creates a new resource or triggers an action; a repeat may produce a duplicate.

</details>

**3. How does `401` differ from `403`?**

<details><summary>Answer</summary>

`401` — the client is not authenticated (credentials missing or wrong). `403` — the server knows who it is, but access is forbidden.

</details>

**4. How does a conditional request work and what does `304` save?**

<details><summary>Answer</summary>

The client sends `If-None-Match` with the stored `ETag`. If the version has not changed, the server returns `304` with no body: the client uses its own copy, and the traffic shrinks to the headers.

</details>

**5. How does `no-cache` differ from `no-store`?**

<details><summary>Answer</summary>

`no-cache` allows storing the response but requires validation with the server before use. `no-store` forbids saving the response at all.

</details>

**6. What is keep-alive and why is it needed?**

<details><summary>Answer</summary>

Reusing one TCP connection for many requests: no time is spent on the handshake (and TLS), and the server load is lower. It is on by default in HTTP/1.1.

</details>

**7. How does a client find the end of a response body?**

<details><summary>Answer</summary>

By `Transfer-Encoding: chunked` (the zero chunk), otherwise by `Content-Length`, otherwise by the connection closing.

</details>

**8. (Tricky) Why does a `POST` become a `GET` after `302`, and how do you avoid it?**

<details><summary>Answer</summary>

Historically clients did so for `301` and `302`, and it has become established practice. To preserve the method and body the server answers `307` (temporary) or `308` (permanent).

</details>

**9. What is a preflight in CORS and when is it needed?**

<details><summary>Answer</summary>

A preliminary `OPTIONS` request with which the browser finds out whether the method and headers are allowed. It is needed for "non-simple" requests: methods other than `GET`, `HEAD`, `POST`, non-standard headers, some content types.

</details>

**10. (Tricky) Does CORS protect a server from foreign requests?**

<details><summary>Answer</summary>

No. CORS is a browser rule protecting the user: it restricts a page from another origin from reading the response. Any non-browser client (`curl`, a script) sends requests regardless of CORS.

</details>

**11. What are `HttpOnly`, `Secure` and `SameSite` for in a cookie?**

<details><summary>Answer</summary>

`HttpOnly` hides the cookie from JavaScript (protection against theft through XSS), `Secure` allows sending over HTTPS only, `SameSite` restricts sending from other sites (protection against CSRF).

</details>

**12. How do you safely repeat a `POST` after a timeout?**

<details><summary>Answer</summary>

The client adds a unique idempotency key (for example an `Idempotency-Key` header), and the server stores the result by that key and returns it on a repeat without creating a duplicate.

</details>

**13. What is `Vary` and when is it needed?**

<details><summary>Answer</summary>

It lists the request headers the response depends on (`Accept-Encoding`, `Origin`). The cache stores separate versions for different values and does not serve one to the other.

</details>

## Cheat sheet

- Safe: GET, HEAD, OPTIONS. Idempotent: the same plus PUT and DELETE.
- 2xx success, 3xx redirect, 4xx the client's fault, 5xx the server's fault.
- 301/302 may change the method to GET; 307/308 preserve it.
- `no-cache` = revalidate, `no-store` = do not keep.
- End of body: chunked, `Content-Length` or connection close.
- `Set-Cookie` is read one value at a time.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md)
- [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)
- [Cryptography](../../../cryptography/overview.en.md): the foundation of TLS and token signatures

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 6265: HTTP State Management Mechanism](https://www.rfc-editor.org/rfc/rfc6265)
- [RFC 9113: HTTP/2](https://www.rfc-editor.org/rfc/rfc9113)
- [RFC 9114: HTTP/3](https://www.rfc-editor.org/rfc/rfc9114)
