---
title: "Load balancing, proxies and CDN: quiz"
lang: en
track: networks
kind: module
doc: quiz
slug: 11-load-balancing-and-cdn
part: 4
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN: quiz

🌐 [Русский](quiz.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · **4. Quiz**

## Setup

The code questions need these classes:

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

```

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

```

## 🟢 Basic

**1.** Requests of different duration, some of them very long. Which algorithm fits best?

- A. Round robin
- B. Least connections
- C. IP hash
- D. Random choice

<details>
<summary>Answer</summary>

**B.** Least connections takes into account that a server with long requests is busy. Round robin (A) and random choice (D) are even by request count but not by load; IP hash (C) is for stickiness. See the [basics](basics.en.md).
</details>

**2.** What does an L4 balancer see?

- A. HTTP path and headers
- B. Connection addresses and ports
- C. Cookie contents
- D. Request body

<details>
<summary>Answer</summary>

**B.** L4 forwards bytes without parsing the protocol; A, C and D are available only to L7. See the [basics](basics.en.md).
</details>

**3.** Why are `fall` and `rise` thresholds used in a health check?

- A. To speed up checks
- B. So that isolated failures do not remove a server from the pool
- C. To encrypt traffic
- D. To determine the client's geography

<details>
<summary>Answer</summary>

**B.** Thresholds protect against flapping. The other options have nothing to do with health checks. See the [basics](basics.en.md).
</details>

**4.** What does the code print?

```python
c = HealthChecker(fall=2, rise=2)
print([c.observe(ok) for ok in [False, True, False, False, True, True]])
```

```text
[True, True, True, False, False, True]
```

<details>
<summary>Answer</summary>

The first failure is reset by a success; two failures in a row remove the server, and after one success it has not returned yet: two in a row are needed. A typical mistake is counting failures in total rather than in a row. See the [basics](basics.en.md).
</details>

**5.** What is a reverse proxy?

- A. A client-side proxy that hides its address
- B. A proxy in front of servers acting on their behalf
- C. A proxy that works only with DNS
- D. A device that encrypts a disk

<details>
<summary>Answer</summary>

**B.** The client contacts the proxy and the backends are hidden (A describes a forward proxy). See the [advanced theory](advanced.en.md).
</details>

## 🟡 Advanced

**6.** What does the code print and what does it mean?

```python
ring = Ring(["a", "b", "c"])
print(ring.server_for("user-1") == ring.server_for("user-1"), ring.server_for("user-1") in {"a", "b", "c"})
```

```text
True True
```

<details>
<summary>Answer</summary>

One key always goes to one server of the pool as long as the pool does not change. See the [advanced theory](advanced.en.md).
</details>

**7.** How is consistent hashing better than `hash mod N` when a server is added?

- A. It is computed faster
- B. Only about `1/N` of the keys move
- C. It needs no hash function
- D. It encrypts keys

<details>
<summary>Answer</summary>

**B.** In the example from the [advanced theory](advanced.en.md) the ring moved 25% of keys, and `mod N` moved 75%.
</details>

**8.** Which `X-Forwarded-For` entries can be considered reliable? (several correct)

- A. The leftmost
- B. Those added by your proxies
- C. Any that arrived in the header
- D. The first from the right not belonging to a trusted proxy — as the client address

<details>
<summary>Answer</summary>

**B and D.** The left entries are written by the client, who can forge them (A, C). See the [advanced theory](advanced.en.md).
</details>

**9.** What must be done before stopping a server behind a balancer?

<details>
<summary>Answer</summary>

Drain connections: stop sending new requests, wait for current ones to finish and only then stop. Otherwise users' requests get dropped. See the [advanced theory](advanced.en.md).
</details>

**10.** What is the main CDN effectiveness metric and what does it depend on?

<details>
<summary>Answer</summary>

Hit ratio. It depends on lifetimes, the cache key (extra parameters lower it), `Vary` and request coalescing. See the [advanced theory](advanced.en.md).
</details>

## 🔴 Expert

**11.** Why can a health check that queries the database take all servers out?

<details>
<summary>Answer</summary>

When the database fails, all servers fail the check at once and the pool becomes empty. It is better to degrade partially. Separate liveness and readiness. See the [expert theory](expert.en.md).
</details>

**12.** Does anycast always send the client to the geographically nearest node?

<details>
<summary>Answer</summary>

No. BGP chooses the path by policy and AS-path length, not by latency. See the [expert theory](expert.en.md).
</details>

**13.** How do you prevent a flood of requests to the origin when a popular entry expires?

<details>
<summary>Answer</summary>

Request coalescing (one goes to the origin, the rest wait), `stale-while-revalidate`, spreading lifetimes. In the example from the [expert theory](expert.en.md): 20 calls without coalescing and 1 with it.
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [exercises](exercises.en.md)

## Sources

- [NGINX: HTTP Load Balancing](https://docs.nginx.com/nginx/admin-guide/load-balancer/http-load-balancer/)
- [RFC 7239: Forwarded HTTP Extension](https://www.rfc-editor.org/rfc/rfc7239)
