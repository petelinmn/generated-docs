---
title: "01 · HTTP for APIs: expert"
lang: en
track: rest
kind: module
doc: expert
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 01 · HTTP for APIs: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

## Under the hood

In HTTP/1.1 a message is text: a start line, header lines, an empty line, a body. Lines are separated by the `CR LF` pair. The end of the body is determined by `Content-Length` or by chunked transfer (`Transfer-Encoding: chunked`). If the length is stated wrongly, the next response on the same connection is read with a shift.

HTTP/2 and HTTP/3 carry the same methods, codes and headers in binary frames and compress headers. The semantics are common to all versions and described in RFC 9110, so API design does not depend on the version. Header names are case-insensitive; in HTTP/2 and HTTP/3 they are sent in lower case. Phrases like `OK` do not exist in these versions at all.

## Reference

| Header | Where | Purpose |
|---|---|---|
| `Content-Type` | request and response | body format |
| `Content-Length` | request and response | body length in bytes |
| `Accept` | request | which formats the client accepts |
| `Accept-Language`, `Accept-Encoding` | request | language and compression |
| `Authorization` | request | credentials |
| `WWW-Authenticate` | `401` response | how to authenticate |
| `Location` | `201`, `3xx` responses | address of a new or moved resource |
| `Allow` | `405` response, `OPTIONS` | supported methods |
| `Retry-After` | `429`, `503` responses | when to retry |
| `Cache-Control`, `ETag` | response | caching, see [module 02](../02-rest-constraints/basics.en.md) |

| Code | When |
|---|---|
| `202 Accepted` | accepted, processing still in progress |
| `301`, `308` | moved permanently; `308` keeps the method and body |
| `302`, `307` | temporary; `307` keeps the method and body |
| `303 See Other` | see the result at another address with an ordinary `GET` |
| `304 Not Modified` | the copy in the client's cache is current |
| `406 Not Acceptable` | there is no representation in the requested format |
| `409 Conflict` | contradicts the current state of the resource |
| `410 Gone` | existed and was removed for good |
| `412 Precondition Failed` | a condition such as `If-Match` was not met |
| `415 Unsupported Media Type` | the body format is not accepted |
| `422 Unprocessable Content` | the body was parsed but is wrong in meaning |
| `502`, `503`, `504` | upstream server error, unavailability, gateway timeout |

A client must treat an unknown code as the `x00` of its class: an unfamiliar `471` is like `400`.

## Gotchas

### HEAD does not appear by itself

```bash
curl -i -I http://127.0.0.1:8765/products/1
```

```text
HTTP/1.1 501 Unsupported method ('HEAD')
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:50 GMT
Connection: close
Content-Type: text/html;charset=utf-8
Content-Length: 357
```

Many frameworks add `HEAD` to `GET` routes, but not all: `http.server` does not. Availability checks and some proxies use `HEAD` and will get an error.

### -d changes both the method and the type

`curl -d` without `-X` sends `POST` with `Content-Type: application/x-www-form-urlencoded`. So a forgotten `-H` leads to `415` or to silently wrong parsing. Newer versions have `--json`, which sets the right headers at once.

### A repeated DELETE and the client's "error"

A client that repeated `DELETE` after a dropped connection gets `404` and concludes the deletion failed. Client code should accept `404` on a repeated deletion as success — or the API should explicitly document `204` for an already deleted resource.

## Code review checklist

- [ ] The method matches the action, `GET` changes nothing.
- [ ] The status code matches the result, errors are not hidden in `200`.
- [ ] `201` carries `Location`, `405` carries `Allow`.
- [ ] A wrong body type gives `415`, wrong data gives `400` or `422`, not `500`.
- [ ] Error responses have the same format as the rest of the API, including the framework's default responses.
- [ ] For every changing operation it is clear what a retry does.

## Trade-offs and alternatives

A rich set of codes makes responses more precise, but the client has to handle each code. A small agreed set plus a machine-readable error body is usually more useful than two dozen rare codes. A single `POST` for all operations is simple for the server and deprives clients and intermediaries of knowledge about safety and repeatability.

## Interview questions

**1. How does idempotency differ from safety?**

<details><summary>Answer</summary>

A safe method does not ask to change state. An idempotent one may change it, but a repetition adds no effect. All safe methods are idempotent, the reverse is false: `PUT`, `DELETE`.

</details>

**2. Is DELETE idempotent if the second call returns 404?**

<details><summary>Answer</summary>

Yes: the server state is compared, not the response.

</details>

**3. 401 or 403?**

<details><summary>Answer</summary>

`401` — no valid authentication, the response carries `WWW-Authenticate`. `403` — the identity is known or irrelevant, but access is forbidden.

</details>

**4. When 404 and when 405?**

<details><summary>Answer</summary>

`404` — no resource at the address. `405` — the resource exists, the method is not allowed for it; `Allow` is required.

</details>

**5. What is Content-Length for?**

<details><summary>Answer</summary>

So that the recipient knows where the body ends and the next message on the same connection begins. The alternative is chunked in HTTP/1.1.

</details>

**6. Can a body be sent in GET?**

<details><summary>Answer</summary>

The format allows it, but the meaning is undefined, and intermediaries may drop the body or reject the request. For a search with a body there is `QUERY`, and where it is unsupported, `POST`.

</details>

**7. How does 301 differ from 308?**

<details><summary>Answer</summary>

Both are permanent. After `301` clients may historically turn `POST` into `GET`; `308` forbids that.

</details>

**8. What should a client do with an unfamiliar code?**

<details><summary>Answer</summary>

Treat it as the `x00` of the same class.

</details>

**9. Trick question: does POST always create a resource?**

<details><summary>Answer</summary>

No. `POST` hands a representation over for processing by the resource's rules: running a calculation, appending, logging in. Creation is a frequent but not the only case.

</details>

**10. Does API design change with a move to HTTP/2?**

<details><summary>Answer</summary>

The semantics do not change. The transport and performance do: multiplexing removes some reasons to combine requests.

</details>

## Cheat sheet

```bash
curl -i URL                                   # response headers and body
curl -v URL                                   # both messages
curl -X DELETE URL                            # method
curl -H 'Accept: application/json' URL        # header
curl --json '{"name":"Oolong"}' URL           # POST with JSON headers
curl -s -o /dev/null -w '%{http_code}\n' URL  # status code only
```

## Related materials

- [Networks · HTTP](../../../networks/modules/05-http/expert.en.md)
- [HTTP/2 and HTTP/3](../../../networks/modules/07-http2-http3/overview.en.md)

## Sources

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110.html)
- [RFC 9112: HTTP/1.1](https://www.rfc-editor.org/rfc/rfc9112.html)
