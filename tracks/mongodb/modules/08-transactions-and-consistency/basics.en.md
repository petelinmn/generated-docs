---
title: "Transactions and consistency: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Transactions and consistency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Data modeling](../04-data-modeling/overview.en.md) · **Time:** ~3 h

The module is about transactions, conflicts and write and read guarantees. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## A money transfer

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

`withTransaction` retries the transaction on transient errors by itself. Transactions need a replica set: they do not work on a standalone `mongod`.

## A rollback

```javascript
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.startTransaction();
accounts.updateOne({ _id: "a" }, { $inc: { balance: -1000 } });
print("inside:", accounts.findOne({ _id: "a" }).balance, "| outside:", db.accounts.findOne({ _id: "a" }).balance);
session.abortTransaction();
print("after abort:", db.accounts.findOne({ _id: "a" }).balance)
```

```text
inside: -930 | outside: 70
after abort: 70
```

Changes are visible only inside the session before commit.

## What to remember

- One document is atomic
- Transactions for several
- A conflict means retry
- majority survives a failure
- Short transactions

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
