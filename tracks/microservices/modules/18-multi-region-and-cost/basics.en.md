---
title: "Multiple regions and cost: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Multiple regions and cost: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

In the previous modules the system lived in one region. But one region has two problems: users far away get a high latency, and a region failure stops the service. The module shows how several regions solve these problems and what that costs. By the end the reader can:

- explain how regions improve latency and resilience;
- distinguish active-active from active-passive;
- estimate data loss on failure (RPO) and choose the replication type;
- roughly price a configuration.

The module relies on resilience ([06 · Resilience](../06-resilience/overview.en.md)), data ([04 · Data in microservices](../04-data-management/overview.en.md)), consistency ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)) and deployment ([12 · Deployment and releases](../12-deployment/overview.en.md)); replication theory is in [distributed systems](../../../distributed-systems/overview.en.md).

## Latency and resilience

An analogy: a chain of shops. With one shop, residents of another city have a long drive, and closing the shop leaves everyone without purchases. Several shops in different cities solve both problems, but cost more to maintain.

A **region** is a separate geographic site of a cloud with its own data centres. The speed of light limits latency: between continents it is measured in hundreds of milliseconds.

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

### Walkthrough

- While all regions work, a user from Asia is served by the nearest region (`asia`, 10 ms).
- If the `asia` region failed, traffic goes to the nearest of the rest (`us`, 180 ms): the service is available but slower.
- If only `eu` remains, a US user gets 110 ms.
- A single `eu` region always gives an Asian user 220 ms, and its failure would stop the service.
- The latency values are conventional; real ones depend on distance and the network.

## Placement models

| Model | How it works | Pros | Cons |
|---|---|---|---|
| one region | everything in one place | simple and cheap | long latency, a region failure stops everything |
| active-passive | one region serves, a second on standby | simpler consistency, survives failure | the standby is idle, switching takes time |
| active-active | regions serve traffic at the same time | low latency, high availability | complicated consistency, write conflicts |

## Data replication

For a region to accept traffic, it must have the data. It is replicated from region to region.

```python
# Cross-region replication: asynchronous replication is fast but can lose the last writes on failover.
def failover(writes_per_sec, replication_lag_s):
    lost = writes_per_sec * replication_lag_s       # writes not yet replicated when the primary dies
    return lost

for lag in (0.05, 1, 5):
    print(f"lag {lag:4}s at 200 writes/s -> up to {failover(200, lag):6.0f} writes lost on failover (RPO)")
print("synchronous replication: 0 lost, but every write waits for the remote region (+110 ms RTT)")
```

Output:

```text
lag 0.05s at 200 writes/s -> up to     10 writes lost on failover (RPO)
lag    1s at 200 writes/s -> up to    200 writes lost on failover (RPO)
lag    5s at 200 writes/s -> up to   1000 writes lost on failover (RPO)
synchronous replication: 0 lost, but every write waits for the remote region (+110 ms RTT)
```

### Walkthrough

- **Asynchronous replication**: a write is acknowledged at once, the copy lags by `lag`. If the primary region fails, the latest writes within the lag are lost. At 200 writes per second and a 1 s lag up to 200 writes are lost, at 5 s up to 1000. The allowed loss measured in time is called the **RPO** (recovery point objective).
- **Synchronous replication**: a write is acknowledged after it is written to the remote region. There is no loss, but each write waits for the remote region (+110 ms in the model).
- The choice depends on the data: payment records usually need zero loss, feeds and caches tolerate lag ([04 · Data in microservices](../04-data-management/overview.en.md)).
- **RTO** (recovery time objective) is the allowed recovery time after a failure.

## Cost

Several regions cost more: more compute, traffic between regions, standby.

```python
# Cost model: replicas, cross-region traffic and idle standby capacity add up.
NODE_COST = 100        # assumed monthly cost of one node
TRAFFIC_GB_COST = 0.02 # assumed cost of 1 GB of cross-region traffic

def monthly(regions, nodes_per_region, replicated_gb, active_active=True):
    nodes = regions * nodes_per_region
    idle_share = 0 if active_active else (regions - 1) / regions
    compute = nodes * NODE_COST
    traffic = replicated_gb * (regions - 1) * TRAFFIC_GB_COST
    return compute, traffic, compute * idle_share

for label, regions, active in (("single region", 1, True), ("active-passive x2", 2, False), ("active-active x3", 3, True)):
    compute, traffic, idle = monthly(regions, 10, 5000, active)
    print(f"{label:18} compute={compute:5.0f} traffic={traffic:5.0f} total={compute + traffic:5.0f} idle={idle:5.0f}")
```

Output:

```text
single region      compute= 1000 traffic=    0 total= 1000 idle=    0
active-passive x2  compute= 2000 traffic=  100 total= 2100 idle= 1000
active-active x3   compute= 3000 traffic=  200 total= 3200 idle=    0
```

### Walkthrough

- The values are conventional (100 per node, 0.02 per GB), but the structure is right.
- Two active-passive regions cost twice as much in compute, and half of the capacity sits idle as a standby (`idle=1000`).
- Three active-active regions cost three times as much, but the load is used everywhere and there is no idle standby. The price is replication traffic and the complexity of consistency.
- The main conclusion: multi-region is justified by availability and latency requirements, not "just in case".

## Data and the law

