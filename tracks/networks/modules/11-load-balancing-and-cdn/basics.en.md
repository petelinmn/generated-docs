---
title: "Load balancing, proxies and CDN: basics"
lang: en
track: networks
kind: module
doc: basics
slug: 11-load-balancing-and-cdn
part: 1
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../05-http/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md) · **Time:** ~1.5 h

## Why this matters

If a service runs on one server, its capacity is limited by that server, and a server failure means downtime. Several servers solve both problems, but clients need one address and someone who distributes the requests and notices that a server has failed. That is what a load balancer does. Vertical and horizontal scaling in general are covered in [scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md); here we look at the network side.

## Distribution algorithms

| Algorithm | How it picks a server | When it fits |
|---|---|---|
| Round robin | servers in turn | uniform servers and requests |
| Weighted | the higher the weight, the more often | servers of different capacity |
| Least connections | the one with fewer active requests | requests of different duration |
| Client address hash (IP hash) | one client — one server | "stickiness" without cookies needed |
| Consistent hash | the key determines the server; when the pool changes, few keys move | caches, sharded stores ([advanced theory](advanced.en.md)) |

```python
import hashlib
from collections import Counter
from itertools import cycle

servers = ["a", "b", "c"]

# round robin: take servers in turn
rr = cycle(servers)
print(Counter(next(rr) for _ in range(9)))

# weighted round robin: a server with weight 3 gets three turns for one of the others
weighted = cycle([s for s, w in {"a": 3, "b": 1, "c": 1}.items() for _ in range(w)])
print(Counter(next(weighted) for _ in range(10)))

# least connections: send the request to the server with the fewest active requests
active = {"a": 5, "b": 2, "c": 7}
print(min(active, key=active.get))

# IP hash: the same client address always lands on the same server (while the pool is unchanged)
def by_ip(ip):
    return servers[int(hashlib.sha256(ip.encode()).hexdigest(), 16) % len(servers)]


print(by_ip("203.0.113.7") == by_ip("203.0.113.7"), by_ip("203.0.113.7") in servers)
```

```text
Counter({'a': 3, 'b': 3, 'c': 3})
Counter({'a': 6, 'b': 2, 'c': 2})
b
True True
```

Round robin gives three requests each; weighted with weights 3:1:1 gives six, two and two out of ten. Least connections picks server `b`, which has two active operations right now. The address hash always sends one client to the same server as long as the set of servers does not change.

## Health checks

The balancer periodically checks the servers: it opens a TCP connection (**L4 check**) or requests an address such as `/healthz` and expects `200` (**L7 check**). So that a single failure does not remove a server from the pool, thresholds are used: a server is considered failed after several failures in a row (`fall`) and returns after several successes in a row (`rise`):

```python
class HealthChecker:
    """A server leaves the pool after `fall` failed checks in a row and returns after `rise` good ones."""

    def __init__(self, fall=3, rise=2):
        self.fall, self.rise = fall, rise
        self.healthy, self.streak = True, 0

    def observe(self, ok):
        if ok == self.healthy:
            self.streak = 0                      # the result confirms the current state
            return self.healthy
        self.streak += 1
        if self.streak >= (self.rise if not self.healthy else self.fall):
            self.healthy, self.streak = ok, 0
        return self.healthy


checker = HealthChecker()
results = [True, False, False, True, False, False, False, True, True, True]
print([("up" if checker.observe(ok) else "down") for ok in results])
```

```text
['up', 'up', 'up', 'up', 'up', 'up', 'down', 'down', 'up', 'up']
```

Three failures in a row took the server out of the pool (the sixth check), and the return required two successful checks in a row. Isolated failures (the second and third checks) did not change the state.

## L4 and L7

A **layer 4** (L4) balancer works with TCP connections: it sees addresses and ports, picks a server and forwards bytes without parsing the protocol. It is fast and fits any protocol ([TLS](../06-tls/overview.en.md) passes straight through). A **layer 7** (L7) balancer reads the HTTP request and can choose a server by path, headers and cookie, terminate TLS, rewrite headers and retry failed requests. An L7 proxy on the standard library: it distributes requests for `/api/` between two servers round robin and adds the `X-Forwarded-For` header, and answers `404` for everything else; the decision by path is possible only because the proxy reads HTTP:

