---
title: "Change streams"
lang: en
track: mongodb
kind: module
doc: overview
slug: 11-change-streams
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Change streams

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **change stream** is a subscription to changes of a collection, database or cluster. Every event carries a **resume token**, so after a failure reading continues from the same place. It is the base for CDC, caches and notifications.

## Key ideas

- Changes as a stream
- The token after processing
- Idempotence
- Filter on the server
- Watch the oplog window

## Minimal example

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

## When you need this

- **Needed:** reacting to changes, syncing caches and search.
- **Does not replace:** a task queue with acknowledgements.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | a subscription and events |
| [2. Advanced](advanced.en.md) | resume, filter, pre/post images |
| [3. Expert](expert.en.md) | the oplog and guarantees |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Replication and the oplog](../09-replication/overview.en.md)
- [Sharding](../12-sharding/overview.en.md)
- [Kafka](../../../kafka/overview.en.md)
- [Track glossary](../../glossary.en.md)
