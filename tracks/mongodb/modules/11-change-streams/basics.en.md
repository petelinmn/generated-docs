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
updated: 2026-12-24
---

# Change streams: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and consistency](../08-transactions-and-consistency/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 09](../09-replication/basics.en.md) a replica set copied changes between nodes through the oplog. An application can receive the same changes too. By the end of the module the reader can:

- subscribe to changes of a collection through `watch` and read the event types;
- filter events on the server and get the current document;
- resume reading from a token after a restart without losses.

## The model: a subscription to the log of changes

An application often needs to react to changes: send an email, update a search index, forward an event to a queue. Without support from the database this is done by polling: every few seconds the application asks what changed. A **change stream** replaces polling with a subscription: the database itself sends an `insert`, `update`, `delete` or `replace` event as writes happen. Under the hood the stream reads the **oplog** of the replica set so it works only on a replica set or a sharded cluster. The analogy is a subscription to a mailing list instead of walking to the post office every day. Every event has a **resume token**: by saving the token of the last processed event a consumer continues from that place after a failure without losing or repeating changes.

```mermaid
sequenceDiagram
  participant W as writer
  participant DB as primary + oplog
  participant C as consumer (watch)
  W->>DB: insert / update / delete
  DB-->>C: change event + resume token
  C->>C: process, then save the token
```

## Preparation

Change streams work only on a replica set (or a sharded cluster): a standalone `mongod` does not fit. The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections and the scenario use the collection `orders`; to run them again it is reset with `db.orders.drop()`.

```javascript
use shop
db.orders.drop()
```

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

## A scenario: a server-side filter and resuming after a token

The subscription receives only orders with a total of 100 or more and, together with the event, the current version of the document (`fullDocument: "updateLookup"`). Then the first resume token is saved, the subscription is closed and a new subscription continues from that place. The function `next` is defined in the section “A waiting helper”.

```javascript
db.createCollection("orders").ok

const stream = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup" });
db.orders.insertOne({ _id: 1, total: 50, status: "new" });
db.orders.insertOne({ _id: 2, total: 150, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { total: 120 } });
db.orders.deleteOne({ _id: 2 });
for (let i = 0; i < 2; i++) {
  const e = next(stream);
  if (i === 0) globalThis.tok = e._id;
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
print("next event:", next(stream));
stream.close();

db.orders.insertOne({ _id: 3, total: 300, status: "new" }).acknowledged

const again = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup", resumeAfter: globalThis.tok });
for (let i = 0; i < 2; i++) {
  const e = next(again);
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
again.close();
```

```text
db.createCollection("orders").ok
1
const stream = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup" });
db.orders.insertOne({ _id: 1, total: 50, status: "new" });
db.orders.insertOne({ _id: 2, total: 150, status: "new" });
db.orders.updateOne({ _id: 1 }, { $set: { total: 120 } });
db.orders.deleteOne({ _id: 2 });
for (let i = 0; i < 2; i++) {
  const e = next(stream);
  if (i === 0) globalThis.tok = e._id;
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
print("next event:", next(stream));
stream.close();
insert 2 150
update 1 120
next event: null
db.orders.insertOne({ _id: 3, total: 300, status: "new" }).acknowledged
true
const again = db.orders.watch([{ $match: { "fullDocument.total": { $gte: 100 } } }], { fullDocument: "updateLookup", resumeAfter: globalThis.tok });
for (let i = 0; i < 2; i++) {
  const e = next(again);
  print(e.operationType, e.fullDocument._id, e.fullDocument.total);
}
again.close();
update 1 120
insert 3 300
```

### Walkthrough

- Of four changes the subscription got two: the insert of order 2 (total 150) and the update of order 1 whose total became 120. The insert of order 1 (total 50) did not pass the `$match` filter and the delete of order 2 carries no `fullDocument` so it was filtered out too. A server-side filter reduces network traffic.
- For an update event `fullDocument: "updateLookup"` adds the current version of the document; without it the event would hold only the changed fields.
- There are no new events (`next event: null`): the stream waits and `tryNext` returns nothing.
- Every event has an `_id`, the resume token. A subscription opened with `resumeAfter: token` started from the event after the saved one: first the update of order 1 and then the insert of order 3 that happened while no subscription was open. This way a consumer does not lose changes on a restart if the token is saved after the event is processed.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| update a search index or a cache when data changes | a change stream | polling by a timer |
| send events to a queue ([Kafka](../../../kafka/overview.en.md)) | a change stream and a connector | a double write from the application |
| react to only part of the changes | `$match` in the `watch` pipeline | filtering in the application |
| the current version of a document is needed in an event | `fullDocument: "updateLookup"` | reading it with a separate query |
| the consumer restarts | save the token after processing and `resumeAfter` | starting the subscription over |
| old events are already pushed out of the oplog | rebuild the data and the subscription | relying on a token: it expires |
| a single server without a replica set | start a one-node set | `watch` is not supported |

Comparison with analogues: In relational databases triggers and logical replication play a similar role ([PostgreSQL](../../../postgresql/overview.en.md)): a trigger runs inside the transaction while a change stream delivers an event after the write and works outside it. For events to arrive reliably the consumer must be idempotent (reprocessing is harmless) because redelivery is possible on failures. Brokers ([Kafka](../../../kafka/overview.en.md), [RabbitMQ](../../../rabbitmq/overview.en.md)) are used to pass events between services.

## Try it yourself

1. Why does a change stream not work on a standalone `mongod`?
2. Why save the resume token and when to do it?
3. What does `fullDocument: "updateLookup"` give?

<details>
<summary>Answers</summary>

1. It reads the oplog that only a replica set (or a sharded cluster) has; a single server must be started as a one-node set (section “A subscription”).
2. The token lets the consumer continue from the event after the last processed one; it must be saved after the event is processed otherwise an event can be lost (scenario).
3. The current version of the whole document is added to an update event and not only the changed fields (scenario).

</details>

## Summary

- A change stream is a subscription to inserts, updates and deletes through `watch`; it is based on the oplog and needs a replica set.
- A filter in the `watch` pipeline reduces traffic: unneeded events do not leave the server.
- `fullDocument: "updateLookup"` adds the current document to an update event.
- The resume token is saved after an event is processed; with `resumeAfter` the consumer continues without losses.
- Delivery is “at least once”: a handler must be idempotent and a token must not expire in the oplog.

**Next:** change streams continue the replica at the data level. How a database is split across several servers is in [module 12](../12-sharding/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
