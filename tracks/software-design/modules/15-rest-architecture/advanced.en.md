---
title: "REST as an architectural style: advanced theory"
lang: en
track: software-design
kind: module
doc: advanced
slug: 15-rest-architecture
part: 3
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST as an architectural style: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Preparation

The examples use the same small server and client as in the [basics](basics.en.md):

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

## Hypermedia and HATEOAS

**HATEOAS** (hypermedia as the engine of application state) is part of the uniform interface: a response contains not only data but **links to the actions that are permitted right now**. A client does not assemble addresses from documentation but follows the links in the response, like a person following the hyperlinks of a page. The server decides which actions are possible: a new order has `pay` and `cancel`, a paid one only `refund`:

```python
state = {"status": "new"}


def representation():
    links = {"self": {"href": "/orders/7"}}
    if state["status"] == "new":                      # the server decides which actions are possible now
        links["pay"] = {"href": "/orders/7/payment", "method": "POST"}
        links["cancel"] = {"href": "/orders/7", "method": "DELETE"}
    elif state["status"] == "paid":
        links["refund"] = {"href": "/orders/7/refund", "method": "POST"}
    return {"id": 7, "status": state["status"], "_links": links}


def routes(method, path, headers, body):
    if method == "GET" and path == "/orders/7":
        return 200, {}, representation()
    if method == "POST" and path == "/orders/7/payment" and state["status"] == "new":
        state["status"] = "paid"
        return 200, {}, representation()
    return 409, {}, {"error": f"not allowed in status {state['status']}"}


server = start(routes)
order = call(server, "GET", "/orders/7")[2]
print(sorted(order["_links"]))
link = order["_links"]["pay"]                        # the client follows a link, it does not build a URL
order = call(server, link["method"], link["href"])[2]
print(order["status"], sorted(order["_links"]))
print(call(server, "POST", "/orders/7/payment")[::2])   # a stale client tries to pay again
server.shutdown()
```

```text
['cancel', 'pay', 'self']
paid ['refund', 'self']
(409, {'error': 'not allowed in status paid'})
```

The client found the `pay` link in the response and followed it. After payment the `pay` and `cancel` links disappeared, and a repeated attempt by a "stale" client got `409 Conflict`. The transition rules stayed on the server, and the client does not have to copy them.

What this gives and what it costs:

- ✅ The server can change addresses and add transitions; a client that follows links will survive it.
- ✅ The logic of "can it be cancelled now" does not have to be duplicated in clients.
- ❌ Clients still have to know the **meaning** of links (for example `rel="pay"`), so agreed relation names (IANA link relations, RFC 8288) and documentation are needed.
- ❌ Responses are larger, and there are almost no universal clients for JSON without an agreed format (formats: HAL, JSON:API, Siren).
- A reasonable compromise: links for the states and actions reachable from the current one, plus permanent addresses of root collections.

## Caching

