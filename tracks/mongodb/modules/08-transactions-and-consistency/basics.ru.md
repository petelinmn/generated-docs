---
title: "Транзакции и согласованность: базовая теория"
lang: ru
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

# Транзакции и согласованность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Моделирование данных](../04-data-modeling/overview.ru.md) · **Время:** ~3 ч

Модуль о транзакциях, конфликтах и гарантиях записи и чтения. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Перевод денег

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

`withTransaction` сам повторяет транзакцию при временных ошибках. Транзакции требуют replica set — на одиночном `mongod` без него они не работают.

## Откат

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

Изменения до фиксации видны только внутри сессии.

## Что запомнить

- Один документ атомарен
- Транзакции для нескольких
- Конфликт — повторить
- majority переживает отказ
- Транзакции короткие

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
