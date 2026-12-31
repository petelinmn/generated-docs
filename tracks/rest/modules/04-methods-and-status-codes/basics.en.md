---
title: "04 · Methods and status codes: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 04-methods-and-status-codes
part: 1
tags: [rest, http-methods, status-codes, merge-patch, idempotency]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 04 · Methods and status codes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [01 · HTTP for APIs](../01-http-basics/basics.en.md), [03 · Resources and URIs](../03-resource-modeling/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The product addresses of the "Tea Stall" are already chosen. A manager wants to create a product with a number known in advance, correct a price, erase a note about the season and take a product off sale. For each action a method and response codes have to be chosen so that the client does not guess. By the end of the module the reader can tell replacement from partial change and explain every code.

## Preparation

Save the server as `shop.py` and run `python shop.py`. Run the `curl` commands in a second terminal.

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"name": "Sencha", "price": 450, "note": "spring harvest"}}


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

    def read_object(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        try:
            data = json.loads(raw)
        except ValueError:
            return None
        return data if isinstance(data, dict) else None

    def product_id(self):
        prefix, _, tail = self.path.rpartition("/")
        return int(tail) if prefix == "/products" and tail.isdigit() else None

    def do_GET(self):
        key = self.product_id()
        if key not in products:
            return self.send_json(404, {"error": "not found"})
        self.send_json(200, products[key])

    def do_PUT(self):
        key, data = self.product_id(), self.read_object()
        if key is None:
            return self.send_json(404, {"error": "not found"})
        if data is None or "name" not in data or "price" not in data:
            return self.send_json(400, {"error": "need a full product"})
        created = key not in products
        products[key] = data
        self.send_json(201 if created else 200, data)

    def do_PATCH(self):
        key, data = self.product_id(), self.read_object()
        if key not in products:
            return self.send_json(404, {"error": "not found"})
        if self.headers.get_content_type() != "application/merge-patch+json":
            return self.send_json(415, {"error": "use merge patch"}, [("Accept-Patch", "application/merge-patch+json")])
        if data is None:
            return self.send_json(400, {"error": "need a JSON object"})
        updated = dict(products[key])
        for name, value in data.items():
            if value is None:
                updated.pop(name, None)
            else:
                updated[name] = value
        if "name" not in updated or "price" not in updated:
            return self.send_json(422, {"error": "name and price are required"})
        products[key] = updated
        self.send_json(200, updated)

    def do_DELETE(self):
        if products.pop(self.product_id(), None) is None:
            return self.send_json(404, {"error": "not found"})
        self.send_json(204)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs below: every response has them and they do not affect the meaning.

## The model: rewrite the card or correct a line

There is a paper card of a product. It can be thrown away and a new one put in its place — this is **replacement**. A note can be handed over saying "the price is now 500, cross out the remark" — this is a **partial update**.

```mermaid
flowchart TD
  Q{"what does the client send?"} -->|"the whole new state, known address"| PUT["PUT"]
  Q -->|"only the changes"| PATCH["PATCH"]
  Q -->|"data for processing"| POST["POST"]
  Q -->|"nothing, remove it"| DEL["DELETE"]
```

## PUT: create or replace

The client names the address itself:

```bash
curl -i -X PUT http://127.0.0.1:8765/products/2 -H 'Content-Type: application/json' -d '{"name": "Assam", "price": 390}'
```

```text
HTTP/1.1 201 Created
Content-Type: application/json
Content-Length: 31

{"name": "Assam", "price": 390}
```

The same command once more:

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 31

{"name": "Assam", "price": 390}
```

The first time there was no resource — `201 Created`. The second time it was replaced with the same content — `200 OK`. The state is the same after one call and after ten: `PUT` is idempotent. So after a dropped connection it can safely be repeated.

`PUT` requires a complete representation. The price alone cannot be sent:

```bash
curl -X PUT http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' -d '{"price": 500}' -w ' [%{http_code}]'
```

```text
{"error": "need a full product"} [400]
```

Had the server accepted such a body, the product name would have vanished: replacement replaces everything.

## PATCH: change what is named

`PATCH` has no single body format, so `Content-Type` names it. The simplest is **JSON Merge Patch**: an object with the fields to be changed.

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"price": 500, "note": "autumn"}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 50

{"name": "Sencha", "price": 500, "note": "autumn"}
```

The name was not mentioned and stayed. The value `null` means "remove the field":

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"note": null}'
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 32

