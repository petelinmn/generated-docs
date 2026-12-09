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
updated: 2026-12-09
---

# REST as an architectural style: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../../../networks/modules/05-http/overview.en.md) · **Time:** ~2 h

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

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../../../networks/modules/05-http/overview.en.md), [API design](../../../system-design/modules/05-api-design/overview.en.md), [architectural patterns](../10-architectural-patterns/overview.en.md)

## Sources

- [Fielding, Architectural Styles and the Design of Network-based Software Architectures, chapter 5: REST](https://ics.uci.edu/~fielding/pubs/dissertation/rest_arch_style.htm)
- [Fielding, REST APIs must be hypertext-driven](https://roy.gbiv.com/untangled/2008/rest-apis-must-be-hypertext-driven)
- [Fowler, Richardson Maturity Model](https://martinfowler.com/articles/richardsonMaturityModel.html)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
