---
title: "Sharding: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Sharding: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Targeted and broadcast queries

```javascript
const p = q => db.orders.find(q).explain().queryPlanner.winningPlan;
print(p({ customerId: 7 }).stage, p({ customerId: 7 }).shards.length);
print(p({ total: 5 }).stage, p({ total: 5 }).shards.length)
```

```text
SINGLE_SHARD 1
SHARD_MERGE 2
```

A query with the key goes to one shard, without it to all (scatter-gather).

## A monotonic key

```javascript
sh.shardCollection("shop.events", { ts: 1 });        // a monotonic key
db.events.insertMany(Array.from({ length: 2000 }, (_, i) => ({ ts: i })));
db.events.getShardDistribution()
```

```text
Totals
{ data: '58KiB', docs: 2000, chunks: 1,
  'Shard sh1': [ '100 % data', '100 % docs in cluster', '30B avg obj size on shard' ] }
```

A growing key (time, ObjectId) sends all new writes into one range: a "hot" shard.

## Uniqueness

```javascript
try { db.orders.createIndex({ orderNo: 1 }, { unique: true }) } catch (e) { print(e.codeName) }
```

```text
CannotCreateIndex
```

A unique index on a sharded collection must start with the shard key.

## A good key

| Property | Why |
|---|---|
| high cardinality | there is something to split |
| even frequency | no "heavy" values |
| not monotonic | writes spread |
| present in queries | targeting |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
