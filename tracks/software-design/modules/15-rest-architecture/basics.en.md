---
title: "REST as an architectural style: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-24
---

# REST as an architectural style: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../../../networks/modules/05-http/overview.en.md) · **Time:** ~2 h

## What this module is about

The word REST often means "any HTTP API" but it has a precise meaning: a style with constraints thanks to which a system scales and evolves for decades like the Web. The module analyzes Fielding's constraints, the Richardson maturity model, resource modeling, methods and status codes; the through scenario on orders shows creating a resource, a conditional request with `ETag`, idempotency of `PUT` and `DELETE` and protection from a lost update. It builds on the principle "dependence on abstractions" from [module 01](../01-solid/basics.en.md) and on the layers from [module 10](../10-architectural-patterns/basics.en.md): a REST interface is an outer adapter over use cases; the HTTP protocol is described in the [Networks track](../../../networks/modules/05-http/overview.en.md).

By the end of the module the reader can:

- name the constraints of REST and the price of each;
- choose a method and a status code for an operation;
- use `ETag` for caching and protection from a lost update;
- tell idempotent methods from non-idempotent ones.

## Why it matters

The word "REST" is used for any HTTP API, but it has a precise meaning: a style whose constraints are chosen so that a system scales and evolves for decades, like the Web. Understanding the constraints helps with decisions: when to cache, where to keep state, what to do with a long operation and how to change an API without breaking clients.

## Fielding's constraints

Roy Fielding's dissertation (2000) derives REST by starting from an "empty" style and adding constraints one at a time. Each costs something and gives something:

| Constraint | Meaning | What it gives | What we pay |
|---|---|---|---|
| Client-server | the interface is separated from storage and logic | client and server evolve independently | network calls |
| Statelessness | each request contains everything needed; the server keeps no session between requests | scalability (any instance can serve any request), simple fault tolerance | repeated transfer of context (tokens, parameters) |
| Caching | a response is labeled cacheable or not | less traffic and latency | a stale copy is possible |
| Uniform interface | the same rules for working with all resources | simplicity, universal clients and intermediaries | exchange less "tailored" to the task |
| Layered system | a client does not know whether it talks to the server or a proxy | load balancers, caches, gateways without client changes | extra latency |
| Code on demand (optional) | the server may send code (for example scripts) | extending the client | less visibility for proxies |

The **uniform interface** has four parts: (1) identification of resources (each has its own address); (2) manipulation of resources through **representations** (a client gets not "the order itself" but its JSON or XML and sends a representation back); (3) self-descriptive messages (method, status, headers and content type are enough to understand a message); (4) hypermedia as the engine of application state, covered in the [advanced theory](advanced.en.md).

## The Richardson maturity model

Leonard Richardson proposed (and Martin Fowler popularized) a four-level scale for judging how much an API uses the capabilities of HTTP:

| Level | What it is | Example |
|---|---|---|
| 0 | one address, one method, the action inside the body (HTTP as a transport, "RPC over HTTP") | `POST /api` with `{"action": "getOrder"}` |
| 1 | resources: different entities have different addresses | `/orders/1`, `/orders/2` |
| 2 | HTTP methods used by meaning, and status codes | `GET`, `PUT`, `DELETE`; `404`, `409` |
| 3 | hypermedia: responses contain links to the permitted actions | `_links` in the response |

The model is descriptive, not normative; Fielding himself holds that an API without hypermedia cannot be called REST. In practice level 2 is used most often, and level 3 where independent evolution of clients is needed.

## Preparation: a server and client for experiments

All examples run on a tiny HTTP server from the Python standard library. The `start` function takes a route handler, and `call` makes a request and returns the status, headers and body:

