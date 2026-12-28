---
title: "Multiple regions and cost: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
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

An analogy: a chain of shops. With one shop, people in another city have far to go, and closing it leaves everyone without shopping. Several shops in different cities solve both problems but cost more to run.

A **region** is a separate geographic cloud site with its own data centres. The speed of light limits latency: between continents it is measured in hundreds of milliseconds.

```mermaid
flowchart LR
    A[user in Asia] -->|10 ms| RA[asia region]
    A -.->|180 ms| RU[us region]
    A -.->|220 ms| RE[eu region]
```

| Situation | Served by | Network round trip |
|---|---|---|
| all regions up, a user in Asia | `asia` | 10 ms |
| `asia` failed, a user in Asia | `us` | 180 ms |
| only `eu` left, a user in the US | `eu` | 110 ms |
| a single `eu` region, a user in Asia | `eu` | 220 ms |


### Walkthrough

- While all regions work, a user in Asia is served by the nearest one (`asia`, 10 ms).
- If `asia` fails, the traffic goes to the nearest of the rest (`us`, 180 ms): the service is available but slower.
- If only `eu` is left, an American user gets 110 ms.
- A single `eu` region gives an Asian user 220 ms all the time, and its failure would stop the service.
- The latencies are illustrative; real ones depend on distance and the network.


## Placement models

| Model | How it works | Pros | Cons |
|---|---|---|---|
| one region | everything in one place | simple and cheap | long latency, a region failure stops everything |
| active-passive | one region serves, a second on standby | simpler consistency, survives failure | the standby is idle, switching takes time |
| active-active | regions serve traffic at the same time | low latency, high availability | complicated consistency, write conflicts |

## Data replication

For a region to take traffic it must have the data. It is replicated from region to region.

```mermaid
sequenceDiagram
    participant C as Client
    participant P as Primary region
    participant R as Second region
    Note over C,R: asynchronous replication
    C->>P: write
    P-->>C: confirmed
    P-)R: copy, later
    Note over P: the region fails, the copy never arrived - the write is lost
    Note over C,R: synchronous replication
    C->>P: write
    P->>R: copy
    R-->>P: written
    P-->>C: confirmed (+110 ms)
```

At 200 writes per second asynchronous replication loses at most this many writes on failure:

| Copy lag | Writes at risk |
|---|---|
| 0.05 s | up to 10 |
| 1 s | up to 200 |
| 5 s | up to 1000 |
| synchronous replication | 0, but every write waits for the remote region |


### Walkthrough

- **Asynchronous replication**: a write is acknowledged at once, the copy lags by `lag`. If the primary region fails, the latest writes within the lag are lost. At 200 writes per second and a 1 s lag up to 200 writes are lost, at 5 s up to 1000. The allowed loss measured in time is called the **RPO** (recovery point objective).
- **Synchronous replication**: a write is acknowledged after it is written to the remote region. There is no loss, but each write waits for the remote region (+110 ms in the example).
- The choice depends on the data: payment records usually need zero loss, feeds and caches tolerate lag ([04 · Data in microservices](../04-data-management/overview.en.md)).
- **RTO** (recovery time objective) is the allowed recovery time after a failure.

## Cost

Several regions cost more: more compute, traffic between regions, standby capacity.

A rough calculation: a node costs 100 a month, cross-region traffic 0.02 per GB, 10 nodes in each region, 5000 GB replicated to each additional region.

```mermaid
flowchart LR
    T[cost] --> C[nodes in all regions]
    T --> R[replication traffic]
    C --> I[including idle standby]
```

| Configuration | Compute | Traffic | Total | Of which idle |
|---|---|---|---|---|
| one region | 1000 | 0 | 1000 | 0 |
| active-passive, 2 regions | 2000 | 100 | 2100 | 1000 |
| active-active, 3 regions | 3000 | 200 | 3200 | 0 |


### Walkthrough

- The values are illustrative, but the structure holds.
- Two active-passive regions cost twice as much in compute, and half the capacity sits idle as standby.
- Three active-active regions cost three times as much, but the capacity is used everywhere and no standby sits idle. The price is replication traffic and harder consistency.
- The main conclusion: multi-region is justified by availability and latency requirements, not done "just in case".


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

1. In the latency example the `asia` region has failed and the user lives in the US. What latency do they get?
2. The copy lags by 0.5 s with 200 writes per second. How many writes can be lost?
3. In the cost calculation each region has 5 nodes instead of 10, with the same replication volume. What does active-passive cost?

<details><summary>Answers</summary>

1. 10 ms: the user is served by their own region, the `asia` failure does not concern them.
2. Up to 100 writes (200 × 0.5).
3. Compute 1000 and traffic 100, 1100 in total: two sites of 5 nodes at 100 each and 5000 GB replicated at 0.02.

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
