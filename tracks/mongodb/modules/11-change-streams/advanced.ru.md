---
title: "Change streams: продвинутая теория"
lang: ru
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

# Change streams: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Продолжение с места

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

Событие, случившееся без подписчика, не потеряно — пока оно есть в oplog. Token сохраняют **после** успешной обработки события.

## Фильтр и полный документ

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

`updateLookup` читает документ в момент обработки: он может быть новее события.

## Значения до и после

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

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