Data protection laws (for example GDPR) can require keeping citizens' data in a certain jurisdiction. This is **data residency**. Then a user's data is tied to a "home" region and not replicated everywhere, and the model is split by the user's region.

## A scenario: the shop expands to a second continent

The shop runs in one European region. Customers appeared in Asia and complain about slowness: every request goes halfway around the world. At the same time the business asks that the service not stop when a region fails. Let us see how to make the decisions.

### Step 1. Requirements in numbers

Before drawing an architecture we formulate requirements:

- The target latency for Asian customers.
- The allowed downtime per year (availability).
- RPO and RTO for different data: for payments loss is unacceptable, for product views losing the last minutes is acceptable.
- Legal constraints: whether Asian customers' data may be stored in Europe.

Without numbers the argument "is a second region needed" turns into a matter of taste.

### Step 2. What to replicate

Not all data is needed everywhere. The product catalogue is read often and changes rarely: it can be replicated asynchronously and cached near the customer. Carts and sessions are tied to the customer: they are stored in their region. Orders and payments need strict consistency: writes stay in one primary region, or the customer's data is pinned to a home region.

### Step 3. Choosing a model

| Part of the system | Model | Why |
|---|---|---|
| catalogue, static content | active-active, a cache nearby | reads, lag is acceptable |
| carts and sessions | regional | tied to the customer |
| orders and payments | one primary region for writes or regional ownership | consistency matters more than latency |
| analytics | asynchronous replication to a central store | latency is not critical |

### Step 4. Routing and failure

Requests go to the nearest healthy region by health checks ([09 · Observability](../09-observability/overview.en.md)). On a region failure traffic moves to the neighbour, which must have enough capacity and data. This must be verified by drills, not assumed.

### Step 5. Cost

We count compute in each region, standby, cross-region traffic, storing copies, extended logs and metrics. We compare with the benefit: how much revenue Asian customers bring, what a loss during downtime costs. If the benefit is small, a cache and several availability zones in one region are enough.

### Step 6. Gradualness

It is better to introduce regions gradually: first a cache and static content near customers, then catalogue reads, then regional customer data, and only in the end writes. Each step gives a latency gain and allows measuring the cost.

### What is most often underestimated

- Shared dependencies: a single authentication provider or database makes the second region useless when the shared part fails.
- An untested standby: on failure there is not enough capacity and limits.
- The cost of traffic between regions.
- The complexity of resolving write conflicts.
- Legal data placement requirements.

The rule: first requirements and numbers, then the minimal solution, then expansion as the need is confirmed.

## When to use

| Situation | Approach |
|---|---|
| users on several continents | active-active or regional clusters |
| survive a region failure, traffic mostly in one | active-passive |
| payments and orders | synchronous replication or a single primary region for writes |
| user data regulated by law | data residency, regional databases |
| not suitable: several regions for a small system | costs without benefit |

Comparison of approaches:

| Criterion | One region | Active-passive | Active-active |
|---|---|---|---|
| latency for remote users | high | high (until failure) | low |
| survives a region failure | no | yes (with switch delay) | yes |
| data loss on failure | n/a | possible (RPO) | possible, conflicts |
| cost | baseline | ×2 with idle standby | ×N, load is used |
| complexity | low | medium | high |

## Try it yourself

1. In the latency model disable the `asia` region but let the user live in `us`. What results?
2. In the replication model set a lag of 0.5 s. How many writes can be lost?
3. In the cost model set 5 nodes per region. How much does the active-passive configuration cost?

<details><summary>Answers</summary>

1. `('us', 10)`: the user is served by their own region, the failure of `asia` does not affect them.
2. Up to 100 writes (200 × 0.5).
3. Compute 1000 and traffic 100, 1100 in total: two sites of 5 nodes at 100 each and replication of 5000 GB at 0.02.

</details>

## Common beginner mistakes

- ❌ Assuming several regions automatically give resilience without testing failure.
- ❌ Not setting RPO and RTO.
- ❌ Synchronous replication everywhere: every write pays in latency.
- ❌ Forgetting the cost of cross-region traffic.
- ❌ Ignoring data placement law.

## Summary

- Regions bring the service closer to users and allow surviving a region failure.
- Active-active serves everywhere, active-passive keeps a standby.
- Asynchronous replication is fast but has an RPO; synchronous loses no data but is slow.
- Cost grows with regions, traffic and idle standby.
- Data may be tied to a region by law.

**Next:** how to assemble all the patterns into one system, and in which order to introduce them, is in module [19 · A whole system walk-through](../19-case-study/overview.en.md).

## Related materials

- [Previous module: anti-patterns](../17-antipatterns/overview.en.md)
- Next module: [19 · A whole system walk-through](../19-case-study/overview.en.md)
- [Replication in distributed systems](../../../distributed-systems/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Cloud](../../../cloud/overview.en.md)

## Sources

- [Microsoft. Multi-region deployment](https://learn.microsoft.com/azure/architecture/reference-architectures/containers/aks-multi-region/aks-multi-cluster)
- [AWS. Multi-Region fundamentals](https://docs.aws.amazon.com/whitepapers/latest/aws-multi-region-fundamentals/aws-multi-region-fundamentals.html)
- [Google SRE Book. Managing Critical State](https://sre.google/sre-book/managing-critical-state/)
- [FinOps Foundation. Framework](https://www.finops.org/framework/)
