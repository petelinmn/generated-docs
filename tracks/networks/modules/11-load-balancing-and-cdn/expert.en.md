---
title: "Load balancing, proxies and CDN: expert theory"
lang: en
track: networks
kind: module
doc: expert
slug: 11-load-balancing-and-cdn
part: 3
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reference

### Balancing algorithms

| Algorithm | State | Pros | Cons |
|---|---|---|---|
| Round robin | counter | simple, even by request count | ignores request cost and capacity |
| Weighted round robin | counter + weights | different servers | bursts in a naive implementation (consecutive picks of one server) |
| Least connections | connections per server | accounts for duration | needs connection tracking; a "cold" new server receives everything |
| Weighted least connections | same + weights | different servers and requests | harder to tune |
| IP hash | none | stickiness without cookies | clients behind one NAT land on one server; a pool change reshuffles clients |
| Consistent hash | ring | when the pool changes ~`1/N` of keys move | possible imbalance without virtual points |
| Power of two choices | connection counts | nearly as good as least connections without global accounting | needs local counters |

### L4 versus L7

| Property | L4 | L7 |
|---|---|---|
| What it sees | addresses, ports | HTTP: path, headers, cookie, body |
| TLS termination | no (pass-through) or yes if configured | yes |
| Decisions | per connection | per request |
| Overhead | low | higher (protocol parsing) |
| Retry of a failed request | no | possible (for idempotent methods) |
| HTTP/2 multiplexing to the backend | no | yes, requests of different clients can be combined |
| Typical tools | LVS, IPVS, cloud NLB, `stream` in NGINX | NGINX, HAProxy, Envoy, cloud ALB |

### L4 modes

| Mode | How the response travels |
|---|---|
| Proxy (NAT) | the response returns through the balancer |
| Direct server return (DSR) | the server answers the client directly, bypassing the balancer; the balancer sees only inbound traffic |
| Tunnelling | the packet is encapsulated and delivered to the server |

### Proxy headers

