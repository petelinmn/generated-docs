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
updated: 2026-12-24
---

# Transactions and consistency: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [CRUD](../02-crud/overview.en.md), [Data modeling](../04-data-modeling/overview.en.md) · **Time:** ~3 h

## What this module is about

In [module 02](../02-crud/basics.en.md) a write of one document was atomic and in [module 04](../04-data-modeling/basics.en.md) documents were designed so that related data lies together. If several documents must be changed at once a transaction is needed. By the end of the module the reader can:

- execute several writes as one whole through a session and `withTransaction`;
- understand why a failure without a transaction leaves half of an operation;
- handle a write conflict and choose a durability guarantee through `writeConcern`.

## The model: a money transfer

A typical example is a transfer between two accounts: a debit from one and a credit to the other. If a failure happens between them money disappears. A **transaction** combines several writes into one: either all are applied or none. The analogy is a bank operation “all or nothing”. In MongoDB a transaction runs inside a **session** on a replica set; before the commit the changes are visible only in this session and on an abort they disappear. If two clients change one document at the same time the database does not line them up but finishes the second transaction with a **write conflict** error (`WriteConflict`) with the label `TransientTransactionError`: such a transaction is retried. A separate axis is the durability guarantee: **`writeConcern`** sets how many nodes must acknowledge a write.

```mermaid
sequenceDiagram
  participant App as application
  participant S as session
  participant DB as replica set
  App->>S: startTransaction
  S->>DB: debit a (invisible outside)
  S->>DB: credit b (invisible outside)
  App->>S: commit
  S->>DB: both applied atomically
```

## Preparation

The examples run in `mongosh` on a replica-set database (transactions do not work on a standalone `mongod` without a replica set) connected as in [module 01](../01-document-model/basics.en.md). The sections use the collection `accounts`; to run them again it is reset with `db.accounts.drop()`. Blocks with several commands are pasted into `mongosh` as a whole.

```javascript
use shop
db.accounts.drop()
```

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

## A scenario: a failure between two writes and a transaction conflict

Two accounts `a` and `b`. Four experiments: a transfer in a transaction, the same transfer without a transaction with a failure in the middle, a failure inside a transaction and a conflict of two transactions on one document. The code blocks are executed as a whole and the results are printed by `print`.

```javascript
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
session.endSession();
print(JSON.stringify(db.accounts.find().toArray()));

try {
  db.accounts.updateOne({ _id: "a" }, { $inc: { balance: -50 } });
  throw new Error("crash between the two updates");
  db.accounts.updateOne({ _id: "b" }, { $inc: { balance: 50 } });
} catch (e) { print("failed:", e.message); }
print("without a transaction, total =", db.accounts.aggregate([{ $group: { _id: null, t: { $sum: "$balance" } } }]).toArray()[0].t);

const s2 = db.getMongo().startSession();
const acc2 = s2.getDatabase(db.getName()).accounts;
try {
  s2.withTransaction(() => {
    acc2.updateOne({ _id: "a" }, { $inc: { balance: -20 } });
    throw new Error("crash inside the transaction");
  });
} catch (e) { print("failed:", e.message); }
s2.endSession();
print("with a transaction, a =", db.accounts.findOne({ _id: "a" }).balance);

const s1 = db.getMongo().startSession();
const s3 = db.getMongo().startSession();
const t1 = s1.getDatabase(db.getName()).accounts;
const t3 = s3.getDatabase(db.getName()).accounts;
s1.startTransaction();
t1.updateOne({ _id: "b" }, { $inc: { balance: 1 } });
s3.startTransaction();
try { t3.updateOne({ _id: "b" }, { $inc: { balance: 2 } }); } catch (e) { print(e.codeName, "|", e.errorLabels); }
s3.abortTransaction();
s1.commitTransaction();
s1.endSession(); s3.endSession();
print("b =", db.accounts.findOne({ _id: "b" }).balance);

db.accounts.updateOne({ _id: "a" }, { $inc: { balance: 0 } }, { writeConcern: { w: "majority", wtimeout: 5000 } }).acknowledged
```

