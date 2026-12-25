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
updated: 2026-12-24
---

# Sharding: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Replication](../09-replication/overview.en.md), [Indexes](../05-indexes/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 09](../09-replication/basics.en.md) all nodes of a set held the same data so the data volume and the write load are limited by one server. Sharding splits data among servers. By the end of the module the reader can:

- name the components of a cluster and the role of each;
- choose a shard key and explain how a hashed key differs from a ranged one;
- tell a targeted query from a broadcast one and understand why a monotonic key is harmful.

## The model: a library with several halls

If books do not fit into one hall a library opens several halls and puts a sign in the lobby: books for letters A–M are in hall 1 and N–Z in hall 2. **Sharding** does the same with data: a collection is split into parts (**chunks**) and the parts are kept on different **shards**, each of which is itself a replica set. The rule of splitting is the **shard key**: a field by whose value a document gets its place. Metadata about which range lies where is kept by the **config server** and clients work through the `mongos` **router** that sends a query to the right shard. The key decides everything: a query with the key goes to one shard and a query without the key has to be sent to all and the results merged.

```mermaid
flowchart LR
  C["client"] --> M["mongos router"]
  M --> CF["config server: ranges"]
  M --> S1["shard sh1"]
  M --> S2["shard sh2"]
```

## Preparation

Sharding needs a cluster of four components: a config server, two shards (each a one-node replica set) and the `mongos` router. They run in Docker in one network; the examples run in `mongosh` connected to `mongos` (the last command). The cluster is removed after the work:

```bash
docker network create learn-shnet
docker run -d --name learn-cfg --network learn-shnet mongo:8 mongod --configsvr --replSet cfg --port 27019 --bind_ip_all
docker run -d --name learn-sh1 --network learn-shnet mongo:8 mongod --shardsvr --replSet sh1 --port 27018 --bind_ip_all
docker run -d --name learn-sh2 --network learn-shnet mongo:8 mongod --shardsvr --replSet sh2 --port 27018 --bind_ip_all
docker exec learn-cfg mongosh --port 27019 --eval 'rs.initiate({_id: "cfg", configsvr: true, members: [{_id: 0, host: "learn-cfg:27019"}]})'
docker exec learn-sh1 mongosh --port 27018 --eval 'rs.initiate({_id: "sh1", members: [{_id: 0, host: "learn-sh1:27018"}]})'
docker exec learn-sh2 mongosh --port 27018 --eval 'rs.initiate({_id: "sh2", members: [{_id: 0, host: "learn-sh2:27018"}]})'
docker run -d --name learn-mongos --network learn-shnet mongo:8 mongos --configdb cfg/learn-cfg:27019 --bind_ip_all
docker exec -it learn-mongos mongosh
```

```bash
docker rm -f learn-mongos learn-cfg learn-sh1 learn-sh2
docker network rm learn-shnet
```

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

## A scenario: a hashed key, targeted and broadcast queries, a monotonic key

Two collections in one cluster: `orders` with the hashed key `customerId` and `events` with the ascending key `ts`. The experiment shows how documents are distributed, how `mongos` chooses shards for a query with and without the key and why a monotonic key is bad. The number of documents on a shard is read by `$collStats`.

```javascript
sh.enableSharding("shop").ok

sh.shardCollection("shop.orders", { customerId: "hashed" }).ok

db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, customerId: (i + 1) % 500, total: (i + 1) % 90 }))).acknowledged

db.orders.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])

db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage

db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)

db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.stage

db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)

sh.shardCollection("shop.events", { ts: 1 }).ok

db.events.insertMany(Array.from({ length: 5000 }, (_, i) => ({ ts: i + 1, kind: "click" }))).acknowledged

db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
```

