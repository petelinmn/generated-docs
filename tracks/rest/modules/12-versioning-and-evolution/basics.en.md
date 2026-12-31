---
title: "12 · Versioning and evolution: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 12-versioning-and-evolution
part: 3
tags: [rest, api-versioning, backward-compatibility, deprecation]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 12 · Versioning and evolution: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [11 · OpenAPI and the contract](../11-openapi-and-contracts/basics.en.md) · **Time:** ~1 h

## What this module is about

The tea shop enters a second market: the price needs a currency. Replacing the number `price` with an object is easy, but buyers' phones run apps that expect a number. By the end the reader can tell a breaking change from a compatible one and retire an old version.

## Setup

Save the server to `shop.py` and run `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

product = {"id": 1, "name": "sencha", "cents": 700, "status": "in_stock"}


def v1(p):
    return {"id": p["id"], "name": p["name"], "price": p["cents"], "status": p["status"]}


def v2(p):
    return {"id": p["id"], "title": p["name"], "price": {"amount": p["cents"], "currency": "USD"},
            "status": p["status"]}


OLD = [("Deprecation", "@1798761600"),  # 2027-01-01
       ("Sunset", "Thu, 01 Jul 2027 00:00:00 GMT"),
       ("Link", '</v2/products/1>; rel="successor-version"')]


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def do_GET(self):
        routes = {"/v1/products/1": (v1, OLD), "/v2/products/1": (v2, [])}
        status, media, body, headers = 404, "application/problem+json", {"title": "Not Found", "status": 404}, []
        if self.path in routes:
            view, headers = routes[self.path]
            status, media, body = 200, "application/json", view(product)
        data = json.dumps(body).encode()
        self.send_response(status)
        self.send_header("Content-Type", media)
        self.send_header("Content-Length", str(len(data)))
        for name, value in headers:
            self.send_header(name, value)
        self.end_headers()
        self.wfile.write(data)


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

The `Server` and `Date` headers are omitted from the outputs.

## The model: a power socket

One more socket can be added to a house any day. Changing the shape of all sockets means old appliances stop plugging in. An API is such sockets for client programs.

```mermaid
flowchart TD
  C["change"] --> Q{"does an old client keep working?"}
  Q -->|"yes"| A["ship it in the same version"]
  Q -->|"no"| N["new version"] --> O["old one: deprecate, then remove"]
```

| Change | Breaks |
|---|---|
| a new optional response field | no, if the client ignores the unknown |
| a new address or optional parameter | no |
| removing or renaming a field | yes |
| changing the type or meaning of a field | yes |
| making a request parameter required | yes |
| tightening input validation | yes |
| a new `enum` value in a response | possibly |

## A tolerant client

The server added a `status` field. Two ways to parse the response:

```python
import json
from dataclasses import dataclass, fields


@dataclass
class Product:
    id: int
    name: str
    price: int


def strict(data):
    return Product(**data)


def tolerant(data):
    return Product(**{f.name: data[f.name] for f in fields(Product)})


response = json.loads('{"id": 1, "name": "sencha", "price": 700, "status": "in_stock"}')
for reader in (strict, tolerant):
    try:
        print(reader.__name__, reader(response))
    except TypeError as error:
        print(reader.__name__, "failed:", error)
```

```text
strict failed: Product.__init__() got an unexpected keyword argument 'status'
tolerant Product(id=1, name='sencha', price=700)
```

The first client fell over a change the server considered safe. The second takes only what it needs — this is a **tolerant reader**. The rule "unknown fields are ignored" is written into the contract.

## Two versions side by side

```bash
curl -i http://127.0.0.1:8765/v1/products/1
curl -i http://127.0.0.1:8765/v2/products/1
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 63
Deprecation: @1798761600
Sunset: Thu, 01 Jul 2027 00:00:00 GMT
Link: </v2/products/1>; rel="successor-version"

{"id": 1, "name": "sencha", "price": 700, "status": "in_stock"}
```

```text
HTTP/1.1 200 OK
Content-Type: application/json
Content-Length: 95

{"id": 1, "title": "sencha", "price": {"amount": 700, "currency": "USD"}, "status": "in_stock"}
```

Both versions are built from the same data by the functions `v1` and `v2`: the business logic is not duplicated.

## Announcing the departure

- `Deprecation` (RFC 9745) — the resource counts as deprecated from that moment; the value is `@` and Unix seconds, here 1 January 2027.
- `Sunset` (RFC 8594) — after that date the resource may stop responding; the value is an ordinary HTTP date.
- `Link` names the replacement.

The headers switch nothing off and few clients read them, so they are complemented by emails, documentation and measurement: who still calls `v1`. It is switched off when no calls remain or the date announced in advance has passed.

## Expand, then contract

Often a new version is not needed: `price_currency` is added next to `price`, clients are moved over, and only then the old one is removed. While both fields live, nothing breaks.

## When to use what

| Way | Example | Plus | Minus |
|---|---|---|---|
| path | `/v2/products` | visible, easy to route | a resource gets a second address |
| header | `API-Version: 2` | the address does not change | not visible in a link, needs `Vary` |
| content type | `Accept: application/vnd.tea.v2+json` | plain HTTP means | harder for clients |
| parameter | `?version=2` | simple | easy to forget, mixes with filters |
| no versions | compatible changes only | one code base | needs discipline |

## Try it yourself

<details>
<summary>Request /v3/products/1.</summary>

`404`: there is no such version.

</details>

<details>
<summary>Remove price from the response string in the script. What happens?</summary>

`tolerant` raises `KeyError`: tolerance does not save from a removed field. Removal breaks.

</details>

<details>
<summary>Add a currency field to v1. Is a new version needed?</summary>

No, an addition is compatible — provided clients ignore the unknown.

</details>

## Beginner mistakes

- ❌ A field renamed "for beauty" → ✅ keep it or add a new one beside it.
- ❌ A new version for every release → ✅ rarely and in big steps.
- ❌ Switched off by the calendar without looking at traffic → ✅ measure and warn.
- ❌ The meaning of a field changed under the same name → ✅ this is the least visible breakage.

## Summary

- Adding is usually compatible, removing and changing are not.
- A client takes what it needs and skips the rest.
- `Deprecation` and `Sunset` announce the dates.
- A version is the last resort; "expand and contract" is often enough.

**Next:** clients ask the API every five seconds whether an order has shipped. How the server reports by itself is in module [13 · Events and webhooks](../13-events-and-webhooks/basics.en.md).

## Related materials

- [Versioning and evolution of microservices](../../../microservices/modules/15-versioning-and-evolution/basics.en.md)

## Sources

- [RFC 9745: The Deprecation HTTP Response Header Field](https://www.rfc-editor.org/rfc/rfc9745.html)
- [RFC 8594: The Sunset HTTP Header Field](https://www.rfc-editor.org/rfc/rfc8594.html)
