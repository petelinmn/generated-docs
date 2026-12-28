---
title: "CAP and PACELC: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 07-cap-and-pacelc
part: 2
tags: [cap-theorem, pacelc, partition-tolerance, availability, linearizability, latency-consistency-tradeoff, network-partition]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# CAP and PACELC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Consistency models](../06-consistency-models/basics.en.md), [Replication basics](../05-replication-basics/basics.en.md) · **Time:** ~1.5 h

The **CAP theorem** (Brewer, proved by Gilbert and Lynch) is the most quoted and most misunderstood statement about distributed systems. This module formulates it precisely and shows on a model **what** a system chooses during a network partition.

## What this module is about

The shop has one item left and the copies of the stock lie in two regions. Two customers pressed "buy" at the same time each in their own region. One can require the sale to be agreed with the other region (reliable but slow and a refusal when the link is cut) or answer at once from the local copy (fast and always but the item is sold twice). The CAP theorem describes this choice under a partition and PACELC complements it: even without a partition there is a choice between latency and consistency. The module shows both on the example of a stock level. It builds on [module 06](../06-consistency-models/basics.en.md) (linearizability is the "C" in CAP) and [module 05](../05-replication-basics/basics.en.md) (copies and quorums).

By the end of the module the reader can:

- state CAP precisely without "pick two of three";
- explain the choice between consistency and availability under a partition;
- explain the PACELC addition: latency against consistency without a partition;
- classify a system by its behavior (PC/EC, PA/EL) and find the price of a choice.

## What the theorem says

A replicated store has three properties:

- **C** (consistency) — here it is **linearizability** ([module 06](../06-consistency-models/basics.en.md)): reads see the last write.
- **A** (availability) — **every** request to a working node gets a response (not an error and not an endless wait).
- **P** (partition tolerance) — the system keeps working when the network is **split** into parts that cannot exchange messages.

The theorem: during a **network partition** C and A cannot both be provided. The argument is simple: a client wrote a value in one part, another client reads from the other. A node of the second part will either **answer** (possibly with a stale value — C is violated), or **refuse or wait** (A is violated). There is no third option.

> **A catch:** "pick two of three" is an unfortunate formulation. Network partitions **happen** (P is not optional), so the choice is between C and A **during a partition**. While the network is intact you can have both.

## Simulation: CP and AP

Five replicas, the network splits into `{A,B,C}` and `{D,E}`. **CP** mode requires a majority (3 of 5) for a write; **AP** mode accepts a write on any reachable node and after the network heals picks the "last write".

```mermaid
flowchart LR
    subgraph M["majority"]
      A[(A)] --- B[(B)] --- C[(C)]
    end
    subgraph N["minority"]
      D[(D)] --- E[(E)]
    end
    C -. partition .- D
    K1[client: x1] --> M
    K2[client: y1] --> N
```

| Step | CP | AP |
|---|---|---|
| write `x1` on the majority side | accepted on A, B, C | accepted on A, B, C |
| write `y1` on the minority side | **rejected**: 2 of 5 reachable | accepted on D, E |
| state during the partition | A, B, C: `x1`; D, E: empty | A, B, C: `x1`; D, E: `y1` |
| after the network heals | `x1` everywhere | `y1` everywhere: `y1` was written later |

- **CP**: the write on the majority side is accepted, on the minority side **rejected**. After the network heals all replicas hold `x1` — consistent, but the minority's client got an error.
- **AP**: **both** writes are accepted, the replicas diverge for a while, and after healing `y1` "won": the write `x1`, acknowledged to a client, is **silently lost**. This is the price of availability without consistency.

If during the partition each side receives 50 write requests:

| Mode | Accepted on the majority side | Accepted on the minority side |
|---|---|---|
| CP | 50 of 50 | 0 of 50 |
| AP | 50 of 50 | 50 of 50 |


## PACELC: there is a trade-off even without a partition

CAP speaks only about a network partition. **PACELC** (Abadi) adds: *else*, when there is no partition, one still has to choose between **latency** and **consistency**. For a write to be consistent it must be confirmed by several replicas — and that is network time: the latency of a write with `W` confirmations equals the `W`-th fastest answer.

```mermaid
flowchart LR
    C[client] -->|1 ms| A[(near replica)]
    C -->|40 ms| B[(same continent)]
    C -->|120 ms| D[(other continent)]
```

| `W` or `R` | Waits for | Write latency | Read latency |
|---|---|---|---|
| 1 | the near replica | 1 ms | 1 ms |
| 2 | the two nearest | 40 ms | 40 ms |
| 3 | all three | 120 ms | 120 ms |

The consistent configuration (`W=2, R=2`) costs 40 + 40 ms against 1 + 1 ms for the fast one (`W=1, R=1`), which may return a stale value.


## Key points

- CAP: during a partition one chooses between linearizability (C) and availability (A).
- P is not chosen: networks partition.
- "CP" refuses the minority, "AP" accepts writes with divergence and a risk of loss.
- PACELC: even without a partition consistency costs latency.

## An analogy: two cashiers with a shared warehouse

