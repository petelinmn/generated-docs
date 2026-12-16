---
title: "Репликация: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Репликация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отказ primary

```bash
docker stop learn-rs1     # then wait a few seconds and ask a live member
docker exec learn-rs2 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 PRIMARY',
  'learn-rs3 SECONDARY'
]
```

Оставшиеся два — большинство из трёх — выбирают нового primary за секунды. Записи после выборов проходят.

## Без большинства

```javascript
// after stopping a second member only one of three is alive
const h = db.hello();
print("isWritablePrimary:", h.isWritablePrimary, "secondary:", h.secondary);
try { db.items.insertOne({ _id: 3 }) } catch (e) { print(e.codeName) }
```

```text
isWritablePrimary: false secondary: true
NotWritablePrimary
```

Один узел из трёх не становится primary: иначе при разрыве сети появились бы два.

## Возвращение

```bash
docker start learn-rs1 learn-rs3
docker exec learn-rs2 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 PRIMARY',
  'learn-rs2 SECONDARY',
  'learn-rs3 SECONDARY'
]
```

У `learn-rs1` `priority: 2`, поэтому после синхронизации он снова стал primary.

## Read preference

| Значение | Откуда читать |
|---|---|
| `primary` (по умолчанию) | только primary |
| `primaryPreferred` | primary, иначе secondary |
| `secondary`, `secondaryPreferred` | secondary |
| `nearest` | узел с меньшей задержкой |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
