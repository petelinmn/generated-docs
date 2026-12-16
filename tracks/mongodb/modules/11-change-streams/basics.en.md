---
title: "Change streams: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Change streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~2 h

The module is about subscribing to changes and reliably continuing to read. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## A waiting helper

```javascript
const next = s => { for (let i = 0; i < 100; i++) { const e = s.tryNext(); if (e) return e; sleep(100); } return null; };
```

## A subscription

```javascript
db.createCollection("orders");
const stream = db.orders.watch();
db.orders.insertOne({ _id: 1, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { status: "paid" } });
db.orders.deleteOne({ _id: 1 });
for (let i = 0; i < 3; i++) {
  const e = next(stream);
  print(e.operationType, EJSON.stringify(e.updateDescription?.updatedFields ?? e.documentKey));
}
stream.close()
```

```text
insert {"_id":1}
update {"status":"paid"}
delete {"_id":1}
```

Three events arrive: an insert, an update (with the changed fields) and a delete. A replica set or sharded cluster is needed.

## What to remember

- Changes as a stream
- The token after processing
- Idempotence
- Filter on the server
- Watch the oplog window

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
