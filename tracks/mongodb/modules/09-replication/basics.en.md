---
title: "Replication: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Replication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 08](../08-transactions-and-consistency/basics.en.md) transactions and the write guarantee relied on a replica set. Now the set itself is analysed. By the end of the module the reader can:

- start a replica set of three nodes and read its state;
- explain the role of the `oplog`, the primary and the secondaries;
- predict the behaviour of the set when one or two nodes fail (the majority rule).

## The model: a shift chief and understudies

A **replica set** is several nodes that hold the same data. One node is the **primary**: only it accepts writes. The others are **secondaries**: they copy the changes. The analogy is a shift chief with understudies: one gives the orders and the others write the same thing into their logs and are ready to replace him. The log of changes is called the **oplog**: the primary writes every operation into it and secondaries read and repeat it. If the primary disappears the remaining nodes hold an **election** and choose a new one. An election is possible only with a **majority**: for three nodes two are needed. So a set of two nodes does not survive a failure and a set of three survives the failure of one.

```mermaid
flowchart LR
  C["client"] -->|"writes"| P["primary"]
  P -->|"oplog"| S1["secondary 1"]
  P -->|"oplog"| S2["secondary 2"]
  S1 -.->|"election if primary lost"| P
```

## Preparation

A replica set needs three nodes. The section “Three nodes” starts them in Docker: three containers `learn-rs1`, `learn-rs2`, `learn-rs3` in one network `learn-mongo-net`. The other sections and the scenario run in `mongosh` inside these containers (`docker exec -it learn-rs1 mongosh`). The nodes must be removed after the work:

```bash
docker rm -f learn-rs1 learn-rs2 learn-rs3
docker network rm learn-mongo-net
```

## Three nodes

```bash
docker network create learn-mongo-net
for i in 1 2 3; do docker run -d --name learn-rs$i --network learn-mongo-net mongo:8 --replSet rs1; done
docker exec learn-rs1 mongosh --eval 'rs.initiate({_id:"rs1", members:[
  {_id:0, host:"learn-rs1:27017", priority:2}, {_id:1, host:"learn-rs2:27017"}, {_id:2, host:"learn-rs3:27017"}]})'
docker exec learn-rs1 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 PRIMARY',
  'learn-rs2 SECONDARY',
  'learn-rs3 SECONDARY'
]
```

## The oplog

```javascript
db.items.insertOne({ _id: 1, n: 1 });
db.items.updateOne({ _id: 1 }, { $inc: { n: 1 } });
db.getSiblingDB("local").oplog.rs.find({ ns: db.getName() + ".items" }).toArray()
  .map(o => ({ op: o.op, o: EJSON.stringify(o.o) }))
```

```text
[
  { op: 'i', o: '{"_id":1,"n":1}' },
  { op: 'u', o: '{"$v":2,"diff":{"u":{"n":2}}}' }
]
```

Secondaries repeat these entries. They are idempotent: `$inc` is written as the final value `n: 2`.

## Writes go only to the primary

```javascript
// connected to learn-rs2, a secondary
try { db.items.insertOne({ _id: 9 }) } catch (e) { print(e.codeName) }
```

```text
NotWritablePrimary
```

```javascript
db.getMongo().setReadPref("secondary");
db.items.find().toArray()
```

```text
[ { _id: 1, n: 2 } ]
```

Reading from a secondary is switched on explicitly and may lag.

## A scenario: a node failure and the majority rule

A set of three nodes: `learn-rs1` with a raised priority, `learn-rs2` and `learn-rs3`. The prompt `rs>` means a connection to the set (a connection string with three nodes or `learn-rs1`) and the prompt `rs2>` a direct connection to the node `learn-rs2`; the lines `$` are shell commands. The experiment: a write acknowledged by a majority, a read from a secondary, stopping the primary, then the second node and bringing the nodes back.

