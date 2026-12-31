---
title: "06 · Errors: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 06 · Errors: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [04 · Methods and status codes](../04-methods-and-status-codes/basics.en.md) · **Time:** ~1 h

## What this module is about

The "Tea Stall" application got `409` when placing an order. What should the customer be shown: "out of stock" or "the order is already paid"? One code serves both cases. In the [previous modules](../05-representations/basics.en.md) the error body looked different every time. By the end of the module the reader can return errors in one format by which a client makes a decision.

## Preparation

Save the server as `shop.py` and run `python shop.py`:

```python
import json
import uuid
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

BASE = "https://api.tea.example/problems/"
stock = {"sencha": 3}


class Problem(Exception):
    def __init__(self, status, kind, title, detail=None, **extra):
        self.status = status
        self.body = {"type": BASE + kind if kind else "about:blank", "title": title, "status": status, **extra}
        if detail:
            self.body["detail"] = detail


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_body(self, status, media, body):
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def create_order(self):
        raw = self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/orders":
            raise Problem(404, None, "Not Found")
        try:
            order = json.loads(raw)
        except ValueError:
            raise Problem(400, "malformed-json", "Malformed JSON")
        if not isinstance(order, dict):
            raise Problem(400, "malformed-json", "Malformed JSON", "An object is expected.")
        errors = []
        if order.get("product") not in stock:
            errors.append({"pointer": "#/product", "detail": "unknown product"})
        quantity = order.get("quantity")
        if type(quantity) is not int or quantity < 1:
            errors.append({"pointer": "#/quantity", "detail": "must be a positive integer"})
        if errors:
            raise Problem(422, "validation", "Validation failed", errors=errors)
        available = stock[order["product"]]
        if quantity > available:
            raise Problem(409, "out-of-stock", "Not enough stock",
                          f"Packs left: {available}.", available=available)
        stock[order["product"]] = available - quantity
        return order

    def do_POST(self):
        try:
            self.send_body(201, "application/json", self.create_order())
        except Problem as problem:
            self.send_body(problem.status, "application/problem+json", problem.body)
        except Exception as error:
            trace = uuid.uuid4().hex[:8]
            self.log_error("trace %s: %r", trace, error)
            self.send_body(500, "application/problem+json", {"type": "about:blank",
                           "title": "Internal Server Error", "status": 500, "traceId": trace})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: a refusal slip

A good refusal at a counter is not "no" but a form: what the reason is, what exactly happened in your case and what to do about it. **Problem Details** is such a form for an HTTP API.

```mermaid
flowchart TD
  S["status code: class of the failure"] --> T["type: which problem"]
  T --> D["detail: what happened this time"]
  T --> X["extensions: data for the program"]
```

| Field | What it is | Who reads it |
|---|---|---|
| `type` | the URI of the kind of problem | a program |
| `title` | a short name of the kind | a developer |
| `status` | a copy of the response code | both |
| `detail` | an explanation of this occurrence | a human |
| `instance` | the URI of this particular occurrence | support |
| own fields | data about the problem | a program |

## A conflict with the state

First a successful order of two packs out of three, then one of five more:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 2}'
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 5}'
```

The response to the second request:

```text
HTTP/1.1 409 Conflict
Content-Type: application/problem+json
Content-Length: 145

{"type": "https://api.tea.example/problems/out-of-stock", "title": "Not enough stock", "status": 409, "available": 1, "detail": "Packs left: 1."}
```

The client compares `type` and takes the number from `available`. It does not need to parse the text of `detail`: that may change or be translated.

## Validation errors

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "puer", "quantity": 0}'
```

```text
HTTP/1.1 422 Unprocessable Content
Content-Type: application/problem+json
Content-Length: 234

{"type": "https://api.tea.example/problems/validation", "title": "Validation failed", "status": 422, "errors": [{"pointer": "#/product", "detail": "unknown product"}, {"pointer": "#/quantity", "detail": "must be a positive integer"}]}
```

Both errors arrived at once, and a form can highlight both fields. `pointer` is a **JSON Pointer**: a path to a value in the request body. The function `create_order` collects errors in a list and raises an exception once.

If the body cannot be parsed, there are no fields to check:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": '
```

```text
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json
Content-Length: 101

{"type": "https://api.tea.example/problems/malformed-json", "title": "Malformed JSON", "status": 400}
```

When the code is enough, an own type is not needed — `about:blank` is used:

```bash
curl -i -X POST http://127.0.0.1:8765/carts -d '{}'
```

```text
HTTP/1.1 404 Not Found
Content-Type: application/problem+json
Content-Length: 60

{"type": "about:blank", "title": "Not Found", "status": 404}
```

## An unforeseen error

The server did not expect a list instead of a product name:

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": ["sencha"], "quantity": 1}'
```

```text
HTTP/1.1 500 Internal Server Error
Content-Type: application/problem+json
Content-Length: 95

{"type": "about:blank", "title": "Internal Server Error", "status": 500, "traceId": "c6860f9a"}
```

And in the server log:

```text
127.0.0.1 - - [31/Dec/2026 18:25:48] trace c6860f9a: TypeError("unhashable type: 'list'")
```

The client sees neither the exception type nor the structure of the code but can tell support the `traceId`, and the record will be found by it. In itself this `500` is a defect: invalid input must give `4xx`.

## When to use

| Format | Strength | Weakness |
|---|---|---|
| Problem Details | a standard, extensible | a list of types has to be maintained |
| Own `{"error": "..."}` | easier to start | the client parses strings |
| `200` with `success: false` | — | breaks caches, monitoring, clients |
| [gRPC](../../../grpc-and-protobuf/overview.en.md) statuses | uniform codes in RPC | not for HTTP clients directly |

## Try it yourself

<details>
<summary>Send GET to /orders — in what format does the error come?</summary>

HTML and code `501`: the standard library builds this response bypassing your code. A client expecting JSON cannot parse it.

</details>

<details>
<summary>Order 0 packs of a non-existent product and then a correct order — does the stock change after the first attempt?</summary>

No: the exception is raised before `stock` is changed.

</details>

<details>
<summary>Send the body [1, 2] — which code?</summary>

`400` with `detail: "An object is expected."`: the JSON is valid but it is not an object.

</details>

## Beginner mistakes

- ❌ A different error format in different places → ✅ one for the whole API.
- ❌ The exception text or a stack trace in the response → ✅ `traceId`, details in the log.
- ❌ A client searches for a word in `detail` → ✅ branch on `type`.
- ❌ One validation error per request → ✅ all at once.

## Summary

- The `application/problem+json` format: `type`, `title`, `status`, `detail`, extensions.
- `type` is stable, `detail` is free.
- Validation errors are a list with pointers to fields.
- `500` reveals no internals and carries an identifier.
- Responses built not by your code have to be watched too.

**Next:** errors are covered, and the list of orders is growing. Pagination, filters and sorting are in the module about collections in the [roadmap](../../overview.en.md).

## Related materials

- [API design](../../../system-design/modules/05-api-design/basics.en.md)

## Sources

- [RFC 9457: Problem Details for HTTP APIs](https://www.rfc-editor.org/rfc/rfc9457.html)
- [RFC 6901: JSON Pointer](https://www.rfc-editor.org/rfc/rfc6901.html)