```python
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer


def start(routes):
    """Run a tiny HTTP server; routes(method, path, headers, body) -> (status, headers, payload)."""
    class Handler(BaseHTTPRequestHandler):
        protocol_version = "HTTP/1.1"

        def handle_any(self):
            length = int(self.headers.get("Content-Length") or 0)
            body = json.loads(self.rfile.read(length)) if length else None
            status, headers, payload = routes(self.command, self.path, self.headers, body)
            data = b"" if payload is None else json.dumps(payload).encode()
            self.send_response(status)
            for name, value in headers.items():
                self.send_header(name, value)
            if status not in (204, 304):                   # these responses have no body
                self.send_header("Content-Length", str(len(data)))
            self.end_headers()
            if status not in (204, 304):
                self.wfile.write(data)

        do_GET = do_POST = do_PUT = do_PATCH = do_DELETE = handle_any

        def log_message(self, *args):
            pass

    server = ThreadingHTTPServer(("127.0.0.1", 0), Handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server


def call(server, method, path, body=None, headers=None):
    """Return (status, response headers with lower-case names, parsed JSON or None)."""
    conn = http.client.HTTPConnection("127.0.0.1", server.server_address[1])
    data = None if body is None else json.dumps(body)
    sent = dict(headers or {})
    if data is not None:
        sent["Content-Type"] = "application/json"
    conn.request(method, path, body=data, headers=sent)
    resp = conn.getresponse()
    raw = resp.read()
    result = (resp.status, {k.lower(): v for k, v in resp.getheaders()}, json.loads(raw) if raw else None)
    conn.close()
    return result
```

Now let us compare levels 0 and 2. In the first, the "not found" error rides inside a `200 OK` response, and a cache, proxy or monitoring will not see it; in the second the status code reports the outcome itself:

```python
orders = {1: {"id": 1, "total": 40}}


def level0(method, path, headers, body):
    # one URL, one verb; the real operation and even errors travel inside the body
    if body["action"] == "getOrder":
        order = orders.get(body["id"])
        return 200, {}, {"ok": bool(order), "order": order, "error": None if order else "not found"}
    return 200, {}, {"ok": False, "error": "unknown action"}


def level2(method, path, headers, body):
    # resources in the URL, the method says what to do, the status code says what happened
    if method == "GET" and path.startswith("/orders/"):
        order = orders.get(int(path.rsplit("/", 1)[1]))
        return (200, {}, order) if order else (404, {}, {"error": "not found"})
    return 405, {"Allow": "GET"}, None


rpc, rest = start(level0), start(level2)
print(call(rpc, "POST", "/api", {"action": "getOrder", "id": 99})[::2])
print(call(rest, "GET", "/orders/99")[::2])
print(call(rest, "GET", "/orders/1")[::2])
rpc.shutdown(); rest.shutdown()
```

```text
(200, {'ok': False, 'order': None, 'error': 'not found'})
(404, {'error': 'not found'})
(200, {'id': 1, 'total': 40})
```

## Modeling resources

A resource is a concept of the domain that has an address. The rules that work most often:

- **Plural nouns** for collections: `/orders`, `/orders/42`, not `/getOrder` and not `/createOrder`.
- Nesting expresses ownership, but only briefly: `/orders/42/items` is acceptable, deeper than two levels is inconvenient; separate entities get their own address.
- **The method says what to do, the address says to what:** `GET` reads, `POST` creates in a collection, `PUT` replaces a resource entirely, `DELETE` deletes.
- Actions that do not reduce to CRUD are expressed as a sub-resource or a state: `POST /orders/42/payment`, `POST /orders/42/cancellation`.
- The identifier does not depend on the representation: `/orders/42`, not `/orders/42.json`; the format is chosen with the `Accept` header.

A small "order" API built from these rules. Creation answers `201 Created` with a `Location` header, an unsupported method `405 Method Not Allowed` with an `Allow` header, and deletion `204 No Content`:

```python
orders, next_id = {}, 1


def routes(method, path, headers, body):
    global next_id
    parts = path.strip("/").split("/")
    if parts[0] != "orders" or len(parts) > 2:
        return 404, {}, {"error": "no such resource"}
    if len(parts) == 1:                                           # the collection /orders
        if method == "POST":
            order = {"id": next_id, **body}
            orders[next_id] = order
            next_id += 1
            return 201, {"Location": f"/orders/{order['id']}"}, order   # 201 + Location of the new resource
        if method == "GET":
            return 200, {}, list(orders.values())
        return 405, {"Allow": "GET, POST"}, None
    order = orders.get(int(parts[1]))                              # an item /orders/{id}
    if order is None:
        return 404, {}, {"error": "order not found"}
    if method == "GET":
        return 200, {}, order
    if method == "PUT":
        orders[order["id"]] = {"id": order["id"], **body}          # full replacement
        return 200, {}, orders[order["id"]]
    if method == "DELETE":
        del orders[order["id"]]
        return 204, {}, None
    return 405, {"Allow": "GET, PUT, DELETE"}, None


server = start(routes)
status, headers, body = call(server, "POST", "/orders", {"item": "book", "qty": 2})
print(status, headers["location"], body)
print(call(server, "GET", headers["location"])[::2])
print(call(server, "PUT", "/orders/1", {"item": "book", "qty": 3})[::2])
status, headers, _ = call(server, "PATCH", "/orders/1", {"qty": 1})
print(status, headers["allow"])
print(call(server, "DELETE", "/orders/1")[0])
print(call(server, "GET", "/orders/1")[::2])
server.shutdown()
```

