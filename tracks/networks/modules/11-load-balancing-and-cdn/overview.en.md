---
title: "Load balancing, proxies and CDN"
lang: en
track: networks
kind: module
doc: overview
slug: 11-load-balancing-and-cdn
part: 3
levels: [1, 2, 3, 4]
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN

🌐 [Русский](overview.ru.md) · **English**

## In short

A single server can neither handle all the load nor survive its own failure, so a **load balancer** is placed in front of a group of servers: it accepts connections, distributes them across the servers and watches their health. A balancer can work at the **TCP** level (L4: it sees addresses and ports and does not parse the bytes) or at the **HTTP** level (L7: it reads the request and can route by path and headers). A **reverse proxy** is a server that stands in front of an application and answers clients on its behalf: it terminates [TLS](../06-tls/overview.en.md), caches, compresses and balances. A **CDN** (content delivery network) is a set of such proxies around the world, closer to users; requests are steered to them by DNS or **anycast**.

## Key ideas

- Distribution algorithms: round robin, weighted, least connections, hash of the address or key; for caches and shards **consistent hashing** matters.
- The balancer runs **health checks** and removes failed servers from the pool; before an update a server is drained (connection draining).
- An L4 balancer is faster and more universal (any protocol over TCP); L7 is smarter: routing by path, headers, retries, TLS termination.
- A proxy hides the client address, so it passes it in the `X-Forwarded-For` (or `Forwarded`) header, and that header can be trusted only from your own proxies.
- A CDN caches responses at the network edge: lower latency and less load on the origin; the cache key and `Cache-Control` control the behaviour.
- Anycast: one IP address is announced from many places and routers send the client to the nearest one.
- The balancer must not be a single point of failure itself: it is duplicated.

## Minimal example

Three distribution algorithms on three servers:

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

## When to use and when not

- ✅ Several instances of a service, availability requirements, smooth updates.
- ✅ A CDN for static files, media and cacheable APIs with geographically distributed users.
- ❌ For one small service without fault-tolerance requirements a balancer adds an unnecessary hop.
- ❌ Do not cache personalised responses in a CDN without a proper cache key and `Vary`.

## Levels of this material

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | why balancing is needed, algorithms, health checks, L4 and L7 |
| [2. Advanced theory](advanced.en.md) | reverse proxy, consistent hashing, CDN and cache, anycast, `X-Forwarded-For`, fault tolerance |
| [3. Expert theory](expert.en.md) | reference, gotchas (forged header, thundering herd, draining), interview questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn networks 11-load-balancing-and-cdn level 5` |
| 6. Tests | not generated yet — `/learn networks 11-load-balancing-and-cdn level 6` |

## Related materials

- Prerequisites: [HTTP](../05-http/overview.en.md), [TLS](../06-tls/overview.en.md), [DNS](../04-dns/overview.en.md), [socket programming](../08-sockets/overview.en.md)
- Next: [troubleshooting and network security](../12-troubleshooting-and-security/overview.en.md) (see the [track roadmap](../../overview.en.md))
- In other tracks: [scalability and load balancing](../../../system-design/modules/02-scalability-and-load-balancing/overview.en.md), [caching](../../../system-design/modules/03-caching/overview.en.md), [Kubernetes: Service](../../../kubernetes/modules/06-services/overview.en.md) and [Ingress](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.en.md)
- Tool: [nginx](../../../linux/tools/nginx/overview.en.md)