| Header | Purpose |
|---|---|
| `X-Forwarded-For` | chain of client and intermediate proxy addresses (de facto) |
| `X-Forwarded-Proto` | scheme of the original request (`http`/`https`) |
| `X-Forwarded-Host` | original `Host` |
| `Forwarded` | the standard form ([RFC 7239](https://www.rfc-editor.org/rfc/rfc7239)): `for=`, `proto=`, `host=`, `by=` |
| `Via` | list of proxies on the path ([RFC 9110](https://www.rfc-editor.org/rfc/rfc9110)) |
| PROXY protocol | a prefix in the TCP stream with the client address for L4 proxies (not an HTTP header) |

### CDN cache

| Element | What it controls |
|---|---|
| `Cache-Control: max-age` / `s-maxage` | freshness lifetime for clients / for shared caches (`s-maxage` takes precedence for a CDN) |
| `Cache-Control: private` / `no-store` | do not store in a shared cache / do not store at all |
| `stale-while-revalidate`, `stale-if-error` | serve a stale response while refreshing / on origin error ([RFC 5861](https://www.rfc-editor.org/rfc/rfc5861)) |
| `Vary` | which request headers are part of the cache key |
| `ETag`, `Last-Modified` | conditional revalidation of a stale entry |
| Purge | forced removal of an entry; provider-dependent |

## Internals

**Weighted round robin without bursts.** A naive implementation with weights 5:1:1 yields `aaaaabc` — five requests in a row to one server. The smooth algorithm (used in NGINX) adds each server's weight to its "current score" at every step, picks the maximum and subtracts the sum of the weights from it; picks interleave while the shares are preserved (see the [exercise](exercises.en.md)).

**The consistent hash ring.** A server gets `V` points `hash(name + number)`; a key is found by binary search over the sorted points. The larger `V`, the more even the load, but the more memory and rebuild time. An imbalance at `V` of about 100–200 is usually acceptable. The bounded-loads variant does not let a server receive more than `c × average`.

**Health checks and retries.** Retrying a request on another backend is safe for idempotent methods, but if the first backend already handled the request and crashed before replying, a repeated `POST` duplicates the effect (see [REST: PATCH gotchas and idempotency](../../../software-design/modules/15-rest-architecture/expert.en.md)). Limit the number of retries and the overall budget (retry budget), otherwise retries create an avalanche during a partial failure.

**TLS at the balancer.** Options: pass-through (L4, certificates on the backends), termination (certificates on the balancer, then plain text or new TLS) and re-encryption. Termination enables L7 decisions but makes the balancer a holder of private keys.

**Anycast and BGP.** One prefix is announced from different places; the route is chosen by BGP, usually by the shortest AS path rather than by geography. The "nearest" node is therefore not always the nearest by latency. Withdrawing an announcement redirects traffic within the BGP convergence time.

## Gotchas

### 1. `X-Forwarded-For` can be forged

The left entries belong to the client. For security decisions (rate limiting, allow lists) take the address from the right, at the trust boundary:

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

The result `198.51.100.9` is the address added by the trusted proxy, and `1.2.3.4` is the value the client sent.

### 2. Thundering herd when the cache expires

When a popular entry expires, hundreds of simultaneous requests go to the origin. Request coalescing leaves one:

```python
import threading
import time


def run(coalesce):
    origin_calls, cache, lock = [], {}, threading.Lock()

    def origin():
        origin_calls.append(1)
        time.sleep(0.1)                            # a slow origin
        return "fresh"

    def get():
        if not coalesce:
            return origin()                        # every concurrent miss goes to the origin
        with lock:                                 # request coalescing: one fetch, the others wait
            if "v" not in cache:
                cache["v"] = origin()
            return cache["v"]

    threads = [threading.Thread(target=get) for _ in range(20)]
    for t in threads: t.start()
    for t in threads: t.join()
    return len(origin_calls)


print("origin calls without coalescing:", run(False))
print("origin calls with coalescing:", run(True))
```

```text
origin calls without coalescing: 20
origin calls with coalescing: 1
```

Without coalescing the origin got 20 requests, with it — one. CDNs implement this as "request collapsing"; it is complemented by `stale-while-revalidate`.

### 3. Connection draining

Abruptly switching a server off drops current requests. The right sequence: remove it from the pool for new requests, wait for current ones to finish, stop it:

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

### 4. Stickiness breaks evenness

Pinning by IP or cookie sends all users behind one NAT to one server and prevents draining a server. Prefer shared state (an external session store) to pinning.

### 5. Hash mod N when the pool changes

A plain `hash mod N` moves most keys when a server is added (shown in the [advanced theory](advanced.en.md): 75% versus 25% for the ring). For caches this means a mass of misses.

### 6. The health check checks the wrong thing

A port check will not notice a hung application; a check that depends on the database will take **all** servers out at once when it fails, and the balancer will give users an error instead of a partially working service. Separate liveness and readiness, and do not include external dependencies in the check without need.

### 7. The cache key is too wide or too narrow

Extra parameters (ad tags) lower the hit ratio; a missing `Vary: Accept-Encoding` or `Accept-Language` may serve a user a response in the wrong language or an unsuitable encoding. See also [`Vary`](../../../software-design/modules/15-rest-architecture/expert.en.md).

## Trade-offs and alternatives

- **Client-side balancing** (the client knows the list of servers and chooses itself: gRPC, service mesh) removes an extra hop and a single point of failure but moves logic into clients.
- **DNS balancing** is simple, but it is cached by resolvers, and a failed server stays in the answers until the TTL expires ([DNS](../04-dns/overview.en.md)).
- **A service mesh** moves balancing and retries into sidecar proxies; the price is complexity and latency.
- **One powerful server** is simpler than a distributed system as long as load and availability requirements allow it.

## Interview questions

<details>
<summary>1. How does an L4 balancer differ from L7?</summary>

L4 sees connections (addresses and ports) and forwards bytes without parsing the protocol: fast and applicable to any protocol. L7 reads HTTP and decides by path, headers and cookie; it can terminate TLS, retry requests and rewrite headers, but costs more. See the [basics](basics.en.md).
</details>

<details>
<summary>2. Why not use `hash(key) mod N` to distribute across caches?</summary>

When `N` changes most keys get a different owner, and caches miss en masse. Consistent hashing moves about `1/N` of the keys.
</details>

<details>
<summary>3. Why virtual points in consistent hashing?</summary>

One point per server gives very unequal ring arcs. Many points average out each server's share and spread the moving keys across the remaining servers.
</details>

<details>
<summary>4. How does a health check with `fall` and `rise` thresholds work?</summary>

A server leaves the pool after `fall` failed checks in a row and returns after `rise` successful ones; the thresholds protect against flapping on isolated failures.
</details>

<details>
<summary>5. How does a backend learn the real client address behind a proxy?</summary>

From `X-Forwarded-For` or `Forwarded`, and for L4 from the PROXY protocol. Only entries from your own proxies can be trusted, so take the first address from the right that does not belong to trusted ones.
</details>

<details>
<summary>6. (Trick) A client sent `X-Forwarded-For: 10.0.0.1`. Can this value be used to check "the request came from the internal network"?</summary>

No. The header is sent by the client itself. The edge proxy must overwrite it, and decisions must be based on the connection address of a trusted proxy.
</details>

<details>
<summary>7. What is hit ratio and how do you raise it?</summary>

The share of requests served from the cache. Raise it with: long `max-age` for static content with versioned names, normalising the cache key (dropping extra parameters), request coalescing, a multi-tier cache (shield).
</details>

<details>
<summary>8. What is connection draining and why is it needed?</summary>

The server stops receiving new requests while current ones finish; only then is it stopped. It is needed for updates and scaling down so that requests are not dropped.
</details>

<details>
<summary>9. How does anycast differ from DNS steering?</summary>

With anycast one IP is announced from many places and routing makes the choice. DNS steering answers with different addresses and is limited by resolver caches and by the fact that DNS sees the resolver address, not the client's.
</details>

<details>
<summary>10. (Trick) Is the "nearest" anycast node always the fastest?</summary>

No. BGP chooses the path by policy and AS-path length, not by latency, so a client may reach a geographically distant node.
</details>

<details>
<summary>11. What is a thundering herd on a cache and how do you fight it?</summary>

When a popular entry expires, many requests go to the origin at once. Solutions: request coalescing, `stale-while-revalidate`, random spread of lifetimes, refreshing ahead of time.
</details>

<details>
<summary>12. When is automatic retry on another backend safe?</summary>

For idempotent methods or with an idempotency key, with a limited number of retries and an overall budget. Retrying `POST` without a key may duplicate the effect.
</details>

<details>
<summary>13. How does DSR differ from an ordinary L4 proxy?</summary>

With DSR the response goes from the server directly to the client, so the balancer does not become a bottleneck for outbound traffic, but the server must be able to answer on behalf of the shared address, and L7 features are unavailable.
</details>

<details>
<summary>14. Why can a health check that depends on the database be harmful?</summary>

When the database fails all servers are declared unhealthy at once, and users get a balancer error instead of a degraded but partly working service. Liveness and readiness must be separated.
</details>

## Cheat sheet

- L4 — fast and universal; L7 — flexible but costlier.
- Heterogeneous requests → least connections; caches → consistent hashing.
- Health checks: `fall`/`rise` thresholds, liveness ≠ readiness.
- `X-Forwarded-For`: trust only from the right and only your own proxies.
- CDN: `s-maxage`, `Vary`, `stale-while-revalidate`, request coalescing, watch the hit ratio.
- Switch a server off through connection draining.
- Retries — only for idempotent requests and with a budget.

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [quiz](quiz.en.md), [exercises](exercises.en.md)
- [Caching](../../../system-design/modules/03-caching/overview.en.md), [REST: caching and gotchas](../../../software-design/modules/15-rest-architecture/expert.en.md)

## Sources

- [RFC 9110: HTTP Semantics (Via)](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
- [RFC 5861: stale-while-revalidate, stale-if-error](https://www.rfc-editor.org/rfc/rfc5861)
- [RFC 9111: HTTP Caching](https://www.rfc-editor.org/rfc/rfc9111)
- [HAProxy: PROXY protocol](https://www.haproxy.org/download/2.9/doc/proxy-protocol.txt)
- [Mirrokni et al., Consistent Hashing with Bounded Loads](https://arxiv.org/abs/1608.01350)
