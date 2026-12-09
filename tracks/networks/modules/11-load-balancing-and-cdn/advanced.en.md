---
title: "Load balancing, proxies and CDN: advanced theory"
lang: en
track: networks
kind: module
doc: advanced
slug: 11-load-balancing-and-cdn
part: 2
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Reverse proxy

A **reverse proxy** stands in front of the application servers and contacts them on behalf of clients; the client does not know about the backends. Besides balancing it usually: terminates [TLS](../06-tls/overview.en.md) (certificates are kept in one place), compresses responses, caches, limits request rate, protects backends from slow clients (the proxy quickly accepts the request and the response, and a slow client does not occupy an application worker), rewrites headers. Examples: NGINX, HAProxy, Envoy, YARP (for .NET, see [YARP](../../../system-design/libraries/yarp/overview.en.md)). The examples in the [basics](basics.en.md) show both modes: L7 (HTTP parsing) and L4 (byte forwarding).

## Consistent hashing

If a server is chosen as `hash(key) mod N`, then when `N` changes almost all keys move to other servers: caches go cold at once and shards are redistributed. **Consistent hashing** places servers on a ring (each as a set of virtual points), and a key goes to the nearest server clockwise. When a server is added, only a share of keys of about `1/N` moves:

```python
import bisect
import hashlib


def h(text):
    return int(hashlib.sha256(text.encode()).hexdigest()[:12], 16)


class Ring:
    """Consistent hash ring: each server owns many points (virtual nodes) on a circle."""

    def __init__(self, servers, vnodes=100):
        self.points = sorted((h(f"{s}#{i}"), s) for s in servers for i in range(vnodes))
        self.keys = [p for p, _ in self.points]

    def server_for(self, key):
        i = bisect.bisect(self.keys, h(key)) % len(self.points)    # the next point clockwise
        return self.points[i][1]


keys = [f"user-{i}" for i in range(10_000)]
old = Ring(["a", "b", "c"])
new = Ring(["a", "b", "c", "d"])
moved_ring = sum(old.server_for(k) != new.server_for(k) for k in keys) / len(keys)

# the naive way: server = hash(key) mod N
mod = lambda k, n: ["a", "b", "c", "d"][h(k) % n]
moved_mod = sum(mod(k, 3) != mod(k, 4) for k in keys) / len(keys)
print(f"adding a 4th server moves {moved_ring:.0%} of keys with a ring, {moved_mod:.0%} with hash mod N")
```

```text
adding a 4th server moves 25% of keys with a ring, 75% with hash mod N
```

When the fourth server was added, the ring moved 25% of the keys (exactly as many as it took over), while `mod N` moved 75%. Virtual points (100 per server here) even out the load. This technique is used by caches (Memcached clients), sharding and distributed stores.

## Health checks and draining

Besides active checks (the balancer polls itself) there are **passive** ones: a server is temporarily excluded after several errors in real requests. Before switching a server off for an update it is **drained** (connection draining): no new requests are sent, and current ones are allowed to finish:

```python
# a connection-draining model: stop sending NEW requests, let the running ones finish
active, pool = {"a": 3, "b": 2}, {"a", "b"}
pool.discard("a")                                # a is being drained
print("new requests go to:", sorted(pool), "| a still serves", active["a"], "requests")
active["a"] = 0
print("a can be stopped:", active["a"] == 0)
```

```text
new requests go to: ['b'] | a still serves 3 requests
a can be stopped: True
```

Draining is needed for scaling down as well; without it users see dropped requests. For long-lived connections (WebSocket) a maximum drain time is set.

## Proxy headers

