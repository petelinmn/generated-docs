---
title: "01 · HTTP for APIs: advanced"
lang: en
track: rest
kind: module
doc: advanced
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 01 · HTTP for APIs: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Safe and idempotent methods

A **safe** method only reads by its meaning: the client does not ask to change state. An **idempotent** method can be performed several times with the same effect on the server as once.

| Method | Safe | Idempotent |
|---|---|---|
| `GET`, `HEAD`, `OPTIONS`, `TRACE` | yes | yes |
| `QUERY` | yes | yes |
| `PUT`, `DELETE` | no | yes |
| `POST`, `PATCH` | no | no |

Idempotency speaks of the effect, not of the response: the second `DELETE` returns `404`, but the product is still absent. `PATCH` is not idempotent by definition, although a particular patch ("set the price to 500") may be, and "add a tag to the list" is not.

## Why it matters: a lost response

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: POST /orders
    Note over S: order 17 created
    S--xC: response lost
    C->>S: POST /orders (retry)
    Note over S: order 18 created
```

The client cannot tell "the request did not arrive" from "the response did not arrive". It may repeat `GET`, `PUT` and `DELETE` automatically. Repeating `POST` creates a duplicate unless the server is protected with an **idempotency key**: the client sends a unique identifier of the operation, and the server remembers the result for it. The technique is covered in [API design](../../../system-design/modules/05-api-design/overview.en.md).

## 404, 405 and 501

Three similar refusals mean different things:

| Code | What is said | Required details |
|---|---|---|
| `404 Not Found` | there is no such resource or the server does not want to reveal it | — |
| `405 Method Not Allowed` | the resource exists, but the method does not apply to it | the `Allow` header with a list of methods |
| `501 Not Implemented` | the server does not know this method at all | — |

The learning server answers `PATCH` with `501`, because there is no `do_PATCH` handler for any address:

```text
HTTP/1.1 501 Unsupported method ('PATCH')
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:50 GMT
Connection: close
Content-Type: text/html;charset=utf-8
Content-Length: 358
```

The body here is an HTML page. A client expecting JSON cannot parse it, so a working API overrides such responses too.

## QUERY: reading with a body

A complex search does not always fit into the query string. For a long time `POST /search` was used for it, losing safety and idempotency. [RFC 10008](https://www.rfc-editor.org/rfc/rfc10008.html) (June 2026) added the `QUERY` method: it carries a body but remains safe and idempotent. Support in servers, proxies and clients is appearing gradually, so the whole chain is checked before using it.

## Best practices

- Choose the most precise of the common codes rather than inventing rare ones.
- Return the error body in one format across the whole API.
- Always give `Location` with `201`.
- Always give `Allow` with `405`.
- Do not rely on a body in `GET` and `DELETE`: its meaning is undefined, and intermediaries may drop it.

## Common mistakes

- ❌ `401` to forbid an authenticated user → ✅ `403`; `401` means "no valid credentials" and comes with `WWW-Authenticate`.
- ❌ `500` for invalid input → ✅ `400` or `422`: otherwise the client will keep repeating a request known to be bad.
- ❌ `204` with a body → ✅ `204` never has a body.

## Related materials

- [Networks · HTTP](../../../networks/modules/05-http/advanced.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [RFC 9110: method properties](https://www.rfc-editor.org/rfc/rfc9110.html#name-common-method-properties)
- [RFC 5789: PATCH](https://www.rfc-editor.org/rfc/rfc5789.html)
- [RFC 10008: QUERY](https://www.rfc-editor.org/rfc/rfc10008.html)
