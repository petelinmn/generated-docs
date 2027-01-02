---
title: "Aggregation pipeline"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 06-aggregation
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, aggregation, pipeline, lookup, window-functions]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Aggregation pipeline

🌐 **Русский** · [English](overview.en.md)

## Коротко

Конвейер — список стадий; каждая получает документы предыдущей: `$match` фильтрует, `$unwind` разворачивает массив, `$group` агрегирует, `$lookup` присоединяет, `$project` формирует результат. Раннее `$match` позволяет использовать индекс.

## Ключевые идеи

- Стадии как конвейер
- Фильтруйте рано
- `$unwind` + `$group`
- `$lookup` требует индекса
- Помните про 16 МиБ

## Минимальный пример

```javascript
db.sales.aggregate([
  { $unwind: "$items" },
  { $group: { _id: "$region", revenue: { $sum: { $multiply: ["$items.qty", "$items.price"] } }, lines: { $sum: 1 } } },
  { $sort: { revenue: -1 } }
]).toArray()
```

```text
[
  { _id: 'north', revenue: 926, lines: 3 },
  { _id: 'south', revenue: 900, lines: 1 }
]
```

## Когда это нужно

- **Нужно:** отчёты, преобразования, соединения.
- **Мало подходит:** тяжёлая аналитика по миллиардам строк.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | группировка и развёртывание |
| [2. Продвинутая](advanced.ru.md) | соединения, facet, окна, merge |
| [3. Экспертная](expert.ru.md) | оптимизатор и память |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: планы запросов](../07-query-plans/overview.ru.md)
- [Моделирование данных](../04-data-modeling/overview.ru.md)
- [SQL: агрегация и окна](../../../sql/overview.ru.md)
- [ClickHouse](../../../clickhouse/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