{"name": "Sencha", "price": 500}
```

This server does not accept plain `application/json` and suggests the right type with the `Accept-Patch` header:

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/json' -d '{"price": 1}'
```

```text
HTTP/1.1 415 Unsupported Media Type
Accept-Patch: application/merge-patch+json
Content-Type: application/json
Content-Length: 28

{"error": "use merge patch"}
```

The rules apply to the result, not only to what was sent. The required name cannot be removed:

```bash
curl -i -X PATCH http://127.0.0.1:8765/products/1 -H 'Content-Type: application/merge-patch+json' -d '{"name": null}'
```

```text
HTTP/1.1 422 Unprocessable Content
Content-Type: application/json
Content-Length: 40

{"error": "name and price are required"}
```

The body was parsed without errors, but the result would have been wrong — hence `422` and not `400`. The server first builds the new variant in the copy `updated` and stores it only after the check: a rejected request changes nothing.

## DELETE

```bash
curl -i -X DELETE http://127.0.0.1:8765/products/2
```

```text
HTTP/1.1 204 No Content
```

A repetition gives `404`. "Take off sale" and "erase" are different things: if a product is needed in old orders, on `DELETE` the server may only mark it. One thing matters to the client: there is no product at this address any more.

## How to choose a success or failure code

The question is not "what happened inside" but "what should the client do next".

| Situation | Code | What the client does |
|---|---|---|
| read or changed, there is something to return | `200` | takes the body |
| a new resource created | `201` | remembers the address |
| done, nothing to return | `204` | nothing |
| accepted, will be performed later | `202` | checks the status |
| the body could not be parsed or is incomplete | `400` | fixes the request |
| parsed but not allowed | `422` | fixes the data |
| the current state is in the way | `409` | re-reads and decides again |
| the wrong body format | `415` | changes the format |

## When to use

| Task | Method | Why not another |
|---|---|---|
| a form editing the whole card | `PUT` | the client holds all fields anyway |
| switching one flag | `PATCH` | `PUT` would overwrite other people's changes to the other fields |
| placing an order | `POST` | the server assigns the address of the new order |
| paying for an order | `POST` to a subresource | it is an action with rules, not a field edit |

## Try it yourself

<details>
<summary>Send PUT to /products/2 with the price -5 and an extra field color — what happens?</summary>

`201`, and both values are stored: the server only checks that `name` and `price` are present. A real API checks type and range and decides what to do with unknown fields.

</details>

<details>
<summary>Send PATCH with an empty object — what changes?</summary>

Nothing: `200` and the previous representation.

</details>

<details>
<summary>Send PATCH to the non-existent product 9 — will it be created?</summary>

No, `404`. There is nothing to change; in this server only `PUT` can create at a client's address.

</details>

## Beginner mistakes

- ❌ `PUT` with two fields as an "update" → ✅ `PUT` replaces everything, for a part there is `PATCH`.
- ❌ `POST` for any change → ✅ the method must report the meaning and repeatability.
- ❌ Writing the changes and then checking → ✅ check the result before writing.
- ❌ `200` for everything, creation included → ✅ `201` with `Location`, `204` without a body.

## Summary

- `PUT` is the complete state at a known address, idempotent.
- `PATCH` is changes in the format named in `Content-Type`.
- In Merge Patch `null` removes a field.
- The resulting resource is validated.
- The code suggests the client's next step.

**Next:** in all the examples the body was JSON. How to agree on a format and how to write dates and money is in [05 · Representations](../05-representations/basics.en.md).

## Related materials

- [API design](../../../system-design/modules/05-api-design/basics.en.md)

## Sources

- [RFC 9110: PUT](https://www.rfc-editor.org/rfc/rfc9110.html#name-put)
- [RFC 5789: PATCH](https://www.rfc-editor.org/rfc/rfc5789.html)
- [RFC 7396: JSON Merge Patch](https://www.rfc-editor.org/rfc/rfc7396.html)
