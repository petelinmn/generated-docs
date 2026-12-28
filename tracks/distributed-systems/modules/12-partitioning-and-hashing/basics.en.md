---
title: "Partitioning and hashing: basics"
lang: en
track: distributed-systems
kind: module
doc: basics
slug: 12-partitioning-and-hashing
part: 3
tags: [partitioning, sharding, consistent-hashing, rendezvous-hashing, virtual-nodes, rebalancing, hot-key, range-partitioning]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Partitioning and hashing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication basics](../05-replication-basics/basics.en.md), [Fundamentals](../01-fundamentals/basics.en.md) · **Time:** ~3 h

When data does not fit on one node or it cannot take the writes, the data is split into **partitions** (shards). This is not replication: copies add availability, partitions add capacity; in practice both are used.

## What this module is about

When there are more orders than fit on one node or than it can write, data is split into parts (partitions, shards). This is not replication: copies give availability, parts give capacity and in practice both are used. The main question is by what rule a key lands in a partition: it determines the evenness of load, the cost of queries and the volume of data moved when a node is added. The module shows division by range and by hash, consistent hashing and the hot key problem. The running example is 4000 shop orders and four shards. It builds on [module 05](../05-replication-basics/basics.en.md) (copies), [module 11](../11-crdt/basics.en.md) (independent replicas); the structure of hash tables is in [algorithms](../../../algorithms/overview.en.md).

By the end of the module the reader can:

- compare division by range and by hash by load and by queries;
- explain why `hash(key) % N` is bad when the number of nodes changes and how consistent hashing solves it;
- find a hot key and name ways to relieve it;
- understand which queries go to one shard and which to all.

## Why not hash mod N

The simplest assignment: `hash(key) % N`. The load is even, but see what happens when a node is added.

| `hash(key)` | owner with N=4 | owner with N=5 | moves |
|---|---|---|---|
| 1 | n2 | n2 | no |
| 5 | n2 | n1 | yes |
| 10 | n3 | n1 | yes |
| 17 | n2 | n3 | yes |
| 22 | n3 | n3 | no |

The remainders of division by 4 and by 5 repeat with a period of 20 and coincide for only four values out of twenty (0, 1, 2, 3). So going from 4 to 5 nodes moves about 80% of the keys: the whole cache misses and the cluster is busy copying.

The hash must be the same in all processes and runs (for example MD5 or MurmurHash), otherwise one and the same key gets different owners.


## Consistent hashing

Nodes and keys are mapped onto a hash **ring**; a key belongs to the first node clockwise. A new node takes only the arcs before its points.

```mermaid
flowchart LR
    subgraph before["ring before"]
        direction LR
        A1((n1 · 10)) --> B1((n2 · 40)) --> C1((n3 · 70)) --> A1
    end
    subgraph after["n4 added at point 55"]
        direction LR
        A2((n1 · 10)) --> B2((n2 · 40)) --> D2((n4 · 55)) --> C2((n3 · 70)) --> A2
    end
    before --> after
```

| Key (position) | Before | After |
|---|---|---|
| 5 | n1 | n1 |
| 30 | n2 | n2 |
| 50 | n3 | n4 |
| 65 | n3 | n3 |
| 90 | n1 | n1 |

Only the keys of the arc (40, 55] change owner, and they go to the **new node**. With 10,000 keys going from 4 to 5 nodes (100 points per node) 22.0% of keys move and none is shuffled between the old nodes.


## Virtual nodes

With one point per node the arcs come out unequal. Each node gets many points — **virtual nodes** (vnodes). The distribution of 10,000 keys over five nodes (2000 per node on average):

| vnodes per node | min | max | max/avg |
|---|---|---|---|
| 1 | 873 | 3221 | 1.61 |
| 10 | 1207 | 3722 | 1.86 |
| 100 | 1607 | 2198 | 1.10 |
| 1000 | 1929 | 2044 | 1.02 |

The trend is visible but not monotonic: on this data 10 points were even worse than one. Even load appears with hundreds of points.


## Rendezvous hashing

An alternative without a ring: compute the score `h(node, key)` of every node for the key and pick the maximum.

| Node | score for `user:1` with 4 nodes | after adding n5 |
|---|---|---|
| n1 | 41 | 41 |
| n2 | 87 (owner) | 87 |
| n3 | 12 | 12 |
| n4 | 55 | 55 |
| n5 | — | 93 (new owner) |

The scores of the old nodes do not change, so a key moves only if the new node has the highest score. With 10,000 keys going from 4 to 5 nodes 20.6% move and max/avg is 1.03 without any vnodes; the price is scanning all nodes for every key.


## What to remember

- A partition is a part of the data; every key has exactly one owning partition.
- `hash mod N` moves most keys when N changes.
- Consistent hashing and rendezvous move only the share of the new node.
- Virtual nodes even out the load.
- Ranges give efficient range queries but create a hot edge.
- A hot key needs its own solution: split, cache, redirect reads.

## An analogy: a card file spread over several cabinets

Customer cards do not fit in one cabinet. They can be filed alphabetically (cabinets "A–G", "H–K" ...): convenient for searching a range but "Smith" holds half the customers and the queue will be at one cabinet. They can be filed by a random "number" from the surname: the load is even but "all customers starting with S" lie everywhere. And if the number of cabinets changes a plain "number % cabinets" requires moving almost all cards; tricks like a ring let you move only a share.