```text
201 /orders/1 {'id': 1, 'item': 'book', 'qty': 2}
(200, {'id': 1, 'item': 'book', 'qty': 2})
(200, {'id': 1, 'item': 'book', 'qty': 3})
405 GET, PUT, DELETE
204
(404, {'error': 'order not found'})
```

## Methods and status codes: the minimum

- `GET` is safe (changes no state) and idempotent; `PUT` and `DELETE` are idempotent (a repeat gives the same state); `POST` is not.
- Success: `200 OK`, `201 Created` (+ `Location`), `204 No Content`.
- Client error: `400` (the request is not understood), `401` (not authenticated), `403` (no permission), `404` (not found), `409` (a state conflict), `422` (syntactically valid but not accepted).
- Server error: `500`, `503`.
- The status must reflect the outcome, not "200 anyway and an `ok` field in the body" (level 0).

## Beginner mistakes

- ❌ Verbs in addresses (`/getUsers`, `/deleteOrder`) → ✅ nouns and methods.
- ❌ `200 OK` for any error with the code inside the body → ✅ real status codes.
- ❌ Keeping a session on the server and requiring sticky routing → ✅ state in the request (a token) or in a shared store.
- ❌ A `GET` that changes data → ✅ changes only through `POST`, `PUT`, `PATCH`, `DELETE`.
- ❌ Inventing non-standard methods and codes → ✅ use standard ones and describe details in the error body.

## An analogy: post office boxes

Each box has an address (a resource), the letter inside is a representation of the resource and the set of actions is the same for all boxes: look, put in, replace, remove (a uniform interface). The postman does not have to remember previous visitors — everything needed is written on the envelope (statelessness). The stamp "unchanged since last time" allows not rereading the letter (a cache and `ETag`).

```mermaid
sequenceDiagram
    participant C as client
    participant S as server
    C->>S: GET /orders/1
    S-->>C: 200 + ETag "ee00cd5d"
    C->>S: GET /orders/1 (If-None-Match)
    S-->>C: 304 Not Modified
    C->>S: PUT /orders/1 (If-Match stale)
    S-->>C: 412 Precondition Failed
```

## A scenario: the order resource

The function `routes(method, path, headers, body)` is a handler in a pure form: it accepts a request and returns a status, headers and a body. It can be called directly or connected to the server `start` from the "Preparation" section. `POST /orders` creates an order and returns `201` with `Location`, `GET` gives an `ETag` and answers `304` to a conditional request, `PUT` replaces the resource entirely and checks `If-Match`, `DELETE` deletes. The script `rest.py` uses only the standard library (Python 3.13):

```python
import hashlib
import json

orders = {1: {"id": 1, "total": 40, "status": "new"}}
next_id = [2]

def etag(order):
    return '"' + hashlib.sha256(json.dumps(order, sort_keys=True).encode()).hexdigest()[:8] + '"'

def routes(method, path, headers, body):
    """Pure handler: (method, path, headers, body) -> (status, headers, payload)."""
    if path == "/orders" and method == "POST":
        order = {"id": next_id[0], **body, "status": "new"}
        orders[order["id"]] = order
        next_id[0] += 1
        return 201, {"Location": f"/orders/{order['id']}"}, order
    if path.startswith("/orders/"):
        oid = int(path.rsplit("/", 1)[1])
        order = orders.get(oid)
        if order is None:
            return 404, {}, {"error": "order not found"}
        if method == "GET":
            tag = etag(order)
            if headers.get("If-None-Match") == tag:
                return 304, {"ETag": tag}, None          # cache is still valid
            return 200, {"ETag": tag, "Cache-Control": "max-age=60"}, order
        if method == "PUT":
            if headers.get("If-Match") not in (None, etag(order)):
                return 412, {}, {"error": "changed by someone else"}
            orders[oid] = {"id": oid, **body}            # replace: repeat gives same state
            return 200, {"ETag": etag(orders[oid])}, orders[oid]
        if method == "DELETE":
            del orders[oid]
            return 204, {}, None
    return 405, {"Allow": "GET, POST, PUT, DELETE"}, None

s, h, b = routes("POST", "/orders", {}, {"total": 25})
print("create:", s, h["Location"])
s, h1, b = routes("GET", "/orders/1", {}, None)
print("get:", s, h1)
s, _, _ = routes("GET", "/orders/1", {"If-None-Match": h1["ETag"]}, None)
print("revalidate:", s)
s1 = routes("PUT", "/orders/1", {}, {"total": 50, "status": "paid"})[0]
s2 = routes("PUT", "/orders/1", {}, {"total": 50, "status": "paid"})[0]
print("put twice:", s1, s2, "| orders:", len(orders))
print("stale put:", routes("PUT", "/orders/1", {"If-Match": h1["ETag"]}, {"total": 1})[0])
print("delete twice:", routes("DELETE", "/orders/1", {}, None)[0], routes("DELETE", "/orders/1", {}, None)[0])
print("bad method:", routes("PATCH", "/orders", {}, {})[0])
```

