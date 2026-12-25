---
title: "Multiple regions and cost: advanced"
lang: en
track: microservices
kind: module
doc: advanced
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Multiple regions and cost: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md): latency and resilience, active-active and active-passive, replication, cost.

## Routing between regions

| Way | How it works | Remark |
|---|---|---|
| DNS | a name resolves to the address of the nearest or healthy region | record caching slows switching |
| anycast | one address is announced from several regions, the network picks the nearest | fast switching, depends on the network |
| a global load balancer | checks health and directs traffic | depends on the provider |

Region-level health checks ([09 · Observability](../09-observability/overview.en.md)) decide when to move traffic away.

## Consistency between regions

In active-active a write can arrive in different regions at the same time. Options:

- **a single primary region for writes** (single leader), local reads: simpler, but writes are slower for remote users;
- **regional ownership** of data: a user's write always goes to their region (residency and low latency);
- **multi-leader with conflict resolution**: last write wins, merge or CRDT; more complex and allows anomalies ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

## Split brain

If the link between regions is cut and both keep accepting writes, the data diverges (**split brain**). Protection: a quorum, a single elected leader, restricting writes on the minority ([distributed systems](../../../distributed-systems/overview.en.md)).

## Failure drills

A region failure cannot be verified on paper alone. Drills (game days, chaos tests) reveal the real RTO and RPO and the bottlenecks: a shared service, a hard-coded address, a lack of capacity in the standby region.

## FinOps

**FinOps** is the practice of managing cloud costs. Typical levers: right-sizing, automatic scaling, committing capacity for a long term, shutting down unused things, cutting cross-region traffic, tiered data storage, limiting the volume of logs and metrics ([09 · Observability](../09-observability/overview.en.md)). Costs are allocated to services and teams so that the owner sees the price of their decision.

## What a second region gives, in numbers

An availability calculation over 30 days with 99.9% for one region, in four variants.

```python
# Availability of regions in numbers: what a second region gives and what it depends on.
def downtime_minutes(availability):
    return (1 - availability) * 30 * 24 * 60

region = 0.999
parallel = 1 - (1 - region) ** 2                 # independent failures
with_shared = parallel * 0.999                   # one shared global dependency
with_failover = region + (1 - region) * region * 0.9   # the switch works 9 times of 10

for name, value in [("one region", region), ("two independent", parallel),
                    ("two, switch 90%", with_failover), ("two, shared dep", with_shared)]:
    print(f"{name:<17}{value:.4%}  {downtime_minutes(value):6.2f} min/month")
```

Output:

```text
one region       99.9000%   43.20 min/month
two independent  99.9999%    0.04 min/month
two, switch 90%  99.9899%    4.36 min/month
two, shared dep  99.8999%   43.24 min/month
```

Two independent regions with an instant switch give almost no downtime — that is the ideal. If the switch succeeds 9 times out of 10, downtime grows to 4.36 minutes. One shared dependency with 99.9% availability (names, identity, configuration) cancels the gain: 43.24 minutes against 43.20 for one region.

The calculation assumes independent failures, and rolling one bug out to both regions is not independent; the switching time itself is not counted either. So money goes first into having no shared dependencies and a rehearsed switch, and only then into capacity of the second region.

## When to use

| Situation | Approach |
|---|---|
| a write must be consistent | a single primary region for writes |
| users are tied to a region | regional data ownership |
| a failure plan must be verified | region failure drills |
| spending grows and it is unclear on what | allocating costs to services and teams |
| not suitable: multi-leader without a conflict strategy | data divergence |

## Try it yourself

1. Why does DNS slow switching on failure?
2. What is split brain and how is it prevented?
3. Which FinOps levers reduce the cost of cross-region traffic?

<details><summary>Answers</summary>

1. Clients and resolvers cache records for the TTL, so part of the traffic goes to the failed region for a while.
2. Both regions keep accepting writes when the link is lost, and the data diverges; it is prevented by a quorum and a single elected leader.
3. Less replication of heavy data, compression, regional data ownership, caching near the user.

</details>

## Common mistakes

- ❌ A standby region without the needed capacity.
- ❌ Hard-coded region addresses in code.
- ❌ Costs not tied to services and teams.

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
