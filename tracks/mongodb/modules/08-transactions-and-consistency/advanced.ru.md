---
title: "Транзакции и согласованность: продвинутая теория"
lang: ru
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

# Транзакции и согласованность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Конфликт записи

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

Вторая транзакция, меняющая тот же документ, сразу получает `WriteConflict` с меткой `TransientTransactionError` — её повторяют целиком.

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

Внутри транзакции с `snapshot` чтение видит состояние на её начало.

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

`w: "majority"` — подтверждение большинством; в узле из одного участника `w: 3` выполнить нельзя.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
