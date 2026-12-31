---
title: "08 · Caching and concurrency: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 08 · Caching and concurrency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [02 · REST constraints](../02-rest-constraints/basics.en.md), [04 · Methods and status codes](../04-methods-and-status-codes/basics.en.md) · **Time:** ~1 h

## What this module is about

Two problems of one resource. First: the catalogue is read thousands of times a minute and changes once a day. Second: two administrators opened the "sencha" card, one changed the price, the other the stock, and the first edit vanished. A version mark solves both. Caching as a [REST constraint](../02-rest-constraints/basics.en.md) is already familiar; here the reader learns to control it and to protect writes.

## Setup

Save the server to `shop.py` and run `python shop.py`:

```python
import hashlib
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {"1": {"name": "sencha", "price": 700, "stock": 10}}
lock = threading.Lock()


def etag(product):
    canonical = json.dumps(product, sort_keys=True).encode()
    return '"' + hashlib.sha256(canonical).hexdigest()[:8] + '"'


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def reply(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        if body is not None:
            media = "application/problem+json" if status >= 400 else "application/json"
            self.send_header("Content-Type", media)
        if status != 304:
            self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)

    def problem(self, status, title):
        self.reply(status, {"title": title, "status": status})

    def find(self):
        return products.get(self.path.removeprefix("/products/"))

    def do_GET(self):
        product = self.find()
        if product is None:
            return self.problem(404, "Not Found")
        tag = etag(product)
        headers = [("ETag", tag), ("Cache-Control", "max-age=60")]
        if self.headers.get("If-None-Match") == tag:
            return self.reply(304, headers=headers)
        self.reply(200, product, headers)

    def do_PUT(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        with lock:  # compare and write must be one step
            product = self.find()
            if product is None:
                return self.problem(404, "Not Found")
            expected = self.headers.get("If-Match")
            if expected is None:
                return self.problem(428, "Precondition Required")
            if expected != etag(product):
                return self.problem(412, "Precondition Failed")
            product.clear()
            product.update(json.loads(raw))
            self.reply(200, product, [("ETag", etag(product))])


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: a revision number on a document

A contract carries a revision number. You can call and ask "I have revision 3, is it still in force?" without having the whole text resent. And a lawyer will not accept an edit made against revision 3 when a fourth exists. An **`ETag`** (entity tag) is such a number for an HTTP resource: a string that changes with the content.

```mermaid
sequenceDiagram
  participant C as client
  participant S as server
  C->>S: GET /products/1
  S-->>C: 200 + ETag v1
  C->>S: GET, If-None-Match v1
  S-->>C: 304, no body
  C->>S: PUT, If-Match v1
  S-->>C: 200 + ETag v2
  C->>S: PUT, If-Match v1
  S-->>C: 412
```

The training server computes the tag as the start of a content hash. A version number from a database would do as well.

## The first read

```bash
curl -i http://127.0.0.1:8765/products/1
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 45
ETag: "5c4e55cb"
Cache-Control: max-age=60

{"name": "sencha", "price": 700, "stock": 10}
```

`Cache-Control: max-age=60` means the copy is **fresh** for 60 seconds, and a cache may serve it without contacting the server. The quotes are part of the `ETag` value.

## Revalidation

A minute later the copy is **stale**. There is no need to throw it away — one can ask whether it changed:

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "5c4e55cb"'
```

```text
HTTP/1.1 304 Not Modified
ETag: "5c4e55cb"
Cache-Control: max-age=60
```

`304` carries no body: the client takes its own copy and treats it as fresh again. This is a **conditional request**. Data transfer is saved, the round trip is not: the server still finds the product and computes the tag. `curl` itself keeps no copy — here a person passes the tag; a browser does it on its own.

## Protecting a write

An administrator changes the price and states which version they saw:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -H 'If-Match: "5c4e55cb"' -d '{"name":"sencha","price":800,"stock":10}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 45
ETag: "165869e0"

{"name": "sencha", "price": 800, "stock": 10}
```

The tag changed. Now a second administrator, who read the same old version, changes the stock:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -H 'If-Match: "5c4e55cb"' -d '{"name":"sencha","price":700,"stock":8}'
```

```text
HTTP/1.1 412 Precondition Failed
Content-Type: application/problem+json
Content-Length: 47

{"title": "Precondition Failed", "status": 412}
```

Without the check this request would bring back the price `700`: that is what a **lost update** looks like. Now the client has to re-read the product, move its edit onto the new version and retry.

If the client sends no `If-Match` at all, the server answers `428 Precondition Required`:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/1 -d '{"name":"sencha","price":800,"stock":10}'
```

```text
HTTP/1.1 428 Precondition Required
```

Otherwise any client that forgot about the protection would bypass it.

## Check and write together

In `do_PUT` the comparison and the change are under `lock`. Without it two requests could see the old tag at the same time and both write. With a database the same is done by one query: `UPDATE ... SET version = version + 1 WHERE id = 1 AND version = 3`; zero updated rows mean a conflict.

## When to use what

| Technique | Fits | Does not fit |
|---|---|---|
| `max-age` | dictionaries, images, a catalogue | data where a minute of delay is dangerous |
| `ETag` + `304` | large responses that change rarely | responses unique every time |
| `If-Match` | editing by people and programs | appending to a list |
| A "checked out for editing" lock | long edits, costly conflicts | an ordinary API: the client may disappear |

The first three are called **optimistic** protection: a conflict is not prevented but detected. A lock is **pessimistic**.

## Try it yourself

<details>
<summary>Send a GET with the old tag after the price changed. What arrives?</summary>

`200` with a new body and `ETag: "165869e0"`: the client's copy is wrong.

</details>

<details>
<summary>Put back price 700 and stock 10 with the correct If-Match. What will the tag be?</summary>

`"5c4e55cb"` again: it is computed from the content. A version counter would give a new value.

</details>

<details>
<summary>Run curl -I (the HEAD method). What does the server answer?</summary>

`501`: the standard handler does not support `HEAD` until `do_HEAD` is written. HTTP requires a server to support `GET` and `HEAD`.

</details>

## Beginner mistakes

- ❌ No `Cache-Control`, so the cache decides → ✅ set the policy explicitly.
- ❌ After `412` the client repeats `PUT` with the new tag without re-reading → ✅ merge the changes.
- ❌ Personal data cached by a shared cache → ✅ `private` or `no-store`.
- ❌ Comparison without a lock → ✅ an indivisible operation.

## Summary

- `max-age` sets the freshness period, `ETag` the version.
- `If-None-Match` → `304`; `If-Match` → `412`.
- `428` demands a condition.
- Check and write are indivisible.

**Next:** repeating a `PUT` with a tag is safe, while repeating `POST /payments` charges twice. Idempotency keys, retries and limits are in module [09 · Reliability](../09-reliability/basics.en.md).

## Related materials

- [Caching](../../../system-design/modules/03-caching/basics.en.md)

## Sources

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111.html)
- [RFC 9110: Conditional Requests](https://www.rfc-editor.org/rfc/rfc9110.html#name-conditional-requests)
- [RFC 6585: 428 Precondition Required](https://www.rfc-editor.org/rfc/rfc6585.html#section-3)
