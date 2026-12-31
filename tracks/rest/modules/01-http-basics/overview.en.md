---
title: "01 · HTTP for APIs"
lang: en
track: rest
kind: module
doc: overview
slug: 01-http-basics
part: 1
levels: [1, 2, 3, 4]
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 01 · HTTP for APIs

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A REST API speaks HTTP, so it cannot be designed without reading requests and responses. A request is a method, an address, headers and a body; a response is a status code, headers and a body. Clients, proxies and libraries understand these parts in the same way, and an API gains when it uses them for their purpose.

## Key ideas

- The method says what to do (`GET`, `POST`, `PUT`, `PATCH`, `DELETE`), and the URI says to what.
- The status code reports the result; its first digit tells the client whose error it is.
- Headers describe the body and control processing: `Content-Type`, `Location`, `Allow`.
- A successful creation is `201` with `Location`, success without a body is `204`.
- Safe methods do not change state, idempotent ones can be repeated.
- `curl -i` and `curl -v` show the whole exchange.

## Minimal example

```text
GET /products/1 HTTP/1.1
Host: 127.0.0.1:8765
Accept: */*

HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 41

{"id": 1, "name": "Sencha", "price": 450}
```

## When to use and when not

- ✅ Public and internal APIs used by different clients.
- ✅ When a cache, proxies, a browser and ordinary debugging tools are needed.
- ❌ Two-way real-time exchange — WebSocket.
- ❌ High-load calls between your own services with a strict contract are often more convenient with [gRPC](../../../grpc-and-protobuf/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | request and response, methods, status codes, headers, `curl` |
| [2. Advanced](advanced.en.md) | method properties, retries, `HEAD`, `OPTIONS`, `QUERY` |
| [3. Expert](expert.en.md) | message format, reference, gotchas, questions |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | self-check |

## Related materials

- More about the protocol: [Networks · HTTP](../../../networks/modules/05-http/overview.en.md)
- Tool: [curl](../../../linux/tools/curl/overview.en.md)
- Next: [02 · REST constraints](../02-rest-constraints/overview.en.md)