```text
sh.enableSharding("shop").ok
1
sh.shardCollection("shop.orders", { customerId: "hashed" }).ok
1
db.orders.insertMany(Array.from({ length: 10000 }, (_, i) => ({ _id: i + 1, customerId: (i + 1) % 500, total: (i + 1) % 90 }))).acknowledged
true
db.orders.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
[ { shard: 'sh1', docs: 5200 }, { shard: 'sh2', docs: 4800 } ]
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage
SINGLE_SHARD
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)
[ 'sh1' ]
db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.stage
SHARD_MERGE
db.orders.find({ total: 7 }).explain().queryPlanner.winningPlan.shards.map(s => s.shardName)
[ 'sh1', 'sh2' ]
sh.shardCollection("shop.events", { ts: 1 }).ok
1
db.events.insertMany(Array.from({ length: 5000 }, (_, i) => ({ ts: i + 1, kind: "click" }))).acknowledged
true
db.events.aggregate([{ $collStats: { storageStats: {} } }, { $project: { _id: 0, shard: 1, docs: "$storageStats.count" } }, { $sort: { shard: 1 } }])
[ { shard: 'sh1', docs: 5000 } ]
```

### Walkthrough

- The hashed key `customerId` spread 10,000 orders over two shards almost equally: 5,200 on `sh1` and 4,800 on `sh2`. A hash distributes even neighbouring values evenly.
- A query with the key (`customerId: 7`) is `SINGLE_SHARD`: `mongos` computed the hash and addressed one shard (`sh1`). A query without the key (`total: 7`) is `SHARD_MERGE`: both shards had to be asked and the answers merged. The more shards there are, the more expensive a broadcast query is so frequent queries must contain the key.
- The ascending key `ts`: all 5,000 events ended up on one shard (`sh1`). New values are always greater than the previous ones and fall into the last range, i.e. onto one shard that takes all writes until the balancer spreads the ranges. For monotonic values a hash or a compound key is used.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| there is more data than fits on one server | sharding | vertical scaling while it is possible |
| the write load hits one server | sharding with a hashed key | a replica set: writes go only to the primary |
| an even distribution of writes | a hashed key | a monotonic key (time, a counter): all writes on one shard |
| queries by a range of the key | a ranged key | a hash: the range is scattered over all shards |
| frequent queries without the key | another key or a secondary index | broadcast queries to all shards |
| the data fits on one server | a replica set | sharding: extra complexity |
| analytics over hundreds of millions of rows | a columnar database ([ClickHouse](../../../clickhouse/overview.en.md)) | sharding a document database |

Comparison with analogues: In relational databases sharding is moved outside the DBMS: extensions such as Citus for [PostgreSQL](../../../postgresql/overview.en.md) or application logic; in MongoDB it is built in. The principle “the key determines the place” is the same as with Kafka partitions ([Kafka](../../../kafka/overview.en.md)) and table partitioning; the difference is that MongoDB moves chunks between shards by itself with the balancer. The other task is solved by replication ([module 09](../09-replication/basics.en.md)): it gives fault tolerance but not write scaling. General ideas are in the [distributed systems](../../../distributed-systems/overview.en.md) track.

## Try it yourself

1. How do `SINGLE_SHARD` and `SHARD_MERGE` differ and what does it depend on?
2. Why is a key that grows with time harmful for writes?
3. What does the config server store and what does `mongos` do?

<details>
<summary>Answers</summary>

1. `SINGLE_SHARD` is a query with the key, addressing one shard; `SHARD_MERGE` is a query without the key sent to all shards with the results merged (scenario).
2. New values always fall into the last range, i.e. onto one shard, and all writes go there (scenario).
3. The config server stores metadata about ranges and shards and `mongos` directs queries to the right shards and merges the answers (section “A cluster”).

</details>

## Summary

- Sharding splits a collection into chunks by a key and stores them on different shards (each a replica set).
- A cluster: shards, a config server and the `mongos` router, the only entry point for a client.
- A query with the key goes to one shard and without the key to all; frequent queries must contain the key.
- A hashed key spreads writes evenly, a ranged one gives efficient ranges; a monotonic key loads one shard.
- Sharding is used when data or writes do not fit on one server; until then a replica set is enough.

**Next:** the cluster works but how does the database store data on disk and why so? It is in [module 13](../13-storage-engine/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