```text
rs> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[ 'learn-rs1 PRIMARY', 'learn-rs2 SECONDARY', 'learn-rs3 SECONDARY' ]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 1, n: 1 }, { writeConcern: { w: "majority" } }).acknowledged
true
rs2> db.getSiblingDB("shop").items.find().toArray()
[ { _id: 1, n: 1 } ]
rs2> db.getSiblingDB("local").oplog.rs.find({ ns: "shop.items" }).toArray().map(o => o.op)
[ 'i' ]
rs2> db.getSiblingDB("shop").items.insertOne({ _id: 9 })
MongoServerError: not primary
$ docker stop learn-rs1
learn-rs1
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 PRIMARY',
  'learn-rs3 SECONDARY'
]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 2, n: 1 }, { writeConcern: { w: "majority" } }).acknowledged
true
$ docker stop learn-rs3
learn-rs3
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 SECONDARY',
  'learn-rs3 (not reachable/healthy)'
]
rs> db.getSiblingDB("shop").items.insertOne({ _id: 3, n: 1 }, { writeConcern: { w: "majority", wtimeout: 3000 } }).acknowledged
MongoServerSelectionError: Server selection timed out after 4000 ms
rs2> db.getSiblingDB("shop").items.countDocuments()
2
$ docker start learn-rs1 learn-rs3
learn-rs1
learn-rs3
rs2> rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)
[ 'learn-rs1 PRIMARY', 'learn-rs2 SECONDARY', 'learn-rs3 SECONDARY' ]
rs2> db.getSiblingDB("shop").items.countDocuments()
2
```

### Walkthrough

- At the start `learn-rs1` is `PRIMARY` and the other two are `SECONDARY`. The write `{ _id: 1 }` with `w: "majority"` is acknowledged; the document is already on `learn-rs2` and its oplog holds one `'i'` entry (an insert): secondaries repeat the operations of the primary.
- A direct write to a secondary is rejected: `not primary`. Writes can go only to the primary.
- After `learn-rs1` was stopped the remaining nodes elected a new primary: `learn-rs2` became `PRIMARY` and `learn-rs1` is shown as `(not reachable/healthy)`. A write through the connection string of the set passed: the driver found the new primary by itself.
- After `learn-rs3` was stopped too one node of three remained: there is no majority (2 of 3 are needed) and `learn-rs2` became `SECONDARY`. Writes are no longer accepted: the driver found no primary in 4 seconds (`MongoServerSelectionError`). Reading from a secondary still works and returns the 2 documents written before the majority was lost.
- When `learn-rs1` and `learn-rs3` returned they caught up with the set from the oplog and `learn-rs1` with the raised priority became the primary again; all nodes hold 2 documents. The rule: while a majority of nodes is available the set accepts writes and chooses the primary itself.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| availability on a node failure | a set of three nodes | one node |
| surviving the failure of two nodes out of three | five nodes | three nodes: there is no majority |
| a write must not be lost | `w: "majority"` | `w: 1` |
| a read that tolerates a small lag | a secondary | the primary if the freshest data is needed |
| transactions and change streams | a replica set even of one node | a standalone `mongod` without a set |
| data growing beyond one server | sharding ([module 12](../12-sharding/basics.en.md)) | replicas alone: they do not split data |
| a backup | a snapshot or `mongodump` from a secondary | a replica as the only copy: a deletion is replicated |

Comparison with analogues: MongoDB replication is similar in meaning to PostgreSQL streaming replication ([PostgreSQL track](../../../postgresql/overview.en.md)): a log of changes, followers and failover, but the choice of a new primary is built in and automatic by majority (a Raft-like protocol, see [consensus](../../../distributed-systems/overview.en.md)). In Redis ([Redis](../../../redis/overview.en.md)) fault tolerance is provided by Sentinel or a cluster and in Kafka ([Kafka](../../../kafka/overview.en.md)) by partition replicas. A replica is not a backup: an accidental deletion is replicated too.

## Try it yourself

1. How many nodes out of three must work for the set to accept writes and why?
2. What happens on a write directly to a secondary?
3. Why did `learn-rs1` become the primary again after returning?

<details>
<summary>Answers</summary>

1. Two of three: an election and the acknowledgement `w: "majority"` need a majority; with one node the set accepts only reads (scenario).
2. The write is rejected with the error `not primary`: writes can go only to the primary (scenario).
3. It has a raised priority (`priority: 2`): after it caught up with the set from the oplog it is elected primary again (scenario).

</details>

## Summary

- A replica set is several nodes with the same data: one primary accepts writes and secondaries repeat them from the oplog.
- When the primary fails the remaining nodes elect a new one but only if a majority remains.
- Only the primary accepts writes; the driver finds it by the connection string of the set.
- Reading from a secondary is allowed but can lag; `w: "majority"` protects a write from loss.
- A replica is not a backup: a deletion is replicated too.

**Next:** the structure of documents has to be changed and controlled. How to set rules for fields and keep garbage out is in [module 10](../10-schema-validation/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
