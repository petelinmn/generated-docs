---
title: "02 · REST constraints: basics"
lang: en
track: rest
kind: module
doc: basics
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# 02 · REST constraints: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [Exercises](exercises.en.md)

**Prerequisites:** [01 · HTTP for APIs](../01-http-basics/basics.en.md) · **Time:** ~1 h

## What this module is about

The [previous module](../01-http-basics/basics.en.md) provided the words of HTTP: methods, codes, headers. They can build a convenient API, or one where everything goes through a single `POST` and the server remembers which step each client is on. The module goes through the REST constraints on the example of an order in the "Tea Stall": what each requires and what it gives in return.

## Preparation

Save the server as `shop.py` and run `python shop.py`:

```python
import hashlib
import json
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer

products = {1: {"id": 1, "name": "Sencha", "price": 450}}
orders = {7: {"id": 7, "status": "new", "total": 900}}


def etag_of(data):
    return '"' + hashlib.sha256(data).hexdigest()[:12] + '"'


def order_view(order):
    links = {"self": {"href": f"/orders/{order['id']}"}}
    if order["status"] == "new":
        links["payment"] = {"href": f"/orders/{order['id']}/payment"}
        links["cancel"] = {"href": f"/orders/{order['id']}/cancellation"}
    return {**order, "_links": links}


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

    def send_cacheable(self, body, cache_control):
        etag = etag_of(json.dumps(body).encode())
        headers = [("Cache-Control", cache_control), ("ETag", etag)]
        if self.headers.get("If-None-Match") == etag:
            self.send_response(304)
            for name, value in headers:
                self.send_header(name, value)
            self.end_headers()
        else:
            self.send_json(200, body, headers)

    def do_GET(self):
        if self.path == "/products/1":
            self.send_cacheable(products[1], "max-age=60")
        elif self.path == "/orders/7":
            self.send_cacheable(order_view(orders[7]), "private, no-cache")
        else:
            self.send_json(404, {"error": "not found"})

    def do_POST(self):
        self.rfile.read(int(self.headers.get("Content-Length", 0)))
        if self.path != "/orders/7/payment":
            return self.send_json(404, {"error": "not found"})
        if orders[7]["status"] != "new":
            return self.send_json(409, {"error": "order is already " + orders[7]["status"]})
        orders[7]["status"] = "paid"
        self.send_json(200, order_view(orders[7]))


ThreadingHTTPServer(("127.0.0.1", 8765), Handler).serve_forever()
```

## The model: what is forbidden and what is gained

An **architectural style** is a set of constraints a system follows. **REST** (Representational State Transfer) is the style the Web is built by.

| Constraint | Requirement | What it gives |
|---|---|---|
| Client–server | the interface is separated from storage | the parts evolve independently |
| Stateless | a request is understood without memory of past ones | any server of a group handles any request |
| Cache | a response is marked cacheable or not | fewer requests and less latency |
| Uniform interface | the same rules for all resources | common clients, proxies, tools |
| Layers | the client does not know how many intermediaries are on the way | a cache, gateway or balancer can be added |
| Code on demand | the server may send executable code | optional; this is how JavaScript works in a browser |

```mermaid
flowchart LR
  C["client"] --> P["cache / gateway"] --> S1["server 1"]
  P --> S2["server 2"]
  S1 --> D[("database")]
  S2 --> D
```

## Statelessness

**Session state** is what the server remembers about the conversation with a particular client: "they have chosen products and are now paying". REST requires that there be none: the request `POST /orders/7/payment` names the order itself, and the credentials come in a header.

This does not mean the server stores nothing. An order and its status are **resource state**, it lives in a database and is available to all servers. Without a session the server can be restarted or another one added, and the client will not notice.

## Cache

```bash
curl -i http://127.0.0.1:8765/products/1
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: max-age=60
ETag: "e0189dc13bfd"
Content-Type: application/json
Content-Length: 41

{"id": 1, "name": "Sencha", "price": 450}
```