```text
const session = db.getMongo().startSession();
const accounts = session.getDatabase(db.getName()).accounts;
session.withTransaction(() => {
  accounts.updateOne({ _id: "a" }, { $inc: { balance: -30 } });
  accounts.updateOne({ _id: "b" }, { $inc: { balance: 30 } });
});
session.endSession();
print(JSON.stringify(db.accounts.find().toArray()));
[{"_id":"a","balance":70},{"_id":"b","balance":30}]
try {
  db.accounts.updateOne({ _id: "a" }, { $inc: { balance: -50 } });
  throw new Error("crash between the two updates");
  db.accounts.updateOne({ _id: "b" }, { $inc: { balance: 50 } });
} catch (e) { print("failed:", e.message); }
print("without a transaction, total =", db.accounts.aggregate([{ $group: { _id: null, t: { $sum: "$balance" } } }]).toArray()[0].t);
failed: crash between the two updates
without a transaction, total = 50
const s2 = db.getMongo().startSession();
const acc2 = s2.getDatabase(db.getName()).accounts;
try {
  s2.withTransaction(() => {
    acc2.updateOne({ _id: "a" }, { $inc: { balance: -20 } });
    throw new Error("crash inside the transaction");
  });
} catch (e) { print("failed:", e.message); }
s2.endSession();
print("with a transaction, a =", db.accounts.findOne({ _id: "a" }).balance);
failed: crash inside the transaction
with a transaction, a = 20
const s1 = db.getMongo().startSession();
const s3 = db.getMongo().startSession();
const t1 = s1.getDatabase(db.getName()).accounts;
const t3 = s3.getDatabase(db.getName()).accounts;
s1.startTransaction();
t1.updateOne({ _id: "b" }, { $inc: { balance: 1 } });
s3.startTransaction();
try { t3.updateOne({ _id: "b" }, { $inc: { balance: 2 } }); } catch (e) { print(e.codeName, "|", e.errorLabels); }
s3.abortTransaction();
s1.commitTransaction();
s1.endSession(); s3.endSession();
print("b =", db.accounts.findOne({ _id: "b" }).balance);
WriteConflict | [ 'TransientTransactionError' ]
b = 31
db.accounts.updateOne({ _id: "a" }, { $inc: { balance: 0 } }, { writeConcern: { w: "majority", wtimeout: 5000 } }).acknowledged
true
```

### Walkthrough

- A transfer of 30 inside `withTransaction`: after the function exits both writes are committed together (`a` = 70, `b` = 30).
- Without a transaction a failure between the two `updateOne` left half of the operation: 50 was debited from `a`, not credited to `b` and the sum on the accounts dropped from 100 to 50. Each write is atomic on its own but the pair is not.
- Inside a transaction the exception rolled back the debit: `a` stayed 20 as before the transaction. `withTransaction` rolls the transaction back on an exception from the function.
- The second transaction that changed the document `b` already being changed by the first got `WriteConflict` with the label `TransientTransactionError`: MongoDB does not wait but reports the conflict and the transaction must be retried. After the first one committed `b` was 31: the change of the second transaction was discarded.
- A write with `writeConcern: { w: "majority" }` is acknowledged by a majority of the replica set nodes (by the node itself on a single node): this is how the durability guarantee of a write is chosen.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| changing one document (a counter, an order with nested lines) | an atomic write without a transaction | a transaction: extra load |
| a transfer between two accounts | a transaction | two independent `updateOne` |
| related data can be nested into one document | nesting ([module 04](../04-data-modeling/basics.en.md)) | a transaction on every operation |
| a `WriteConflict` | a retry of the transaction (`withTransaction` does it itself) | ignoring the error |
| a write must not be lost on a node failure | `writeConcern: { w: "majority" }` | `w: 1` for important data |
| a long operation with an external call | the call outside the transaction | a network request inside a transaction |
| a standalone `mongod` without a replica set | start a one-node replica set | transactions do not work without a replica set |

Comparison with analogues: In a relational database a transaction is the main way to change data ([SQL: transactions and isolation](../../../sql/modules/12-transactions-and-isolation/basics.en.md)): any command is atomic and several commands are combined by `BEGIN … COMMIT`. In MongoDB a write of one document is atomic so well-designed data rarely needs transactions but they exist and work at the snapshot isolation level. In PostgreSQL on the `READ COMMITTED` level the second write waits for the first one to finish while MongoDB reports `WriteConflict` at once. Consistency between the nodes of a replica set is the topic of [replication](../09-replication/basics.en.md); general consistency models are in the [distributed systems](../../../distributed-systems/overview.en.md) track.

## Try it yourself

1. What stays on the accounts if a failure happens between two `updateOne` outside a transaction?
2. What happens to the second transaction if it changes a document already being changed by the first?
3. What is `writeConcern: { w: "majority" }` for?

<details>
<summary>Answers</summary>

1. Part of the operation: the debit is applied and the credit is not and the sum on the accounts decreases (scenario).
2. It finishes with the error `WriteConflict` with the label `TransientTransactionError`; such a transaction is retried (scenario).
3. A write is acknowledged by a majority of the replica set nodes and does not disappear on a primary failure (scenario).

</details>

## Summary

- A write of one document is atomic; several documents change consistently only in a transaction.
- A transaction runs in a session on a replica set; before the commit the changes are visible only inside the session.
- `withTransaction` retries the transaction on transient errors and rolls it back on an exception.
- A write conflict does not wait but returns `WriteConflict`; the transaction must be retried.
- `writeConcern` chooses the durability guarantee of a write; transactions are kept short.

**Next:** transactions rely on a replica set. How it is built and what happens on a node failure is in [module 09](../09-replication/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
