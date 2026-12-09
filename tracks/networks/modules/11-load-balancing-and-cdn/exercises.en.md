---
title: "Load balancing, proxies and CDN: exercises"
lang: en
track: networks
kind: module
doc: exercises
slug: 11-load-balancing-and-cdn
part: 4
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Load balancing, proxies and CDN: exercises

🌐 [Русский](exercises.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basic](basics.en.md) · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Exercise 1 (🟢). Smooth weighted round robin

Implement `smooth_weighted_round_robin(weights, count)`, which returns the list of chosen servers. With weights `a=5, b=1, c=1` server `a` must not be chosen five times in a row, and over 14 picks it must get exactly 10.

<details>
<summary>Hint</summary>

Keep a "current score" for each server. At each step add every server's weight, pick the maximum score and subtract the sum of the weights from the chosen one.
</details>

<details>
<summary>Solution</summary>

```python
def smooth_weighted_round_robin(weights, count):
    """Spread picks evenly: add each weight to a running score, take the max, subtract the total."""
    current = {name: 0 for name in weights}
    total = sum(weights.values())
    picks = []
    for _ in range(count):
        for name, weight in weights.items():
            current[name] += weight
        best = max(current, key=current.get)
        current[best] -= total
        picks.append(best)
    return picks


print("".join(smooth_weighted_round_robin({"a": 5, "b": 1, "c": 1}, 7)))
print("".join(smooth_weighted_round_robin({"a": 5, "b": 1, "c": 1}, 14)).count("a"))
```

```text
aabacaa
10
```

The first seven picks are `aabacaa`: `a` alternates with the others, and over 14 picks it gets 10 of 14 (a 5/7 share).
</details>

## Exercise 2 (🟡). Replicas on the ring

Add a function that returns the first `n` **distinct** servers clockwise from the key (for cache replication). Virtual points of one server count once. The first server must match `server_for`.

<details>
<summary>Hint</summary>

Find the key's position by binary search and walk around the ring, skipping servers already found. The `Ring` class and `h` are the same as in the [quiz](quiz.en.md#setup).
</details>

<details>
<summary>Solution</summary>

The `Ring` class and the `h` function — setup:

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

```python
import bisect


def replicas(ring, key, n):
    """The first n DISTINCT servers clockwise from the key (virtual nodes of one server count once)."""
    start = bisect.bisect(ring.keys, h(key))
    found = []
    for step in range(len(ring.points)):
        server = ring.points[(start + step) % len(ring.points)][1]
        if server not in found:
            found.append(server)
        if len(found) == n:
            break
    return found


ring = Ring(["a", "b", "c", "d"])
result = replicas(ring, "user-42", 3)
print(len(result), len(set(result)), result[0] == ring.server_for("user-42"))
```

```text
3 3 True
```

Printed: the number of replicas, the number of distinct servers, and whether the first replica is the key's owner.
</details>

## Exercise 3 (🔴). Cache size and hit ratio

Implement an LRU cache and measure the hit ratio on the request sequence `a b a c a b d a c a` for capacity 1, 2 and 3.

<details>
<summary>Hint</summary>

Use `OrderedDict`: on access move the key to the end, on overflow remove the first.
</details>

<details>
<summary>Solution</summary>

```python
from collections import OrderedDict


class LruCache:
    def __init__(self, capacity):
        self.capacity, self.items = capacity, OrderedDict()
        self.hits = self.misses = 0

    def get(self, key):
        if key in self.items:
            self.items.move_to_end(key)             # most recently used goes to the end
            self.hits += 1
        else:
            self.misses += 1
            self.items[key] = f"content of {key}"
            if len(self.items) > self.capacity:
                self.items.popitem(last=False)      # evict the least recently used
        return self.items[key]


requests = ["a", "b", "a", "c", "a", "b", "d", "a", "c", "a"]
for capacity in (1, 2, 3):
    cache = LruCache(capacity)
    for key in requests:
        cache.get(key)
    print(capacity, f"{cache.hits / len(requests):.0%}")
```

```text
1 0%
2 30%
3 50%
```

Growing the capacity from 1 to 3 raises the hit ratio from 0% to 50%: the popular key `a` stops being evicted. This explains why cache size on a CDN node affects origin load.
</details>

## Related materials

- [Basics](basics.en.md), [advanced theory](advanced.en.md), [expert theory](expert.en.md), [quiz](quiz.en.md)
