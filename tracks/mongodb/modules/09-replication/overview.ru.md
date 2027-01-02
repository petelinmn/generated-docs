---
title: "Репликация"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 09-replication
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Репликация

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Replica set** — несколько узлов с одними данными: один **primary** принимает записи, **secondary** повторяют их по **oplog**. При отказе primary большинство выбирает нового. Без большинства записи прекращаются.

## Ключевые идеи

- Один primary
- Oplog передаёт изменения
- Нужно большинство
- Secondary может отставать
- Приложение должно переживать выборы

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любая production-установка.
- **Один узел:** только разработка (как в примерах модулей).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | набор, oplog, чтение и запись |
| [2. Продвинутая](advanced.ru.md) | отказ, большинство, read preference |
| [3. Экспертная](expert.ru.md) | выборы, rollback, отставание |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: валидация схемы](../10-schema-validation/overview.ru.md)
- [Шардирование](../12-sharding/overview.ru.md)
- [Распределённые системы: консенсус](../../../distributed-systems/overview.ru.md)
- [PostgreSQL: репликация](../../../postgresql/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
