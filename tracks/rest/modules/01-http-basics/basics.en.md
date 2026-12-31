---
title: "01 · HTTP for APIs: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 01-http-basics
part: 1
tags: [rest, http, http-methods, status-codes, headers, curl]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 01 · HTTP for APIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** address and port, the JSON format · **Time:** ~1 h

## What this module is about

The online shop "Tea Stall" needs its catalogue to be read by a website, a mobile application and the warehouse. Their common language is HTTP. The module shows what a request and a response consist of, what methods and codes mean and how to see all of it with your own eyes. By the end the reader can call an API from a terminal and explain every line of the exchange.

## Preparation

Python 3 and `curl` are needed. The learning server uses only the standard library. Save it as `shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"id": 1, "name": "Sencha", "price": 450}, 2: {"id": 2, "name": "Assam", "price": 390}}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_json(self, status, body=None, headers=()):
        data = b"" if body is None else json.dumps(body).encode()
        self.send_response(status)
        for name, value in headers:
            self.send_header(name, value)
        if body is not None:
            self.send_header("Content-Type", "application/json")
        if status != 204:
            self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def product_id(self):
        prefix, _, tail = self.path.rpartition("/")
        return int(tail) if prefix == "/products" and tail.isdigit() else None

    def do_GET(self):
        if self.path == "/products":
            self.send_json(200, list(products.values()))
        elif self.product_id() in products:
            self.send_json(200, products[self.product_id()])
        else:
            self.send_json(404, {"error": "not found"})

    def do_POST(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/products":
            return self.send_json(404, {"error": "not found"})
        if self.headers.get_content_type() != "application/json":
            return self.send_json(415, {"error": "send application/json"})
        try:
            data = json.loads(raw)
            name, price = str(data["name"]), int(data["price"])
        except (ValueError, KeyError, TypeError):
            return self.send_json(400, {"error": "need name and price"})
        new_id = max(products, default=0) + 1
        products[new_id] = {"id": new_id, "name": name, "price": price}
        self.send_json(201, products[new_id], [("Location", f"/products/{new_id}")])

    def do_DELETE(self):
        if products.pop(self.product_id(), None) is None:
            return self.send_json(404, {"error": "not found"})
        self.send_json(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

Start it with `python shop.py` and leave it running. Run the `curl` commands in a second terminal, in a `bash` shell (Git Bash on Windows): PowerShell passes the quotes around JSON differently.

## The model: a counter with forms

HTTP is correspondence by rules. A **client** sends a **request**, a **server** returns exactly one **response**. It is like a service counter: the form says what to do and with what, the receipt says whether it worked.

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: method + URI + headers + body
    S-->>C: status code + headers + body
```

A **resource** is what an action is performed on: a product, a list of products, an order. A **URI** (Uniform Resource Identifier) is its address, for example `/products/1`. A **representation** is the bytes that describe the resource in a message; here it is JSON.

## A whole request and response

The `-v` flag makes `curl` show both messages:

```bash
curl -v http://127.0.0.1:8765/products/1
```

```text
> GET /products/1 HTTP/1.1
> Host: 127.0.0.1:8765
> User-Agent: curl/8.14.1
> Accept: */*
>
< HTTP/1.1 200 OK
< Server: BaseHTTP/0.6 Python/3.13.7
< Date: Thu, 31 Dec 2026 13:55:50 GMT
< Content-Type: application/json
< Content-Length: 41
<
{"id": 1, "name": "Sencha", "price": 450}
```

Lines with `>` were sent by the client, lines with `<` by the server.

- `GET /products/1 HTTP/1.1` — the **method**, the path and the protocol version.
- `Host` — which name is addressed: several sites can live on one address.
- `Accept: */*` — the client accepts any format.
- `200 OK` — the **status code**. The number carries the meaning, the phrase after it is an explanation for a human.
- `Content-Type` — how to read the body; `Content-Length` — how many bytes it has.

An empty line separates the **headers** from the **body**. This `GET` has no body.

## Methods

| Method | Meaning | Example in the shop |
|---|---|---|
| `GET` | get a representation | open a product card |
| `POST` | hand over data for processing, often to create something | add a product, place an order |
| `PUT` | replace a resource as a whole at a known address | overwrite a card |
| `PATCH` | change part of a resource | change only the price |
| `DELETE` | remove | take a product off sale |

Creating a product:

```bash
curl -i -X POST http://127.0.0.1:8765/products \
     -H 'Content-Type: application/json' -d '{"name": "Oolong", "price": 620}'
```

