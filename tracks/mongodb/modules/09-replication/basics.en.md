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
updated: 2026-12-16
---

# Replication: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~3 h

The module is about replication, elections and behaviour on failures with a live three-node set. The output comes from a replica set of three MongoDB 8.3 containers; node names are container names.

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

## What to remember

- One primary
- The oplog carries changes
- A majority is needed
- A secondary may lag
- The application must survive elections

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