```mermaid
flowchart LR
    K[key] --> F{partition function}
    F -->|range of id| R[shard by interval]
    F -->|hash of key| H[shard by hash]
    F -->|ring| C[consistent hashing]
    R --> Q1[range queries touch few shards]
    H --> Q2[even load, range queries touch all]
```

## A scenario: 4000 orders and four shards

Order identifiers grow with time: 4000 orders, 400 a day. The last 1600 belong to the "sale hour" in which only 20 popular customers buy. There are four shards and three partitioning rules are compared: by id range (1000 per shard), by hash of the id and by hash of the customer.

```mermaid
flowchart LR
    O["order: id, customer, day"] --> R["id range"]
    O --> I["hash of id"]
    O --> C["hash of customer"]
    R --> R1["all fresh writes go to the last shard"]
    I --> I1["even, but a customer query goes to all shards"]
    C --> C1["a customer query goes to one shard, hot customers overload it"]
```

**1. The whole write flow is the 1000 newest orders:**

| Rule | shard 0 | shard 1 | shard 2 | shard 3 |
|---|---|---|---|---|
| id range | 0 | 0 | 0 | 1000 |
| hash of id | 245 | 258 | 271 | 226 |

**2. The sale hour (1600 orders, 400 per shard on average), numbers sorted in ascending order:**

| Rule | load on shards | max/avg |
|---|---|---|
| hash of customer | 160, 320, 400, 720 | 1.80 |
| hash of order id | 389, 390, 410, 411 | 1.03 |

**3. Which shards a query touches:**

| Query | Partitioning | Shards |
|---|---|---|
| orders of customer c7 | by customer | 0 |
| orders of customer c7 | by order id | 0, 1, 2, 3 (scatter-gather) |
| orders of day 3 | by id range | 0, 1 |
| orders of day 3 | by hash of id | 0, 1, 2, 3 |


### Walkthrough

- Table 1: writing goes to the last 1000 orders. With division by id range all of them landed in shard 3: the other three are idle and one chokes. A monotonically growing key under range division is a classic trap. The hash of the id spread the same flow almost evenly: 245, 258, 271, 226.
- Table 2: during the sale hour 20 customers buy. Division by the customer hash gives a skew: the busiest shard gets 720 orders at an average of 400 (`max/avg 1.80`) and the lightest 160. A hot key cannot be levelled by a hash: all its requests by definition go to one shard. The hash of the order id gives 1.03 but breaks the queries of table 3.
- Table 3: the query "orders of customer c7" goes to one shard `[0]` under division by customer and to all four under division by order id (scatter-gather: ask everyone and collect). The query "orders of day 3" touches two shards under range division and all four under hashing. Choosing the partition key is choosing which queries will be cheap.
- Fighting a hot key: adding a random suffix to the key (`customer#k` where `k` takes 8 values) and collecting the result from several shards; in this example such "salt" lowers the skew from 1.80 to 1.30 at the price that reading a customer goes to several shards.
- The second problem, covered above: with `hash(key) % N` adding a node moves about 80% of keys and on a consistent hashing ring about 22% and only to the new node. Virtual nodes even out the arcs of the ring.

## When to use what

| Way | Suits | Weak spot |
|---|---|---|
| a range by key | range queries, ordered traversal | a hot "tail" partition with growing keys |
| a hash of the key | even load | range queries go to all shards |
| `hash % N` | simplicity, a constant number of nodes | mass movement when `N` changes |
| consistent hashing | adding nodes with little movement | virtual nodes are needed for evenness |
| a partition directory | flexibility | a separate service that must be replicated |

Comparison: the same questions arise when choosing an index in a database and a partition key in Kafka ([partitions and keys](../../../kafka/overview.en.md)): the key determines order, evenness and the cost of queries. Ready solutions hide the mechanics (Cassandra, DynamoDB, Redis Cluster, MongoDB) but responsibility for choosing the key stays with you.

## Try it yourself

1. Raise the number of shards to 8 with partitioning by the customer hash in the sale hour. Does the skew disappear?
2. Which shards does the query "orders of day 3" touch under range division?
3. Why can a hash whose value changes between process runs not be used for distribution?

<details>
<summary>Answers</summary>

1. No, it got worse: `max/avg 2.0` and only 7 of 8 shards are busy. Twenty customers do not spread over eight shards evenly; more nodes do not cure hot keys.
2. Shards 0 and 1: the identifiers of day 3 lie on the border of the intervals 0–999 and 1000–1999.
3. Such a hash (usually because of a random per-process "salt") gives different values in different processes so one and the same key would land in different shards; a stable hash (MD5, MurmurHash) is needed.

</details>

## Summary

- Partitions give capacity, copies give availability; usually both are needed.
- A range suits range queries but with growing keys overloads the last partition; a hash gives even load but scatters ranges.
- `hash % N` moves almost all keys when `N` changes; consistent hashing moves a share.
- A hot key is not cured by a hash: a "salt" or a cache is needed.

**Next:** in partitioned systems schemes without a dedicated leader where any node accepts a write are popular. How they are built and what they pay is in the module [Dynamo and leaderless replication](../13-dynamo-and-leaderless/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- Karger et al. Consistent Hashing and Random Trees, STOC 1997
- Thaler, Ravishankar. Using Name-Based Mappings to Increase Hit Rates (rendezvous hashing), 1998
- DeCandia et al. Dynamo: Amazon's Highly Available Key-value Store, SOSP 2007
- Kleppmann. Designing Data-Intensive Applications, глава 6 / chapter 6
