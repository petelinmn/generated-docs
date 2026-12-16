---
title: "Репликация: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Репликация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и согласованность](../08-transactions-and-consistency/overview.ru.md) · **Время:** ~3 ч

Модуль о репликации, выборах и поведении при отказах на живом наборе из трёх узлов. Вывод получен на replica set из трёх контейнеров MongoDB 8.3; имена узлов — имена контейнеров.

## Три узла

```bash
docker network create learn-mongo-net
for i in 1 2 3; do docker run -d --name learn-rs$i --network learn-mongo-net mongo:8 --replSet rs1; done
docker exec learn-rs1 mongosh --eval 'rs.initiate({_id:"rs1", members:[
  {_id:0, host:"learn-rs1:27017", priority:2}, {_id:1, host:"learn-rs2:27017"}, {_id:2, host:"learn-rs3:27017"}]})'
docker exec learn-rs1 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 PRIMARY',
  'learn-rs2 SECONDARY',
  'learn-rs3 SECONDARY'
]
```

## Oplog

```javascript
db.items.insertOne({ _id: 1, n: 1 });
db.items.updateOne({ _id: 1 }, { $inc: { n: 1 } });
db.getSiblingDB("local").oplog.rs.find({ ns: db.getName() + ".items" }).toArray()
  .map(o => ({ op: o.op, o: EJSON.stringify(o.o) }))
```

```text
[
  { op: 'i', o: '{"_id":1,"n":1}' },
  { op: 'u', o: '{"$v":2,"diff":{"u":{"n":2}}}' }
]
```

Secondary повторяют эти записи. Они идемпотентны: `$inc` записан как итоговое значение `n: 2`.

## Писать можно только в primary

```javascript
// connected to learn-rs2, a secondary
try { db.items.insertOne({ _id: 9 }) } catch (e) { print(e.codeName) }
```

```text
NotWritablePrimary
```

```javascript
db.getMongo().setReadPref("secondary");
db.items.find().toArray()
```

```text
[ { _id: 1, n: 2 } ]
```

Чтение с secondary включается явно и может отставать.

## Что запомнить

- Один primary
- Oplog передаёт изменения
- Нужно большинство
- Secondary может отставать
- Приложение должно переживать выборы

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
