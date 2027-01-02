---
title: "Шардирование"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 12-sharding
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Шардирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Шардирование** распределяет коллекцию по нескольким replica set. Клиент работает с `mongos`, который направляет запросы по **ключу шардирования**. Выбор ключа решает, будет ли нагрузка равномерной и запросы — адресными.

## Ключевые идеи

- Ключ решает всё
- Запросы с ключом адресны
- Ключ не монотонный
- `mongos` — единственная точка входа
- Шардируйте по необходимости

## Минимальный пример

```javascript
const p = q => db.orders.find(q).explain().queryPlanner.winningPlan;
print(p({ customerId: 7 }).stage, p({ customerId: 7 }).shards.length);
print(p({ total: 5 }).stage, p({ total: 5 }).shards.length)
```

```text
SINGLE_SHARD 1
SHARD_MERGE 2
```

## Когда это нужно

- **Нужно:** объём или запись больше возможностей одного набора.
- **Рано:** пока помогают индексы и вертикальный рост.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | кластер и распределение |
| [2. Продвинутая](advanced.ru.md) | адресность, монотонный ключ, уникальность |
| [3. Экспертная](expert.ru.md) | диапазоны, балансировщик, resharding |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: движок хранения](../13-storage-engine/overview.ru.md)
- [Моделирование данных](../04-data-modeling/overview.ru.md)
- [Системный дизайн](../../../system-design/overview.ru.md)
- [Устройство баз данных: секционирование и шардирование](../../../databases-internals/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
