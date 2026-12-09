---
title: "Exercises: REST as an architectural style"
lang: en
track: software-design
kind: module
doc: exercises
slug: 15-rest-architecture
part: 4
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# Exercises: REST as an architectural style

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

Exercises 2 and 3 need the server and client from the [basics](basics.en.md):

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

## 1. 🟢 A router with `405` and `Allow`

**Task:** for the resource table `/orders` (`GET`, `POST`), `/orders/{id}` (`GET`, `PUT`, `DELETE`) and `/orders/{id}/payment` (`POST`) write `dispatch(method, path)` that returns `404` for an unknown address, `405` with an `Allow` header for an unsupported method, and `200` otherwise.

**Expected result:**

```text
GET /orders/5 (200, {})
PATCH /orders/5 (405, {'Allow': 'DELETE, GET, PUT'})
GET /orders/5/payment (405, {'Allow': 'POST'})
GET /users (404, {})
```

<details><summary>Hint</summary>

First find the pattern by the address (the `{id}` part matches any segment), and only then check the method: if the pattern is found but the method is not in it, that is `405`, not `404`.

</details>

<details><summary>Solution</summary>

```python
ROUTES = {                                   # path pattern -> allowed methods
    "/orders": {"GET", "POST"},
    "/orders/{id}": {"GET", "PUT", "DELETE"},
    "/orders/{id}/payment": {"POST"},
}


def match(path):
    parts = path.strip("/").split("/")
    for pattern in ROUTES:
        pparts = pattern.strip("/").split("/")
        if len(parts) == len(pparts) and all(p == q or q == "{id}" for p, q in zip(parts, pparts)):
            return pattern
    return None


def dispatch(method, path):
    pattern = match(path)
    if pattern is None:
        return 404, {}
    allowed = ROUTES[pattern]
    if method not in allowed:                # the resource exists, the method does not: 405, not 404
        return 405, {"Allow": ", ".join(sorted(allowed))}
    return 200, {}


for method, path in [("GET", "/orders/5"), ("PATCH", "/orders/5"), ("GET", "/orders/5/payment"), ("GET", "/users")]:
    print(method, path, dispatch(method, path))
```

```text
GET /orders/5 (200, {})
PATCH /orders/5 (405, {'Allow': 'DELETE, GET, PUT'})
GET /orders/5/payment (405, {'Allow': 'POST'})
GET /users (404, {})
```

</details>

## 2. 🟡 A client with conditional requests

**Task:** write `ETagClient.get(path)`: it remembers the `ETag` and the response body, on a repeated request sends `If-None-Match`, and on `304` returns the stored copy. Test it on a server where the data changes after the second request; count how many bodies the server really sent.

**Expected result:**

```text
({'v': 1}, 'downloaded')
({'v': 1}, 'from cache')
({'v': 2}, 'downloaded')
2 bodies sent over the network
```

<details><summary>Hint</summary>

Keep a dictionary `path → (etag, body)`. If the response is `304` there is no body in it: return what is stored. If `200`, update the entry.

</details>

<details><summary>Solution</summary>

```python
import hashlib

data = {"v": 1}
network_bodies = []                             # bodies the server really sent


def etag():
    return '"' + hashlib.sha256(json.dumps(data, sort_keys=True).encode()).hexdigest()[:8] + '"'


def routes(method, path, headers, body):
    if headers.get("If-None-Match") == etag():
        return 304, {"ETag": etag()}, None
    network_bodies.append(dict(data))
    return 200, {"ETag": etag()}, data


class ETagClient:
    def __init__(self, server):
        self.server, self.cache = server, {}

    def get(self, path):
        headers = {}
        if path in self.cache:
            headers["If-None-Match"] = self.cache[path][0]     # revalidate instead of downloading again
        status, response_headers, body = call(self.server, "GET", path, headers=headers)
        if status == 304:
            return self.cache[path][1], "from cache"
        self.cache[path] = (response_headers["etag"], body)
        return body, "downloaded"


server = start(routes)
client = ETagClient(server)
print(client.get("/data"))
print(client.get("/data"))
data["v"] = 2
print(client.get("/data"))
print(len(network_bodies), "bodies sent over the network")
server.shutdown()
```

```text
({'v': 1}, 'downloaded')
({'v': 1}, 'from cache')
({'v': 2}, 'downloaded')
2 bodies sent over the network
```

</details>

## 3. 🔴 Polling a long operation with `Retry-After`

**Task:** write `wait_for(server, path, sleep, max_attempts)` that polls an operation resource, waits as many seconds as the server asks for in `Retry-After`, and returns the result when the status is `done`. The waiting is done by the passed function `sleep`, so the test does not really wait. Test it on a server that twice asks to wait 1 and 2 seconds.

**Expected result:**

```text
42 [1, 2]
```

<details><summary>Hint</summary>

Read the `retry-after` header of the response (1 by default), call `sleep(seconds)` between polls, and limit the number of attempts so as not to poll forever.

</details>

<details><summary>Solution</summary>

```python
replies = [(200, {"Retry-After": "1"}, {"status": "running"}),
           (200, {"Retry-After": "2"}, {"status": "running"}),
           (200, {}, {"status": "done", "result": 42})]


def routes(method, path, headers, body):
    return replies.pop(0)


def wait_for(server, path, sleep, max_attempts=10):
    for _ in range(max_attempts):
        status, headers, body = call(server, "GET", path)
        if body["status"] == "done":
            return body["result"]
        sleep(int(headers.get("retry-after", 1)))       # obey the server's hint, never poll in a tight loop
    raise TimeoutError("operation did not finish")


server = start(routes)
slept = []                                      # a fake sleep: the test stays fast and deterministic
print(wait_for(server, "/operations/1", slept.append), slept)
server.shutdown()
```

```text
42 [1, 2]
```

For a real client pass `time.sleep`, add an upper bound on the total time and an exponential pause if the server did not send `Retry-After`.

</details>
