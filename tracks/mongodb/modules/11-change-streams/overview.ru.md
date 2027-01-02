---
title: "Change streams"
lang: ru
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

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Change stream** — подписка на изменения коллекции, базы или кластера. Каждое событие несёт **resume token**, поэтому после сбоя чтение продолжают с того же места. Это основа для CDC, кэшей и уведомлений.

## Ключевые идеи

- Изменения как поток
- Token после обработки
- Идемпотентность
- Фильтр на сервере
- Следите за окном oplog

## Минимальный пример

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

## Когда это нужно

- **Нужно:** реагировать на изменения, синхронизировать кэши и поиск.
- **Не заменяет:** очередь задач с подтверждениями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | подписка и события |
| [2. Продвинутая](advanced.ru.md) | resume, фильтр, pre/post images |
| [3. Экспертная](expert.ru.md) | oplog и гарантии |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Репликация и oplog](../09-replication/overview.ru.md)
- [Шардирование](../12-sharding/overview.ru.md)
- [Kafka: CDC и потоки](../../../kafka/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
