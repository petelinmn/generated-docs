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
updated: 2026-12-24
---

# Load balancing, proxies and CDN: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basic** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP](../05-http/overview.en.md), [TCP and UDP](../03-tcp-and-udp/overview.en.md) · **Time:** ~1.5 h

## What this module is about

[Module 05](../05-http/basics.en.md) showed a request and a response, [module 10](../10-congestion-control/basics.en.md) that distance (RTT) limits speed. A single server is limited in power and reliability, and distant users get a large delay. A balancer and a CDN solve both tasks. By the end of the module the reader can:

- choose an algorithm for distributing requests;
- explain health checks and the difference between balancing at layers L4 and L7;
- understand consistent hashing;
- assess the effect of a cache and a CDN.

## The model: a queue dispatcher and warehouses nearby

A **load balancer** accepts requests at one address and distributes them among a group of servers. It solves two tasks: scaling (more servers — more requests) and fault tolerance (a failed server is excluded). Algorithms: round robin, least connections, weighted, by hash (so that one client or key goes to one server). A **health check** periodically polls servers and removes non-working ones from rotation. An **L4** balancer looks at addresses and ports ([module 03](../03-tcp-and-udp/basics.en.md)), an **L7** one — at the HTTP content (path, headers, cookies). A **CDN** (content delivery network) is a network of caching servers around the world: static content is served from the nearest node, and only misses go to the origin server.

```mermaid
flowchart LR
  U["users"] --> LB["balancer<br/>L4 / L7"]
  LB --> A["server a"]
  LB --> B["server b"]
  LB --> C["server c"]
  U2["a distant user"] --> E["CDN node<br/>(cache)"]
  E -->|miss| O["origin server"]
```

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

## Preparation for the scenario

Python 3.12 or newer is needed; no libraries are required (`hashlib`, `bisect`, `collections`). Run: `python app.py`. All four experiments are models without a network; the numbers are deterministic.

## A scenario: three servers, a failure of one, a cache cluster and a CDN

Four experiments on models. The first: 24 requests, every third nine times heavier, are distributed among three servers round robin and by least load. The second: a health check excludes a failed server. The third: which server a cache key goes to when the number of servers grows (hash modulo and a consistent hashing ring). The fourth: the share of requests served by an edge cache (like a CDN) with skewed popularity of objects.

`app.py`:

```python
import bisect
import hashlib
from collections import OrderedDict

# --- 1. Distributing requests: every third request is heavy ------------------
COSTS = [1, 1, 9] * 8                 # 24 requests; the heavy ones are 9 times costlier

def round_robin(costs, servers=3):
    load = [0] * servers
    for i, c in enumerate(costs):
        load[i % servers] += c
    return load

def least_loaded(costs, servers=3):
    load = [0] * servers
    for c in costs:
        load[load.index(min(load))] += c    # an approximation of "least connections"
    return load

print("round robin   load per server:", round_robin(COSTS))
print("least loaded  load per server:", least_loaded(COSTS))

# --- 2. A health check removes a failed server ------------------------------
def spread(requests, healthy):
    counts = {s: 0 for s in healthy}
    for i in range(requests):
        counts[healthy[i % len(healthy)]] += 1
    return counts

print("3 healthy:", spread(30, ["a", "b", "c"]))
print("b failed :", spread(30, ["a", "c"]))

# --- 3. Which server holds which key? hash mod N vs consistent hashing ------
def h(text):
    return int(hashlib.md5(text.encode()).hexdigest(), 16)

def mod_owner(key, servers):
    return servers[h(key) % len(servers)]

class Ring:
    def __init__(self, servers, replicas=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(replicas))
        self.keys = [p for p, _ in self.points]

    def owner(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)
        return self.points[i][1]

KEYS = [f"user:{i}" for i in range(2000)]
four = ["s1", "s2", "s3", "s4"]
five = four + ["s5"]
moved_mod = sum(mod_owner(k, four) != mod_owner(k, five) for k in KEYS) / len(KEYS)
r4, r5 = Ring(four), Ring(five)
moved_ring = sum(r4.owner(k) != r5.owner(k) for k in KEYS) / len(KEYS)
print(f"keys that move when a 5th server is added: hash mod N {moved_mod:.0%}, ring {moved_ring:.0%}")

# --- 4. A cache in front of the origin ----------------------------------------
def stream(n=1000):
    """Skewed popularity: small numbers are requested far more often."""
    return [1 + int(100 * ((i * 7919 % 1000) / 1000) ** 3) for i in range(n)]

def hit_ratio(requests, capacity):
    cache, hits = OrderedDict(), 0
    for key in requests:
        if key in cache:
            hits += 1
            cache.move_to_end(key)
        else:
            cache[key] = True
            if len(cache) > capacity:
                cache.popitem(last=False)       # evict the least recently used
    return hits / len(requests)

reqs = stream()
print("distinct objects:", len(set(reqs)))
for cap in (5, 20, 50):
    ratio = hit_ratio(reqs, cap)
    print(f"cache of {cap:2} objects: hit ratio {ratio:.0%}, origin gets {1 - ratio:.0%} of requests")
```

