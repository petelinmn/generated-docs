---
title: "Change streams: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Change streams: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и согласованность](../08-transactions-and-consistency/overview.ru.md) · **Время:** ~2 ч

Модуль о подписке на изменения и надёжном продолжении чтения. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Функция ожидания

```javascript
const next = s => { for (let i = 0; i < 100; i++) { const e = s.tryNext(); if (e) return e; sleep(100); } return null; };
```

## Подписка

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

Приходят три события: вставка, изменение (с изменёнными полями) и удаление. Нужен replica set или sharded cluster.

## Что запомнить

- Изменения как поток
- Token после обработки
- Идемпотентность
- Фильтр на сервере
- Следите за окном oplog

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
