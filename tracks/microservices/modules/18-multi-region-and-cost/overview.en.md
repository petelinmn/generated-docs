---
title: "Multiple regions and cost"
lang: en
track: microservices
kind: module
doc: overview
slug: 18-multi-region-and-cost
part: 3
levels: [1, 2, 3, 4]
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Multiple regions and cost

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

One region is a single point of failure and a long latency for remote users. Several regions bring the system closer to users and survive a region failure, but the price is data replication with a risk of loss, complicated consistency and a higher cost. The module teaches how to weigh these trade-offs: where active work in several regions is needed, where a standby is enough, and what it costs.

## Key ideas

- A region is a separate site; a region failure is a rare but real scenario.
- Several regions reduce latency for remote users and raise resilience.
- Active-active serves traffic everywhere; active-passive keeps a standby that sits idle.
- Asynchronous replication is fast but loses the latest writes on failure (RPO).
- Synchronous replication loses no data, but every write waits for the remote region.
- Data placement requirements (law) limit where users' data may be stored.
- Cost grows with the number of regions, traffic between them and idle standby capacity.

## Minimal example

```python
# Multi-region latency and failover: nearest region wins; when it fails, users pay a latency penalty.
RTT_MS = {("eu", "eu"): 10, ("eu", "us"): 110, ("eu", "asia"): 220, ("us", "us"): 10, ("us", "eu"): 110, ("us", "asia"): 180,
          ("asia", "asia"): 10, ("asia", "eu"): 220, ("asia", "us"): 180}

def serve(user_region, regions_up):
    best = min(regions_up, key=lambda r: RTT_MS[(user_region, r)])
    return best, RTT_MS[(user_region, best)]

print("all regions up, asia user:", serve("asia", ["eu", "us", "asia"]))
print("asia down, asia user      :", serve("asia", ["eu", "us"]))
print("only eu left, us user     :", serve("us", ["eu"]))
print("single region (eu), asia  :", serve("asia", ["eu"]))
```

Output:

```text
all regions up, asia user: ('asia', 10)
asia down, asia user      : ('us', 180)
only eu left, us user     : ('eu', 110)
single region (eu), asia  : ('eu', 220)
```

## When to use and when not

- ✅ Users all over the world and latency is critical.
- ✅ The availability requirement is higher than one region gives.
- ❌ Do not deploy several regions "just in case": cost and complexity.
- ❌ Do not store personal data where the law forbids it.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | latency and resilience, replication, cost on models |
| [2. Advanced](advanced.en.md) | active-active and active-passive, routing, consistency, data residency, FinOps |
| [3. Expert](expert.en.md) | gotchas, split brain, traffic cost, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: anti-patterns](../17-antipatterns/overview.en.md)
- Next module: [19 · A whole system walk-through](../19-case-study/overview.en.md)
- [Replication in distributed systems](../../../distributed-systems/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Cloud](../../../cloud/overview.en.md)
- [Track glossary](../../glossary.en.md)