```text
round robin   load per server: [8, 8, 72]
least loaded  load per server: [31, 33, 24]
3 healthy: {'a': 10, 'b': 10, 'c': 10}
b failed : {'a': 15, 'c': 15}
keys that move when a 5th server is added: hash mod N 81%, ring 16%
distinct objects: 100
cache of  5 objects: hit ratio 13%, origin gets 87% of requests
cache of 20 objects: hit ratio 30%, origin gets 70% of requests
cache of 50 objects: hit ratio 70%, origin gets 30% of requests
```

### Walkthrough

- Round robin gave a load of `[8, 8, 72]`: the period of heavy requests coincided with the number of servers, and all the heavy ones went to the third server. Choosing the less loaded server evened the load out: `[31, 33, 24]`. The “round” algorithm counts requests, not their cost, so with unequal requests load accounting is needed.
- After the health check the distribution among two live servers became `{'a': 15, 'c': 15}`: the traffic of the failed server moved to the others and users saw no errors. The remaining servers must bear the added load.
- When a fifth server is added, hash modulo moved 81% of keys and the ring 16% (theoretically about 1/5): almost the whole cache of hash modulo becomes useless, while the ring keeps most of it. Keys on the ring are bound to the nearest server point; many “virtual nodes” (100 per server) even out the shares.
- A cache of 50 of 100 objects serves 70% of requests, of 20 — 30%, of 5 — 13%: with skewed popularity a small cache removes a significant load, but the gain diminishes. The other requests go to the origin server.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| equal short requests | round robin | complex algorithms without need |
| requests of different cost, long connections | least connections or load | round robin |
| state in server memory (a session) | binding by hash or an external session store | random distribution |
| a cache cluster, a sharded DB | consistent hashing | hash modulo the number of servers |
| routing by path, header, A/B | an L7 balancer | L4 |
| maximum speed at the TCP level, non-HTTP protocols | an L4 balancer | L7: extra overhead |
| static files, video, a global audience | a CDN | one server in one region |

Comparison with analogues: L4 is faster and simpler but does not see the content; L7 is more flexible (routing, TLS termination, compression, rate limits) but costs more resources. Hash modulo is simple but on a change of the number of servers moves almost all keys; consistent hashing moves a share of the order of 1/N. A CDN reduces latency and load on the origin but introduces the problem of cache staleness (TTL, invalidation). The same ideas underlie Ingress and Service in [Kubernetes](../../../kubernetes/overview.en.md), and scaling schemes are in the [system design](../../../system-design/overview.en.md) track.

## Try it yourself

1. Replace `COSTS` with `[1, 1, 1, 9] * 6`. What are the loads of round robin and of least load?
2. Set `Ring(..., replicas=1)`. How are keys distributed among five servers?
3. Increase the cache to 100 objects. What is the hit ratio and why not 100%?

<details>
<summary>Answers</summary>

1. Round robin gives `[24, 24, 24]`: the period 4 is not a multiple of the number of servers 3, the heavy requests spread evenly, and least load gives `[21, 24, 27]`. The result of round robin depends on a coincidence of periods, not on the algorithm.
2. Keys are distributed unevenly: from 56 to 576 per server out of 2000 keys (with 100 virtual nodes — from 329 to 459). Few points on the ring give large differences of shares.
3. 90%: all 100 objects fit, but each object is requested for the first time at least once (a miss) — that is 100 of 1000 requests.

</details>

## Summary

- A balancer distributes requests and excludes failed servers by health checks.
- The round robin algorithm ignores the cost of requests; with unequal requests load accounting is needed.
- L4 sees addresses and ports, L7 sees HTTP content; L7 is more flexible and costlier.
- Consistent hashing moves a share of about 1/N of keys when the number of servers changes, hash modulo — almost all.
- An edge cache (CDN) reduces the load on the origin and latency; the question of data freshness remains.

**Next:** what to do when the network does not work as intended — diagnostics and security — is in [module 12](../12-troubleshooting-and-security/basics.en.md).

## Related materials

- [Module overview](overview.en.md), [advanced theory](advanced.en.md)
- [HTTP](../05-http/overview.en.md), [TLS](../06-tls/overview.en.md), [scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md)

## Sources

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [HAProxy: Configuration Manual](https://docs.haproxy.org/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
