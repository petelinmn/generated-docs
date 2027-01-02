---
title: "Sharding"
lang: en
track: mongodb
kind: module
doc: overview
slug: 12-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Sharding

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Sharding** spreads a collection over several replica sets. The client works with `mongos`, which routes queries by the **shard key**. The choice of key decides whether the load is even and queries are targeted.

## Key ideas

- The key decides everything
- Queries with the key are targeted
- The key is not monotonic
- `mongos` is the only entry
- Shard only when needed

## Minimal example

```javascript
const p = q => db.orders.find(q).explain().queryPlanner.winningPlan;
print(p({ customerId: 7 }).stage, p({ customerId: 7 }).shards.length);
print(p({ total: 5 }).stage, p({ total: 5 }).shards.length)
```

```text
SINGLE_SHARD 1
SHARD_MERGE 2
```

## When you need this

- **Needed:** volume or writes beyond one set.
- **Too early:** while indexes and vertical growth help.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the cluster and distribution |
| [2. Advanced](advanced.en.md) | targeting, monotonic key, uniqueness |
| [3. Expert](expert.en.md) | ranges, balancer, resharding |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: the storage engine](../13-storage-engine/overview.en.md)
- [Data modeling](../04-data-modeling/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
