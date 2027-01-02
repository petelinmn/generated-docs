---
title: "Индексы"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 05-indexes
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Индексы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Без индекса запрос читает всю коллекцию. Составной индекс строят по правилу **ESR**: сначала поля равенства (Equality), затем сортировки (Sort), затем диапазоны (Range). Есть multikey, partial, unique, TTL и другие виды.

## Ключевые идеи

- Индекс под запрос
- ESR
- Префикс имеет значение
- Проверяйте explain
- Индексы не бесплатны

## Минимальный пример

```javascript
const q = () => db.orders.find({ status: "new", total: { $gt: 500 } }).sort({ user: 1 });
db.orders.createIndex({ status: 1, total: 1, user: 1 }, { name: "ERS" });
plan(q().hint("ERS"));
db.orders.createIndex({ status: 1, user: 1, total: 1 }, { name: "ESR" });
plan(q().hint("ESR"))
```

```text
FETCH <- SORT <- IXSCAN(ERS) | returned 1240 keys 1240 docs 1240
FETCH <- IXSCAN(ESR) | returned 1240 keys 1265 docs 1240
```

## Когда это нужно

- **Нужно:** частые запросы и сортировки.
- **Излишне:** редкие запросы на маленьких коллекциях.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | скан и индекс |
| [2. Продвинутая](advanced.ru.md) | ESR, покрытие, partial, unique, TTL |
| [3. Экспертная](expert.ru.md) | B-дерево и цена |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Планы запросов](../07-query-plans/overview.ru.md)
- [Следующий модуль: aggregation](../06-aggregation/overview.ru.md)
- [Устройство баз данных](../../../databases-internals/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