```python
import http.client
import json
import threading
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from itertools import cycle


def serve(handler):
    server = ThreadingHTTPServer(("127.0.0.1", 0), handler)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    return server


def make_backend(name):
    class Backend(BaseHTTPRequestHandler):
        def do_GET(self):
            body = json.dumps({"backend": name, "path": self.path,
                               "x_forwarded_for": self.headers.get("X-Forwarded-For")}).encode()
            self.send_response(200)
            self.send_header("Content-Length", str(len(body)))
            self.end_headers()
            self.wfile.write(body)

        def log_message(self, *args):
            pass
    return serve(Backend)


backends = [make_backend("one"), make_backend("two")]
pool = cycle(b.server_address[1] for b in backends)


class Proxy(BaseHTTPRequestHandler):
    """An L7 reverse proxy: it reads the HTTP request, so it can route by path and add headers."""

    def do_GET(self):
        if not self.path.startswith("/api/"):
            self.send_error(404)                           # a decision only an L7 balancer can make
            return
        conn = http.client.HTTPConnection("127.0.0.1", next(pool))
        conn.request("GET", self.path, headers={"X-Forwarded-For": self.client_address[0]})
        upstream = conn.getresponse()
        data = upstream.read()
        conn.close()
        self.send_response(upstream.status)
        self.send_header("Content-Length", str(len(data)))
        self.end_headers()
        self.wfile.write(data)

    def log_message(self, *args):
        pass


proxy = serve(Proxy)


def get(path):
    conn = http.client.HTTPConnection("127.0.0.1", proxy.server_address[1])
    conn.request("GET", path)
    resp = conn.getresponse()
    body = resp.read()
    conn.close()
    return resp.status, json.loads(body) if resp.status == 200 else None


print(get("/api/orders"))
print(get("/api/orders"))
print(get("/static/logo.png"))
```

```text
(200, {'backend': 'one', 'path': '/api/orders', 'x_forwarded_for': '127.0.0.1'})
(200, {'backend': 'two', 'path': '/api/orders', 'x_forwarded_for': '127.0.0.1'})
(404, None)
```

An L4 proxy is simpler: it does not know what is inside. The client sends bytes of any protocol, and the proxy copies them to the server and back:

```python
import socket
import threading


def relay(src, dst):
    """Copy bytes in one direction until the source closes; the proxy never parses them."""
    while data := src.recv(4096):
        dst.sendall(data)
    try:
        dst.shutdown(socket.SHUT_WR)
    except OSError:
        pass


def l4_proxy(listener, backend_addr):
    client, _ = listener.accept()
    backend = socket.create_connection(backend_addr)
    threading.Thread(target=relay, args=(client, backend), daemon=True).start()
    relay(backend, client)
    client.close(); backend.close()


def echo_upper(listener):
    conn, _ = listener.accept()
    with conn:
        while data := conn.recv(1024):
            conn.sendall(data.upper())


def listen():
    s = socket.socket()
    s.bind(("127.0.0.1", 0))
    s.listen()
    return s


backend_l, proxy_l = listen(), listen()
threading.Thread(target=echo_upper, args=(backend_l,), daemon=True).start()
threading.Thread(target=l4_proxy, args=(proxy_l, backend_l.getsockname()), daemon=True).start()

client = socket.create_connection(proxy_l.getsockname())
client.sendall(b"tls or any protocol: bytes are opaque to an L4 proxy")
client.shutdown(socket.SHUT_WR)
print(client.recv(4096))
```

```text
b'TLS OR ANY PROTOCOL: BYTES ARE OPAQUE TO AN L4 PROXY'
```

## Beginner mistakes

- ❌ Treating the balancer as "magic": it can itself become a single point of failure → ✅ duplicate it (a pair with a shared address, DNS, anycast).
- ❌ Choosing round robin for requests of different duration → ✅ least connections.
- ❌ Checking health only by an open port → ✅ check that the application really works (`/healthz` that verifies dependencies).
- ❌ Keeping the session on one server → ✅ a shared session store or tokens.
- ❌ Taking the client address from the connection behind a proxy → ✅ read `X-Forwarded-For` from a trusted proxy.

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [TLS](../06-tls/overview.en.md), [scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)

## Sources

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [HAProxy: Configuration Manual](https://docs.haproxy.org/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
