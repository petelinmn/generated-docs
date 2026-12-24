---
title: "Multiple regions and cost: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Multiple regions and cost: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

Latency between regions is bounded by physics: light in optical fibre covers about 200 km per millisecond, so the round-trip latency between continents does not fall below several tens of milliseconds, and in practice is higher. Hence the trade-off: **synchronous writes between distant regions are costly in latency**, while asynchronous ones give an RPO > 0.

The CAP theorem and its refinement (PACELC) describe the choice under a network partition: sacrifice consistency or availability, and without a partition latency or consistency ([distributed systems](../../../distributed-systems/overview.en.md)). Multi-region databases (globally distributed SQL, multi-leader NoSQL) implement different points of this trade-off.

## Reference

| Concept | Meaning |
|---|---|
| region / availability zone | a geographic site / an isolated zone within it |
| RPO | the allowed data loss in time |
| RTO | the allowed recovery time |
| active-active / active-passive | all active / a standby |
| single leader / multi-leader | one region accepts writes / several |
| split brain | divergence when the link is cut |
| data residency | requirements on where data is stored |
| egress | outgoing traffic, as a rule paid |
| right-sizing | matching resource sizes to the real load |

## Gotchas

### Availability zones and regions

Several **availability zones** within a region are cheaper and simpler than multi-region and protect against the failure of a data centre. Multi-region is needed for a region failure and for the latency of remote users; several zones are often enough.

### Shared dependencies

Regional independence is broken by a shared service: a single database, a single authentication provider, a global queue. A failure of the shared part stops all regions.

### An untested standby

A standby region that never took real traffic often cannot cope on failure: not enough capacity, limits, warm caches or current configuration.

### Write conflicts

In active-active one entity can change in two regions. "Last write wins" silently loses a change; merge, CRDTs or tying ownership to a region are needed ([07 · Sagas and consistency](../07-sagas-and-consistency/overview.en.md)).

### Traffic cost

Outgoing cross-region traffic is paid and grows with the volume of replication, logs and telemetry. It often becomes a large expense item that surprises the team.

### Law and replication

Replicating personal data to another region may violate residency requirements. The decision is made together with lawyers and before choosing the architecture.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| several zones in one region | cheap, protects against a data centre failure | does not protect against a region failure |
| active-passive | simpler consistency | idle standby, switching time |
| active-active | latency and availability | complexity, conflicts, cost |
| regional data ownership | residency, low latency | complicated cross-region operations |

The trade-off: **latency, consistency, availability and cost**. Start with several zones and add regions when the requirement really appears.

## Interview questions

## Multi-region and cost checklist

1. Target RPO and RTO are set for every kind of data.
2. A region model (active-active or active-passive) is chosen and justified.
3. It is known which data allows asynchronous replication and which does not.
4. Data placement requirements (law) are taken into account.
5. Region failure drills have been run.
6. The cost (compute, cross-region traffic, standby) is estimated and tracked.
7. Write conflicts between regions are planned for.

## Interview questions

<details><summary>1. How does active-active differ from active-passive?</summary>

Active-active: all regions serve traffic, low latency and high availability, but consistency and conflicts are complex. Active-passive: one serves, the others are on standby, simpler, but the standby is idle and switching takes time.

</details>

<details><summary>2. What are RPO and RTO?</summary>

RPO is the allowed data loss in time (determined by replication lag); RTO is the allowed recovery time after a failure.

</details>

<details><summary>3. What is the difference between synchronous and asynchronous replication?</summary>

Synchronous acknowledges a write after the remote copy: no loss but higher latency. Asynchronous acknowledges at once: fast, but the latest writes are lost on failure.

</details>

<details><summary>4. What is split brain?</summary>

Data divergence when regions keep accepting writes independently after losing the link; prevented by a quorum and a single leader.

</details>

<details><summary>5. How do availability zones differ from regions?</summary>

A zone is an isolated part of a region: protects against a data centre failure more cheaply. A region is a separate site: protects against a region failure and brings the service closer to users.

</details>

<details><summary>6. How are write conflicts resolved in active-active?</summary>

A single primary region for writes, regional data ownership, or multi-leader with conflict resolution (merge, CRDT).

</details>

<details><summary>7. What is data residency?</summary>

A requirement to store and process data in particular regions or countries; it limits replication.

</details>

<details><summary>8. Why are region failure drills needed?</summary>

The real RTO and RPO and the bottlenecks (shared dependencies, a standby's lack of capacity) are visible only when tested.

</details>

<details><summary>9. Gotcha: does a second region guarantee availability?</summary>

No: shared dependencies (authentication, database, queue) and an untested standby negate the benefit.

</details>

<details><summary>10. Gotcha: why does cost grow with replication to several regions?</summary>

Cross-region (outgoing) traffic, which is paid, grows, as do compute resources and standby.

</details>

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
