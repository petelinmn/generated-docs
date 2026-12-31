---
title: "03 · Resources and URIs: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 03-resource-modeling
part: 1
tags: [rest, resource-modeling, uri, api-design]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 03 · Resources and URIs: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [02 · REST constraints](../02-rest-constraints/basics.en.md) · **Time:** ~1 h

## What this module is about

The [uniform interface](../02-rest-constraints/basics.en.md) requires a resource to have an address. The "Tea Stall" team has to decide what addresses products, orders and order cancellation will have. By the end of the module the reader can turn a task description into a list of resources and their URIs.

## Preparation

Save the server as `shop.py` and run `python shop.py`:

```python
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from urllib.parse import parse_qs, unquote, urlsplit

products = {"green-sencha": {"name": "Sencha", "category": "green"},
            "black-assam": {"name": "Assam", "category": "black"}}
orders = {17: {"id": 17, "customer": 5, "status": "new"},
          18: {"id": 18, "customer": 9, "status": "paid"}}


class Handler(BaseHTTPRequestHandler):
    protocol_version = "HTTP/1.1"

    def send_json(self, status, body, headers=()):
        data = json.dumps(body).encode()
        self.send_response(status)
        for name, value in headers:
            self.send_header(name, value)
        self.send_header("Content-Type", "application/json")
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def route(self):
        url = urlsplit(self.path)
        segments = [unquote(part) for part in url.path.split("/")[1:]]
        return segments, parse_qs(url.query)

    def do_GET(self):
        match self.route():
            case ["products"], query:
                wanted = query.get("category")
                self.send_json(200, [p for p in products.values() if not wanted or p["category"] in wanted])
            case ["products", slug], _ if slug in products:
                self.send_json(200, products[slug])
            case ["orders", number], _ if number.isdigit() and int(number) in orders:
                self.send_json(200, orders[int(number)])
            case ["customers", customer, "orders"], _ if customer.isdigit():
                self.send_json(200, [o for o in orders.values() if o["customer"] == int(customer)])
            case segments, _:
                self.send_json(404, {"error": "not found", "segments": segments})


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

## The model: the nouns of the domain

A **resource** is anything worth naming and referring to: a product, an order, a cart, a monthly report. It is not necessarily a table row: an "order cancellation" or a "search result" can be resources too.

```mermaid
flowchart TD
  R["/"] --> P["/products"] --> P1["/products/green-sencha"]
  R --> O["/orders"] --> O1["/orders/17"] --> OC["/orders/17/cancellation"]
  R --> C["/customers"] --> C1["/customers/5"] --> CO["/customers/5/orders"]
```

A **collection** is a set of resources of one kind, an **item** is one of them.

| Address | `GET` | `POST` | `PUT` | `DELETE` |
|---|---|---|---|---|
| `/products` | list | create a product | usually not | usually not |
| `/products/{id}` | a product | usually not | replace | remove |

Naming rules adopted by most APIs: nouns, plural for collections, lower case, words joined by a hyphen, no extensions such as `.json`. HTTP does not require this; what matters is that there is one rule.

## A collection and a filter

```bash
curl 'http://127.0.0.1:8765/products?category=green'
```

```text
[{"name": "Sencha", "category": "green"}]
```

```bash
curl http://127.0.0.1:8765/products/green-sencha
```

```text
{"name": "Sencha", "category": "green"}
```

The **path** names a resource. The **query string** — the part after `?` — refines which selection from it is wanted. That is why the category is in the query here: it is a filter, not a separate section of the catalogue. The server receives a repeated parameter as a list: `?category=green&category=black` returns both teas.

## Nested resources

```bash
curl http://127.0.0.1:8765/customers/5/orders
```

```text
[{"id": 17, "customer": 5, "status": "new"}]
```

The nesting reads as "the orders of customer 5". The order itself has a short address:

```bash
curl http://127.0.0.1:8765/orders/17
```

```text
{"id": 17, "customer": 5, "status": "new"}
```

An order has its own identifier, so the path `/customers/5/orders/17` adds nothing but forces the client to know the customer. A practical rule: nest when the child resource makes no sense without the parent, and do not go deeper than one level.

## Actions that do not look like CRUD

Cancelling an order is neither "deletion" nor merely writing a field. Three common solutions:

| Solution | Request | When |
|---|---|---|
| Change the state | `PATCH /orders/17` with `{"status": "cancelled"}` | the action is a simple field change |
| Create a subresource | `POST /orders/17/cancellation` | the action has its own data: reason, time, refund |
| A verb in the address | `POST /orders/17/cancel` | a command without its own data; a compromise with the style |

A subresource suits the shop: the cancellation can later be read together with the reason. `DELETE /orders/17` would mean the order no longer exists, but accounting needs it.

## When to use

| Address style | Strength | Weakness |
|---|---|---|
| Resources | cache, uniform methods, predictability | process-like actions require invention |
| RPC: `/cancelOrder` | names the operation directly | no common rules, everything through `POST` |
| [GraphQL](../../../graphql/overview.en.md): one address | the client describes the selection | caching by URI hardly works |

## Try it yourself

<details>
<summary>Request /products/ with a trailing slash — what comes back?</summary>

`404`. The segments are `["products", ""]`: for a URI this is a different address from `/products`. An API picks one form and keeps to it.

</details>

<details>
<summary>Request the orders of the non-existent customer 404 — which code is returned?</summary>

`200` and an empty list. The server does not check whether such a customer exists. Returning `404` is more correct: a non-existent customer has no collection of orders.

</details>

<details>
<summary>Request /Products — will the catalogue be found?</summary>

No: the path is case-sensitive.

</details>

## Beginner mistakes

- ❌ `/getProducts`, `/createOrder` → ✅ `GET /products`, `POST /orders`.
- ❌ `/customers/5/orders/17/items/2/product` → ✅ give the resource its own address.
- ❌ A filter in the path: `/products/green` next to `/products/green-sencha` → ✅ `?category=green`.
- ❌ Addresses after database tables: `/order_items_link` → ✅ resources of the domain.

## Summary

- Resources first, then methods.
- A collection is plural, an item is an identifier under it.
- The path names, the query string refines.
- An action with its own data is a subresource.
- Uniform naming rules matter more than the particular choice.

**Next:** the addresses are there; what remains is to choose the method and code precisely for every operation. That is the topic of [04 · Methods and status codes](../04-methods-and-status-codes/basics.en.md).

## Related materials

- [API design](../../../system-design/modules/05-api-design/basics.en.md)

## Sources

- [RFC 3986: URI](https://www.rfc-editor.org/rfc/rfc3986.html)
- [Microsoft: Web API design best practices](https://learn.microsoft.com/azure/architecture/best-practices/api-design)
