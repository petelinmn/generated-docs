---
title: "Change streams: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Change streams: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Continuing from a place

```javascript
const first = db.orders.watch();
db.orders.insertOne({ _id: 2 });
const token = next(first)._id;          // the resume token
first.close();
db.orders.insertOne({ _id: 3 });       // happens while nobody listens
const second = db.orders.watch([], { resumeAfter: token });
printjson(next(second).documentKey);
second.close()
```

```text
MongoServerError: E11000 duplicate key error collection: learnmongo11.orders index: _id_ dup key: { _id: 2 }
```

An event that happened without a subscriber is not lost, as long as it is in the oplog. The token is saved **after** the event is processed successfully.

## A filter and the full document

```javascript
const stream = db.orders.watch(
  [{ $match: { "fullDocument.status": "paid" } }],
  { fullDocument: "updateLookup" });
db.orders.insertOne({ _id: 4, status: "new" });
db.orders.updateOne({ _id: 4 }, { $set: { status: "paid" } });
const e = next(stream);
printjson({ op: e.operationType, doc: e.fullDocument });
stream.close()
```

```text
MongoServerError: E11000 duplicate key error collection: learnmongo11.orders index: _id_ dup key: { _id: 4 }
```

`updateLookup` reads the document at processing time: it may be newer than the event.

## Values before and after

```javascript
db.createCollection("acc", { changeStreamPreAndPostImages: { enabled: true } });
db.acc.insertOne({ _id: 1, balance: 100 });
const stream = db.acc.watch([], { fullDocumentBeforeChange: "required", fullDocument: "required" });
db.acc.updateOne({ _id: 1 }, { $inc: { balance: -30 } });
const e = next(stream);
printjson({ before: e.fullDocumentBeforeChange, after: e.fullDocument });
stream.close()
```

```text
MongoServerError: E11000 duplicate key error collection: learnmongo11.acc index: _id_ dup key: { _id: 1 }
```

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