```text
HTTP/1.1 201 Created
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
Location: /products/3
Content-Type: application/json
Content-Length: 41

{"id": 3, "name": "Oolong", "price": 620}
```

The `-X` flag sets the method, `-H` adds a header, `-d` a body, `-i` prints the response headers. The code `201 Created` says a new resource has appeared, and `Location` says where it is. The server chose the identifier `3`.

The same request without `Content-Type`:

```bash
curl -i -X POST http://127.0.0.1:8765/products -d 'name=Puer'
```

```text
HTTP/1.1 415 Unsupported Media Type
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
Content-Type: application/json
Content-Length: 34

{"error": "send application/json"}
```

By default `curl -d` declares the body as form data (`application/x-www-form-urlencoded`), and the server refuses to read it.

## Status codes

| Class | Meaning | What the client should do |
|---|---|---|
| `1xx` | an interim response | wait for the final one |
| `2xx` | success | use the result |
| `3xx` | the resource is elsewhere or unchanged | follow `Location` or take the cached copy |
| `4xx` | an error in the request | fix the request; repeating it unchanged will not help |
| `5xx` | an error on the server | it may be retried later |

Codes met all the time: `200 OK`, `201 Created`, `204 No Content`, `400 Bad Request` (the request could not be parsed), `401 Unauthorized` (not identified), `403 Forbidden` (not allowed), `404 Not Found`, `409 Conflict`, `429 Too Many Requests`, `500 Internal Server Error`.

Deletion answers without a body:

```bash
curl -i -X DELETE http://127.0.0.1:8765/products/2
```

```text
HTTP/1.1 204 No Content
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:55:49 GMT
```

Repeating the command gives `404 Not Found`: there is nothing left to delete. The server state has not changed compared with the first time — this property is covered in [advanced](advanced.en.md).

## When to use

An HTTP API fits when the client asks and the server answers: catalogues, orders, settings, integrations between companies.

| Way | Strength | When to take it |
|---|---|---|
| HTTP + JSON | works everywhere, readable, cacheable | APIs for different clients |
| [gRPC](../../../grpc-and-protobuf/overview.en.md) | compact format, a contract, streams | calls between your own services |
| [GraphQL](../../../graphql/overview.en.md) | the client chooses fields | many screens over related data |
| WebSocket | both sides send messages at any moment | chat, quotes, games |
| A message queue | the sender does not wait for the receiver | background processing |

## Try it yourself

<details>
<summary>Send curl -i -I to a product address — what does the server answer?</summary>

`-I` sends `HEAD`: "the headers as for `GET`, but no body". The server has no `do_HEAD` method, so the standard library answers `501 Unsupported method`. This is a flaw of the learning server: RFC 9110 requires general-purpose servers to support `GET` and `HEAD`.

</details>

<details>
<summary>Send a POST with JSON lacking the price field — which code comes back?</summary>

`400 Bad Request` with the body `{"error": "need name and price"}`: the content type is right, but data is missing.

</details>

<details>
<summary>Stop the server, start it again and request the created product — what happens?</summary>

`404`: products are kept in the memory of the process. HTTP says nothing about where a server keeps data.

</details>

## Beginner mistakes

- ❌ Answering `200` with the body `{"error": ...}` → ✅ set a `4xx` or `5xx` code: clients, monitoring and caches work by it.
- ❌ Changing data through `GET` → ✅ `GET` only reads: proxies, browsers and crawlers repeat it and call it in advance.
- ❌ Sending JSON without `Content-Type` → ✅ always declare the body type.
- ❌ Encoding the meaning in an address such as `/deleteProduct?id=2` → ✅ `DELETE /products/2`.

## Summary

- A request is a method, a URI, headers, a body; a response is a code, headers, a body.
- The method describes the action, the URI the object of the action.
- The class of the code shows who has to fix something.
- `201` + `Location` for something created, `204` for success without a body.
- `curl -i` and `-v` are the first API debugging tool.

**Next:** HTTP provides the words but does not say how to build a good API out of them. The set of rules for that is in [02 · REST constraints](../02-rest-constraints/basics.en.md).

## Related materials

- [Networks · HTTP](../../../networks/modules/05-http/overview.en.md) — connections, cookies, CORS
- [curl](../../../linux/tools/curl/overview.en.md) — the tool's flags

## Sources

- [RFC 9110, section 9: methods](https://www.rfc-editor.org/rfc/rfc9110.html#name-methods)
- [RFC 9110, section 15: status codes](https://www.rfc-editor.org/rfc/rfc9110.html#name-status-codes)
- [curl: manual page](https://curl.se/docs/manpage.html)
