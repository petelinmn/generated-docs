---
title: "HTTP"
lang: en
track: networks
kind: module
doc: overview
slug: 05-http
part: 1
levels: [1, 2, 3, 4]
tags: [networking, http, rest, status-codes, headers, caching, cookies, cors, keep-alive]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# HTTP

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**HTTP** (HyperText Transfer Protocol) is an application-layer request–response protocol over TCP (over QUIC in HTTP/3): the client sends a request with a method, an address and headers, and the server returns a status code, headers and a body. The protocol itself is **stateless**: everything the server needs arrives in the request itself (cookies included).

## Key ideas

- A request consists of a request line (`GET /path HTTP/1.1`), headers and an optional body; a response of a status line (`HTTP/1.1 200 OK`), headers and a body.
- The method states the intent: `GET` reads, `POST` creates or triggers an action, `PUT` replaces, `DELETE` removes. Some methods are **idempotent**: repeating them gives the same result.
- The status code reports the outcome by its first digit: 2xx success, 3xx redirection, 4xx client error, 5xx server error.
- Headers carry metadata: body type and length, caching, authentication, cookies.
- A connection can be **reused** (keep-alive): in HTTP/1.1 this is the default.
- Caching (`Cache-Control`, `ETag`) removes most of the load: a conditional request returns `304` with no body.
- The browser restricts other origins with the same-origin policy; **CORS** relaxes it.

## Minimal example

```text
GET /hello HTTP/1.1
Host: localhost
Connection: close

HTTP/1.1 200 OK
Content-Type: text/plain
Content-Length: 5

hello
```

The request and response are shown without the service headers `Date` and `Server`. A working example with a real server is in the [basics](basics.en.md).

## When to use and when not

- ✅ APIs and websites, request–response, caching through proxies and CDNs, easy debugging (the text format of HTTP/1.1).
- ❌ A two-way real-time event stream and very low latency — see WebSocket and RPC protocols in the next modules of the track.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | message format, methods, statuses, headers, URLs, cookies |
| [2. Advanced](advanced.en.md) | keep-alive, chunked, conditional requests and caching, ranges, redirects, CORS |
| [3. Expert](expert.en.md) | reference of methods and headers, protocol versions, gotchas, interview |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 05-http level 5` |
| 6. Tests | not generated yet — `/learn networks 05-http level 6` |

## Related materials

- Prerequisites: [TCP and UDP](../03-tcp-and-udp/overview.en.md), [DNS](../04-dns/overview.en.md)
- Next: [TLS and HTTPS](../06-tls/overview.en.md), [HTTP/2 and HTTP/3](../07-http2-http3/overview.en.md); [WebSocket, SSE and RPC](../09-realtime-and-rpc/overview.en.md) (see the [track](../../overview.en.md) roadmap); [load balancing, proxies and CDN](../11-load-balancing-and-cdn/overview.en.md)
- In other tracks: [Python](../../../python/overview.en.md), [system design](../../../system-design/overview.en.md), [cryptography](../../../cryptography/overview.en.md)
- An architectural style on top of HTTP: [REST](../../../software-design/modules/15-rest-architecture/overview.en.md)
- Application security: [Cross-site requests](../../../application-security/modules/04-cross-site-requests/overview.en.md)
- Tool: [curl](../../../linux/tools/curl/overview.en.md)
- Practice for APIs: [REST API · HTTP for APIs](../../../rest/modules/01-http-basics/overview.en.md)