```text
create: 201 /orders/2
get: 200 {'ETag': '"ee00cd5d"', 'Cache-Control': 'max-age=60'}
revalidate: 304
put twice: 200 200 | orders: 2
stale put: 412
delete twice: 204 404
bad method: 405
```

### Walkthrough

- Creation: `POST` returned `201` and the address of the new resource in `Location` (`/orders/2`). Repeating `POST` would create one more order: the method is not idempotent.
- Cache: the first `GET` returned `200` with `ETag` and `Cache-Control: max-age=60`; the repeated request with `If-None-Match` received `304` without a body — the client uses its copy. The body is not transferred again, saving traffic.
- Idempotency: two identical `PUT` give `200` and `200` and the same state; two `DELETE` give `204` and `404` but the state is also the same (the resource is absent). Idempotency is a property of the final state and not of the response code so repeating such requests after a failure is safe.
- The lost update: `PUT` with a stale `If-Match` is rejected with `412` — the client sees that the resource changed and must reread it. A forbidden method gives `405` with the header `Allow`.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| REST (resources and HTTP) | a public API, caching, many clients | command-like actions without a resource: RPC |
| RPC (gRPC, JSON-RPC) | internal calls between services, strict schemas | a public API for browsers and caches |
| GraphQL | the client needs different slices of data | simple resources, HTTP caching matters |
| events and a queue | asynchronous processes | an immediate answer to a request |

Comparison: at level 2 by Richardson (resources, methods, codes) most "REST" APIs work; level 3 (hypermedia) is rare. Designing an API from the point of view of a system is in [API design](../../../system-design/modules/05-api-design/overview.en.md).

## Try it yourself

1. Call `POST /orders` twice with the same body. Which identifiers result?
2. Send a `GET` with `If-None-Match: "x"` (a foreign tag). What is returned?
3. Why does `DELETE` return `404` the second time and the method is still considered idempotent?

<details>
<summary>Answers</summary>

1. `2` and `3`: each `POST` creates a new order. For protection from duplicates on a repeat the client sends an idempotency key.
2. `200` with a body: the tag did not match so the server considers the copy stale and returns the resource in full.
3. Idempotency is defined by the server state after a request and not by the response code: after the first and the second `DELETE` the resource is absent.

</details>

## Summary

- REST is a set of constraints and not just "JSON over HTTP": a uniform interface, statelessness, a cache, layers.
- A method and a status code carry meaning: an error in the body with `200` is not seen by caches and monitoring.
- `GET`, `PUT` and `DELETE` are idempotent and `POST` is not.
- `ETag` with `If-None-Match` and `If-Match` gives caching and protection from a lost update.

**Next:** the basics of REST are analyzed; hypermedia, API versioning and long operations are in the [advanced theory of the module](advanced.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../../../networks/modules/05-http/overview.en.md), [API design](../../../system-design/modules/05-api-design/overview.en.md), [architectural patterns](../10-architectural-patterns/overview.en.md)

## Sources

- [Fielding, Architectural Styles and the Design of Network-based Software Architectures, chapter 5: REST](https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm)
- [Fielding, REST APIs must be hypertext-driven](https://roy.gbiv.com/untangled/2008/rest-apis-must-be-hypertext-driven)
- [Fowler, Richardson Maturity Model](https://martinfowler.com/articles/richardsonMaturityModel.html)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
