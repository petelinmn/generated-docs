---
title: "Transactions and consistency: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Transactions and consistency: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A write conflict

```javascript
const s1 = db.getMongo().startSession(), s2 = db.getMongo().startSession();
const a1 = s1.getDatabase(db.getName()).accounts, a2 = s2.getDatabase(db.getName()).accounts;
s1.startTransaction(); s2.startTransaction();
a1.updateOne({ _id: "a" }, { $inc: { balance: -1 } });
try {
  a2.updateOne({ _id: "a" }, { $inc: { balance: -2 } });
} catch (e) {
  print(e.codeName, "| retry label:", e.hasErrorLabel("TransientTransactionError"));
}
s1.commitTransaction(); s2.abortTransaction();
db.accounts.findOne({ _id: "a" })
```

```text
WriteConflict | retry label: true
{ _id: 'a', balance: 69 }
```

The second transaction changing the same document gets `WriteConflict` at once with the `TransientTransactionError` label — it is retried as a whole.

## Snapshot

```javascript
const s = db.getMongo().startSession();
const accounts = s.getDatabase(db.getName()).accounts;
s.startTransaction({ readConcern: { level: "snapshot" } });
print("first read:", accounts.findOne({ _id: "b" }).balance);
db.accounts.updateOne({ _id: "b" }, { $inc: { balance: 5 } });   // outside the transaction
print("second read:", accounts.findOne({ _id: "b" }).balance);
s.commitTransaction();
print("after commit:", db.accounts.findOne({ _id: "b" }).balance)
```

```text
first read: 30
second read: 30
after commit: 35
```

Inside a `snapshot` transaction a read sees the state at its start.

## Write concern

```javascript
printjson(db.adminCommand({ getDefaultRWConcern: 1 }).defaultWriteConcern);
printjson(db.accounts.insertOne({ _id: "c", balance: 0 }, { writeConcern: { w: "majority", j: true } }));
try {
  db.accounts.insertOne({ _id: "d" }, { writeConcern: { w: 3, wtimeout: 500 } });
} catch (e) { print(e.message.slice(0, 60)); }
```

```text
{
  w: 'majority',
  wtimeout: 0
}
{
  acknowledged: true,
  insertedId: 'c'
}
Not enough data-bearing nodes
```

`w: "majority"` is acknowledgement by the majority; with one member `w: 3` cannot be met.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