A proxy replaces the client address with its own, and the backend sees only the proxy address. The real address is passed in the `X-Forwarded-For` (de facto) or `Forwarded` ([RFC 7239](https://www.rfc-editor.org/rfc/rfc7239)) headers; the scheme of the original request goes in `X-Forwarded-Proto`. Each proxy appends the address of its peer to the list. Catch: the client can send any `X-Forwarded-For` itself, so only entries added by **your own** proxies can be trusted:

```python
def client_ip(xff_header, peer, trusted_proxies):
    """Walk X-Forwarded-For from the right and skip our own proxies; the first other address is the client."""
    chain = [a.strip() for a in xff_header.split(",") if a.strip()] + [peer]
    for address in reversed(chain):
        if address not in trusted_proxies:
            return address
    return chain[0]


# an attacker sends a fake header; our proxy (10.0.0.1) appends the real peer address
header = "1.2.3.4, 198.51.100.9"                 # "1.2.3.4" was forged by the client
print(client_ip(header, "10.0.0.1", {"10.0.0.1"}))
print(header.split(",")[0])                       # trusting the left-most entry is the classic bug
```

```text
198.51.100.9
1.2.3.4
```

The leftmost entry belongs to the client and can be forged, so take the first address from the right that does not belong to a trusted proxy.

## CDN

A **CDN** keeps copies of responses on many **edge nodes** close to users. A request goes like this: the client reaches the nearest node; if the cache holds a fresh response it is returned at once (**hit**), otherwise the node asks the **origin** and stores the response (**miss**). What is cached and for how long is determined by the `Cache-Control`, `ETag` and `Vary` headers (see [REST as an architectural style](../../../software-design/modules/15-rest-architecture/advanced.en.md)) and by CDN settings. A model of a node with a lifetime of 60 seconds:

```python
class EdgeCache:
    """An edge node: serves from memory until the TTL ends, otherwise asks the origin."""

    def __init__(self, origin, ttl):
        self.origin, self.ttl, self.store, self.now = origin, ttl, {}, 0
        self.hits = self.misses = 0

    def get(self, url):
        entry = self.store.get(url)
        if entry and self.now - entry[1] < self.ttl:
            self.hits += 1
            return entry[0]
        self.misses += 1                                  # miss or expired: go to the origin
        value = self.origin(url)
        self.store[url] = (value, self.now)
        return self.store[url][0]


origin_calls = []
edge = EdgeCache(lambda url: origin_calls.append(url) or f"content of {url}", ttl=60)
for second, url in [(0, "/a.css"), (10, "/a.css"), (20, "/b.js"), (30, "/a.css"), (70, "/a.css"), (75, "/b.js")]:
    edge.now = second
    edge.get(url)
print(f"hits={edge.hits} misses={edge.misses} origin requests={len(origin_calls)}")
print(f"hit ratio {edge.hits / (edge.hits + edge.misses):.0%}")
```

```text
hits=3 misses=3 origin requests=3
hit ratio 50%
```

Of six requests three were served from the cache; the request for `/a.css` at time 70 saw a stale entry and went to the origin. The **hit ratio** (share of hits) is the main CDN metric: the higher it is, the less load on the origin. The cache key usually includes the address and the values of the headers listed in `Vary`; extra parameters in the address (ad tags) lower the hit ratio.

## How a request reaches the nearest node

- **DNS steering:** the authoritative DNS answers with different addresses depending on the location of the client or request ([DNS](../04-dns/overview.en.md)); accuracy is limited because DNS sees the resolver address, not the client's.
- **Anycast:** the same IP address is announced from many places and routing ([IP and routing](../02-ip-and-routing/overview.en.md)) sends the client along the shortest path. If a node stops announcing the address, traffic moves to the next one:

```python
# one IP address announced from several sites; routers pick the shortest path (here: fewest hops)
hops_from = {
    "Yerevan": {"Frankfurt": 4, "Singapore": 9, "Virginia": 8},
    "Tokyo": {"Frankfurt": 9, "Singapore": 5, "Virginia": 10},
    "Boston": {"Frankfurt": 7, "Singapore": 12, "Virginia": 3},
}
for client, sites in hops_from.items():
    print(client, "->", min(sites, key=sites.get))

# if a site stops announcing the address, traffic shifts to the next closest one
down = dict(hops_from["Yerevan"])
del down["Frankfurt"]
print("Yerevan, Frankfurt down ->", min(down, key=down.get))
```

```text
Yerevan -> Frankfurt
Tokyo -> Singapore
Boston -> Virginia
Yerevan, Frankfurt down -> Virginia
```

Anycast is convenient for DNS and CDN, but with TCP it needs care: if the route changes in the middle of a connection, packets may reach another node, so long connections are sometimes pinned by other means.

## Best practices

- Duplicate the balancer; provide the shared address through a virtual IP, DNS or anycast.
- Make health checks deep but fast, and separate "alive" (liveness) from "ready to take traffic" (readiness).
- Set timeouts and a limited number of retries: retrying a non-idempotent request is dangerous (see [API design](../../../system-design/modules/05-api-design/overview.en.md)).
- Do not trust `X-Forwarded-For` from unknown sources; the edge proxy should overwrite the header rather than append to the client's.
- For a CDN separate static content (long `max-age`, versioned names) from dynamic (`no-cache` + `ETag`).
- Watch the hit ratio, origin response time and the share of `5xx` errors on nodes.

## Common mistakes

- ❌ `hash mod N` for caches → ✅ consistent hashing.
- ❌ Caching responses with personal data in a CDN without `Vary`/key → ✅ `Cache-Control: private` or `no-store`.
- ❌ Abruptly switching a server off → ✅ connection draining.
- ❌ A flood of requests to the origin when a popular object expires → ✅ request coalescing and "serve stale while refreshing" (details in the [expert theory](expert.en.md)).
- ❌ Balancing long-lived connections round robin without regard to the number of connections → ✅ least connections.

## Comparison with other technologies

- In [Kubernetes](../../../kubernetes/modules/06-services/overview.en.md) balancing between pods is done by a Service (L4), and L7 routing by Ingress or Gateway API ([Ingress](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)).
- In clouds balancers come as managed L4 and L7 services; the principles are the same.

## Related materials

- [Basics](basics.en.md), [expert theory](expert.en.md)
- [DNS](../04-dns/overview.en.md), [TLS](../06-tls/overview.en.md), [caching in system design](../../../system-design/modules/03-caching/overview.en.md)

## Sources

- [Karger et al., Consistent Hashing and Random Trees (1997)](https://dl.acm.org/doi/10.1145/258533.258660)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [RFC 4786: Operation of Anycast Services](https://www.rfc-editor.org/rfc/rfc4786)
- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
