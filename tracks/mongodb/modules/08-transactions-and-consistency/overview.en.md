---
title: "Transactions and consistency"
lang: en
track: mongodb
kind: module
doc: overview
slug: 08-transactions-and-consistency
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Transactions and consistency

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A change of one document is always atomic; for several documents there are **transactions** (in a replica set or sharded cluster). The **write concern** decides when a write counts as acknowledged, the **read concern** what data may be read.

## Key ideas

- One document is atomic
- Transactions for several
- A conflict means retry
- majority survives a failure
- Short transactions

## Minimal example

```javascript
db.accounts.insertMany([{ _id: "a", balance: 100 }, { _id: "b", balance: 0 }]);
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
db.accounts.find().toArray()
```

```text
[ { _id: 'a', balance: 70 }, { _id: 'b', balance: 30 } ]
```

## When you need this

- **Needed:** consistency of several documents.
- **Avoid:** long transactions and batches of millions.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | commit and rollback |
| [2. Advanced](advanced.en.md) | conflicts, snapshot, write concern |
| [3. Expert](expert.en.md) | read levels and limits |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: replication](../09-replication/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Track glossary](../../glossary.en.md)