`Cache-Control: max-age=60` allows using the copy for 60 seconds without contacting the server. `ETag` is a mark of the representation version. When the copy is stale, the client asks whether anything has changed:

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "e0189dc13bfd"'
```

```text
HTTP/1.1 304 Not Modified
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: max-age=60
ETag: "e0189dc13bfd"
```

`304` arrives without a body: the client's copy is good. The server still handled the request but did not transfer the data.

## Uniform interface and links

The uniform interface consists of four rules: a resource has a URI; the client works with it through representations; a message describes itself (method, type, cache rules); the server suggests the next steps with links. The last one is called **HATEOAS** (hypermedia as the engine of application state).

```bash
curl -i http://127.0.0.1:8765/orders/7
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Cache-Control: private, no-cache
ETag: "ef34a0904b66"
Content-Type: application/json
Content-Length: 171

{"id": 7, "status": "new", "total": 900, "_links": {"self": {"href": "/orders/7"}, "payment": {"href": "/orders/7/payment"}, "cancel": {"href": "/orders/7/cancellation"}}}
```

A new order can be paid or cancelled — the links say so. After payment:

```bash
curl -i -X POST http://127.0.0.1:8765/orders/7/payment
```

```text
HTTP/1.1 200 OK
Server: BaseHTTP/0.6 Python/3.13.7
Date: Thu, 31 Dec 2026 13:58:17 GMT
Content-Type: application/json
Content-Length: 84

{"id": 7, "status": "paid", "total": 900, "_links": {"self": {"href": "/orders/7"}}}
```

The `payment` and `cancel` links have disappeared. The client does not need to duplicate the rule "only a new order can be paid": it shows the button if the link is there. A repeated payment is still checked by the server and gives `409 Conflict`.

## When to use

| Approach | What it keeps | When to take it |
|---|---|---|
| Full REST, with links | independent evolution of client and server | public long-lived APIs |
| An HTTP API with resources and no links | cache, clear methods and codes | most application APIs |
| RPC over HTTP ([gRPC](../../../grpc-and-protobuf/overview.en.md)) | a strict contract, speed | internal calls |
| [GraphQL](../../../graphql/overview.en.md) | flexible selection | complex client screens |

Many APIs that call themselves REST return no links. It is a workable choice, but it does not make the client independent of the address structure.

## Try it yourself

<details>
<summary>Restart the server after payment and request the order again — what changes?</summary>

The order is `new` again: resource state is kept in memory. Having no session state does not replace a database.

</details>

<details>
<summary>Send If-None-Match with the old order mark after payment — what is the response?</summary>

`200` with a new body and a new `ETag`: the representation has changed.

</details>

<details>
<summary>What changes for the client if a second such server is put behind a balancer?</summary>

Requests without a session go to any server. But this learning server keeps data in memory, so the copies will diverge: resource state has to be moved to a shared storage.

</details>

## Beginner mistakes

- ❌ Calling any JSON over HTTP REST → ✅ name things precisely: HTTP API, REST.
- ❌ Keeping the client's "current step" in server memory → ✅ pass identifiers in the request and keep the status in the resource.
- ❌ Not setting `Cache-Control` → ✅ state it explicitly: otherwise caches apply their own heuristics.
- ❌ Taking `no-cache` for a ban on caching → ✅ the ban is `no-store`.

## Summary

- REST is constraints, each of which buys a property of the system.
- A session is not kept on the server; resource state is.
- `Cache-Control` governs freshness, `ETag` revalidation.
- Links in a response tell the client what can be done now.

**Next:** the uniform interface requires resources with addresses. How to choose them is in [03 · Resources and URIs](../03-resource-modeling/basics.en.md).

## Related materials

- [REST architecture](../../../software-design/modules/15-rest-architecture/basics.en.md)
- [Caching in HTTP](../../../networks/modules/05-http/overview.en.md)

## Sources

- [R. Fielding, chapter 5: REST](https://roy.gbiv.com/pubs/dissertation/rest_arch_style.htm)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111.html)