The "cacheability" constraint works through response headers ([RFC 9111](https://www.rfc-editor.org/rfc/rfc9111)). The main points of `Cache-Control`: `max-age=N` (the response is fresh for N seconds), `no-cache` (may be stored, but the server must be asked before each use), `no-store` (do not store at all), `private` / `public` (whether it may be stored in a shared cache). A simplified model of a cache's decision:

```python
def cache_decision(response_headers, age_seconds):
    """What a cache may do with a stored response (simplified from RFC 9111)."""
    directives = {d.strip().split("=")[0]: d.strip().partition("=")[2]
                  for d in response_headers.get("Cache-Control", "").split(",") if d.strip()}
    if "no-store" in directives:
        return "do not store"
    if "no-cache" in directives:
        return "store, but revalidate before every use"
    if "max-age" in directives:
        lifetime = int(directives["max-age"])
        if age_seconds < lifetime:
            return f"fresh: serve from cache ({lifetime - age_seconds} s left)"
        return "stale: revalidate with If-None-Match" if "ETag" in response_headers else "stale: fetch again"
    return "no explicit lifetime: heuristics may apply"


h = {"Cache-Control": "max-age=60", "ETag": '"v1"'}
print(cache_decision(h, 10))
print(cache_decision(h, 90))
print(cache_decision({"Cache-Control": "no-cache", "ETag": '"v1"'}, 5))
print(cache_decision({"Cache-Control": "no-store"}, 5))
print(cache_decision({"Cache-Control": "max-age=60"}, 90))
```

```text
fresh: serve from cache (50 s left)
stale: revalidate with If-None-Match
store, but revalidate before every use
do not store
stale: fetch again
```

A fresh response is served without contacting the server; a stale one with an `ETag` can be **validated** with a cheap conditional request. The difference between `no-cache` and `no-store` is often confused: the first is about validation before use, the second about a ban on storing.

## Conditional requests: ETag

`ETag` is a "fingerprint" of a representation's version. The client sends it back in headers:

- `If-None-Match: "tag"` on `GET`: if the version has not changed, the server answers `304 Not Modified` with no body, and the client takes the copy from its cache;
- `If-Match: "tag"` on `PUT`/`DELETE`: the operation is performed only if the resource has not changed since it was read. This is **optimistic concurrency**: if the version is stale, the server answers `412 Precondition Failed`, and if the header is absent altogether and the server requires it, `428 Precondition Required`.

```python
import hashlib

doc = {"id": 1, "title": "draft"}


def etag(obj):
    canonical = json.dumps(obj, sort_keys=True, separators=(",", ":"))     # same content, same bytes
    return '"' + hashlib.sha256(canonical.encode()).hexdigest()[:12] + '"'


def routes(method, path, headers, body):
    global doc
    if method == "GET":
        if headers.get("If-None-Match") == etag(doc):
            return 304, {"ETag": etag(doc)}, None                      # nothing changed: no body
        return 200, {"ETag": etag(doc), "Cache-Control": "no-cache"}, doc
    if method == "PUT":
        match = headers.get("If-Match")
        if match is None:
            return 428, {}, {"error": "If-Match is required"}          # Precondition Required
        if match != etag(doc):
            return 412, {"ETag": etag(doc)}, {"error": "the document changed"}   # Precondition Failed
        doc = {"id": 1, **body}
        return 200, {"ETag": etag(doc)}, doc


server = start(routes)
status, headers, body = call(server, "GET", "/doc")
tag = headers["etag"]
print(status, tag, headers["cache-control"])
print(call(server, "GET", "/doc", headers={"If-None-Match": tag})[::2])
print(call(server, "PUT", "/doc", {"title": "mine"})[::2])
print(call(server, "PUT", "/doc", {"title": "mine"}, {"If-Match": tag})[0])
print(call(server, "PUT", "/doc", {"title": "stale writer"}, {"If-Match": tag})[::2])   # old tag
server.shutdown()
```

```text
200 "fd8630ae4935" no-cache
(304, None)
(428, {'error': 'If-Match is required'})
200
(412, {'error': 'the document changed'})
```

The first `PUT` without `If-Match` was rejected (428), the second with the current tag was accepted, and the third with an already stale tag got `412`: the competing writer did not overwrite someone else's change. The same technique solves the "lost update" problem without locks (compare optimistic locking in [data access patterns](../09-data-access-patterns/overview.en.md)). More on API concurrency and idempotency in [API design](../../../system-design/modules/05-api-design/advanced.en.md).

## Long-running operations

If an operation does not fit in the time of an ordinary request (a report, video processing, a payment with an external system), it is not held on an open connection. The server **accepts** the work and immediately answers `202 Accepted` with the address of an **operation resource**; the client polls it, obeying `Retry-After`, and on completion gets a `303 See Other` redirect to the result:

```mermaid
sequenceDiagram
    participant C as Client
    participant S as Server
    C->>S: POST /reports
    S-->>C: 202 Accepted, Location: /operations/1, Retry-After: 1
    C->>S: GET /operations/1
    S-->>C: 200 running, 40%
    C->>S: GET /operations/1
    S-->>C: 303 See Other, Location: /reports/1
    C->>S: GET /reports/1
    S-->>C: 200 the finished report
```

```python
jobs = {}


def routes(method, path, headers, body):
    if method == "POST" and path == "/reports":
        job_id = len(jobs) + 1
        jobs[job_id] = {"polls": 0}
        # the work was accepted, not done: point the client to a status resource
        return 202, {"Location": f"/operations/{job_id}", "Retry-After": "1"}, None
    if method == "GET" and path.startswith("/operations/"):
        job = jobs[int(path.rsplit("/", 1)[1])]
        job["polls"] += 1
        if job["polls"] < 3:                                           # still running
            return 200, {"Retry-After": "1"}, {"status": "running", "percent": job["polls"] * 40}
        return 303, {"Location": "/reports/1"}, None                  # done: See Other -> the result
    if method == "GET" and path == "/reports/1":
        return 200, {}, {"id": 1, "rows": 1204}
    return 404, {}, None


server = start(routes)
status, headers, _ = call(server, "POST", "/reports", {"year": 2026})
print(status, headers["location"], headers["retry-after"])
location = headers["location"]
while True:
    status, headers, body = call(server, "GET", location)
    print(status, body)
    if status != 200:
        break
print(call(server, "GET", headers["location"])[::2])
server.shutdown()
```

```text
202 /operations/1 1
200 {'status': 'running', 'percent': 40}
200 {'status': 'running', 'percent': 80}
303 None
(200, {'id': 1, 'rows': 1204})
```

Additionally an operation can be cancelled (`DELETE /operations/1`), and the status can carry a link to the result instead of a `303` if redirects are inconvenient for clients. The result has to be kept until the client collects it, and operation lifetime should be limited. If it matters that the client not poll, use webhooks or events (see [messaging](../../../system-design/modules/08-messaging-and-events/overview.en.md)).

## Versioning and evolution

The best way to version is **not to break the contract**. Compatible changes are adding optional fields and new resources; incompatible ones are removing or renaming a field, changing a type, tightening validation. Clients should be "tolerant readers": take only the fields they need and ignore the rest:

```python
def breaking_changes(old, new):
    """Compare two response schemas {field: (type, required)}; return what breaks existing clients."""
    problems = []
    for field, (type_, required) in old.items():
        if field not in new:
            problems.append(f"removed field '{field}'")
        elif new[field][0] != type_:
            problems.append(f"'{field}' changed type {type_} -> {new[field][0]}")
    return problems


v1 = {"id": ("int", True), "price": ("number", True), "note": ("string", False)}
v2_additive = {**v1, "currency": ("string", False)}                  # a new optional field
v2_breaking = {"id": ("int", True), "price": ("object", True)}       # a field removed, a type changed
print(breaking_changes(v1, v2_additive))
print(breaking_changes(v1, v2_breaking))


def tolerant_reader(payload):
    """Take only what you need; ignore the rest, so additive changes do not break you."""
    return payload["id"], payload["price"]


print(tolerant_reader({"id": 1, "price": 40, "currency": "EUR", "new_field": [1, 2]}))
```

```text
[]
["'price' changed type number -> object", "removed field 'note'"]
(1, 40)
```

When breaking is unavoidable, the version is expressed:

- **in the address** (`/v2/orders`): simple and visible, but formally these are different resources;
- **in the content type** (`Accept: application/vnd.shop.v2+json`): the resource address is permanent, the version is a property of the representation; the server chooses the representation (**content negotiation**), and caches must take the `Vary: Accept` header into account;
- **in a parameter or header**: simpler for clients, worse for caches.

Deprecation is announced in advance: the `Deprecation` header ([RFC 9745](https://www.rfc-editor.org/rfc/rfc9745)) says a resource has been declared deprecated, and `Sunset` ([RFC 8594](https://www.rfc-editor.org/rfc/rfc8594)) says when it will be switched off:

```python
import calendar
import time
from email.utils import formatdate

V1 = "application/vnd.shop.v1+json"
V2 = "application/vnd.shop.v2+json"
SUNSET = calendar.timegm((2027, 6, 30, 0, 0, 0))             # when v1 will be switched off


def routes(method, path, headers, body):
    accept = headers.get("Accept", V2)
    common = {"Vary": "Accept"}                               # caches must key the response by Accept
    if accept == V2:
        return 200, {**common, "Content-Type": V2}, {"id": 1, "price": {"amount": 40, "currency": "EUR"}}
    if accept == V1:
        return 200, {**common, "Content-Type": V1,
                     "Deprecation": f"@{calendar.timegm((2026, 6, 30, 0, 0, 0))}",      # RFC 9745
                     "Sunset": formatdate(SUNSET, usegmt=True)}, {"id": 1, "price": 40}  # RFC 8594
    return 406, {}, {"error": "supported: " + ", ".join((V1, V2))}


server = start(routes)
for accept in (V2, V1, "application/xml"):
    status, headers, body = call(server, "GET", "/orders/1", headers={"Accept": accept})
    print(status, headers.get("content-type"), body)
status, headers, _ = call(server, "GET", "/orders/1", headers={"Accept": V1})
print(headers["deprecation"], "|", headers["sunset"])
server.shutdown()
```

```text
200 application/vnd.shop.v2+json {'id': 1, 'price': {'amount': 40, 'currency': 'EUR'}}
200 application/vnd.shop.v1+json {'id': 1, 'price': 40}
406 None {'error': 'supported: application/vnd.shop.v1+json, application/vnd.shop.v2+json'}
@1782777600 | Wed, 30 Jun 2027 00:00:00 GMT
```

The `Deprecation` value is a date in the structured fields format (`@` and Unix seconds), `Sunset` is an ordinary HTTP date; the sunset time cannot be earlier than the deprecation time. A request for an unsupported type got `406 Not Acceptable` with a list of supported ones.

## Best practices

- Design resources by the domain, not by database tables; [DTOs](../09-data-access-patterns/overview.en.md) separate representation from the model.
- Allow caching explicitly: `no-cache` with `ETag` for mutable data, a long `max-age` for immutable data (versioned files).
- Require `If-Match` for changes wherever competing edits are possible.
- For long operations `202` + an operation resource instead of a long request.
- Change the contract only by adding; for incompatible changes announce `Deprecation` and `Sunset` in advance and measure who still uses the old version.

## Common mistakes

- ❌ `Cache-Control: no-cache` as "do not cache" → ✅ `no-store` forbids storing, `no-cache` requires validation.
- ❌ The response depends on a header (`Accept`, `Accept-Language`) but `Vary` is missing → ✅ a shared cache will serve someone else's representation.
- ❌ Removing a field "because nobody uses it" → ✅ measure usage first and announce deprecation.
- ❌ Holding a connection for 30 seconds until an operation finishes → ✅ `202` and polling.
- ❌ Building hypermedia but requiring clients to use hard-coded addresses → ✅ either real links or an honest level 2.

## Comparison with other technologies

- [ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.en.md) supports conditional requests and response caching through headers and middleware, but the semantics of `ETag`/`If-Match`, `202`/`Location` and versioning remain the designer's decisions.
- gRPC and GraphQL give up part of the uniform interface (caching by `GET`, resources in the address) in exchange for strict schemas and flexible selections.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [HTTP](../../../networks/modules/05-http/overview.en.md), [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 9110: HTTP Semantics (conditional requests, section 13)](https://www.rfc-editor.org/rfc/rfc9110#name-conditional-requests)
- [RFC 8288: Web Linking](https://www.rfc-editor.org/rfc/rfc8288)
- [RFC 9745: Deprecation HTTP Response Header Field](https://www.rfc-editor.org/rfc/rfc9745)
- [RFC 8594: The Sunset HTTP Header Field](https://www.rfc-editor.org/rfc/rfc8594)
- [RFC 6585: Additional HTTP Status Codes (428)](https://www.rfc-editor.org/rfc/rfc6585)
