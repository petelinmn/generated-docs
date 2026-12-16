---
title: "Sharding: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Sharding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication](../09-replication/overview.en.md), [Indexes](../05-indexes/overview.en.md) · **Time:** ~3 h

The module is about the shard key, targeted and broadcast queries and balancing. The output comes from a learning MongoDB 8.3 cluster in containers: a config server, two single-node shards and `mongos`. Long output fields are shortened (`...`).

## A cluster

```javascript
// a learning cluster: config server, two single-node shards, one mongos (each in its own container)
sh.addShard("sh1/learn-sh1:27018").ok
sh.addShard("sh2/learn-sh2:27018").ok
```

```text
1
1
```

| Component | Role |
|---|---|
| shard | a replica set with part of the data |
| config server | metadata about ranges |
| `mongos` | a router |

## Sharding a collection

```javascript
sh.enableSharding("shop");
sh.shardCollection("shop.orders", { customerId: "hashed" });
const docs = [];
for (let i = 1; i <= 10000; i++) docs.push({ _id: i, customerId: i % 500, total: i % 90 });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

```javascript
db.orders.getShardDistribution()
```

```text
Shard sh2 at sh2/learn-sh2:27018
{ data: '192KiB', docs: 4800, chunks: 1, ... }
---
Shard sh1 at sh1/learn-sh1:27018
{ data: '208KiB', docs: 5200, chunks: 1, ... }
---
Totals
{ data: '400KiB', docs: 10000, chunks: 2,
  'Shard sh2': [ '48 % data', '48 % docs in cluster', '41B avg obj size on shard' ],
  'Shard sh1': [ '52 % data', '52 % docs in cluster', '41B avg obj size on shard' ] }
```

The hashed key spread 10000 documents almost equally.

## What to remember

- The key decides everything
- Queries with the key are targeted
- The key is not monotonic
- `mongos` is the only entry
- Shard only when needed

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