Cashiers in two cities sell the last item. If the link works a cashier can call a colleague and check — the sale is correct but the customer waits for the call. If there is no link a cashier has two ways: to refuse the customer ("cannot check") or to sell at their own risk risking selling one item twice. Whether to call even when the link works is a separate question about what to pay with: the customer's time or the risk of an error.

```mermaid
flowchart TD
    Q{partition?} -->|yes| P{choose}
    P -->|C| PC[refuse: consistent, not available]
    P -->|A| PA[answer locally: available, may diverge]
    Q -->|no| E{choose}
    E -->|C| EC[coordinate: consistent, higher latency]
    E -->|L| EL[answer locally: low latency, may diverge]
```

## A scenario: the last item in two regions

Two regions hold copies of the stock (`stock = 1`); the link between them takes 80 ms, a local answer 2 ms. `PC/EC` mode coordinates the sale with the other region before answering and refuses during a partition; `PA/EL` mode answers from the local copy and replicates later. Two buyers arrive at the same time, one in each region.

```mermaid
sequenceDiagram
    participant U as EU buyer
    participant EU
    participant US
    U->>EU: buy
    alt PC/EC, link up
        EU->>US: coordinate (80 ms)
        US-->>EU: agreed
        EU-->>U: sold in 82 ms
    else PC/EC, partition
        EU-->>U: refused in 2 ms
    else PA/EL
        EU-->>U: sold in 2 ms
        EU--)US: replication later
    end
```

| Mode | Partition | EU | US | Sold with a stock of 1 |
|---|---|---|---|---|
| PC/EC | no | sold, 82 ms | sold out, 82 ms | 1 |
| PC/EC | yes | refused, 2 ms | refused, 2 ms | 0 |
| PA/EL | no | sold, 2 ms | sold, 2 ms | **2** |
| PA/EL | yes | sold, 2 ms | sold, 2 ms | **2** |


### Walkthrough

- `PC/EC` without a partition: one item is sold, the second buyer got "sold out", but both waited 82 ms — the price of consistency without any accident. This is the "E" of PACELC: in normal operation one chooses between latency (L) and consistency (C).
- `PC/EC` during a partition: both were refused in 2 ms, 0 of 1 sold. The data stayed correct but the service is unavailable for writes — choosing C over A. For payments and stock this is often the right choice: a refusal is unpleasant, a double sale is worse.
- `PA/EL`: both buyers got "sold" in 2 ms, with and without a partition; 2 items sold with a stock of 1. The service is fast and always available, but the copies diverged and the discrepancy has to be fixed after the sale: a refund, an apology, compensation. Hence the conclusion: A is not free, its price is inconsistency.
- The CAP theorem speaks only about the partition case: one cannot keep both linearizability and an answer from every live node. The phrase "choose two of three" misleads: P is not chosen, partitions happen by themselves. One chooses what to do during a partition, and PACELC adds the question about normal operation.


## When to use what

| Choice | Properties | When |
|---|---|---|
| PC/EC | always consistent; refusal under partition; latency | payments, stock, unique names |
| PA/EL | always answers fast; copies diverge | feeds, counters, carts with compensation |
| PA/EC | availability under partition, consistency in normal mode | mixed systems |
| PC/EL | a rare variant | — |
| one store in one region | no CAP problem, a single point of failure | small systems |

Comparison: in a bank a transfer is checked before confirmation (PC/EC) while a news feed shows what there is (PA/EL). Many systems allow a choice per operation: a read from a local copy, a stock write through agreement (different consistency levels in Cassandra, Cosmos DB, DynamoDB).

## Try it yourself

1. The link between the regions takes 200 ms. What changes in `PC/EC` mode?
2. Each region holds 2 items (copies of one stock), three purchases are made in turn in EU, US, EU. What happens in `PC/EC` and `PA/EL`?
3. Which mode should a page view counter use?

<details>
<summary>Answers</summary>

1. The latency becomes 202 ms: the price of consistency grows with the distance between regions, and the physical limit of the speed of light cannot be bypassed.
2. `PC/EC`: sold, sold, sold out; the stock is 0 in both copies. `PA/EL` (the copies are not yet synchronised): three sales with a stock of 2, the EU stock is 0 and the US stock is 1: the copies diverge and the third sale went through unchecked.
3. `PA/EL`: a slight inaccuracy of the counter costs nothing, while latency and availability are noticed by every visitor.

</details>


## Summary

- CAP: under a network partition one cannot have both linearizability and an answer from every live node.
- P is not chosen; C or A is chosen during a partition.
- PACELC: without a partition one chooses between latency and consistency.
- Availability is paid for with inconsistency, consistency with latency and refusals.

**Next:** to agree on values without a single leader and survive node failures a consensus algorithm is needed. It is described in the module [Consensus and Raft](../08-consensus-and-raft/basics.en.md).

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- Gilbert, Lynch. Brewer's Conjecture and the Feasibility of Consistent, Available, Partition-Tolerant Web Services, SIGACT News 2002
- Brewer. CAP Twelve Years Later: How the "Rules" Have Changed, IEEE Computer 2012
- Abadi. Consistency Tradeoffs in Modern Distributed Database System Design, IEEE Computer 2012
- Kleppmann. Please stop calling databases CP or AP (martin.kleppmann.com, 2015)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
