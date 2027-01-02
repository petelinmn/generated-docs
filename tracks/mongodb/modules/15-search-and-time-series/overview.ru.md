---
title: "Поиск и временные ряды"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 15-search-and-time-series
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Поиск и временные ряды

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Time series коллекции** хранят измерения сгруппированными в «корзины» и экономят место. Для поиска есть встроенный **text-индекс** и более мощные Atlas Search и Vector Search.

## Ключевые идеи

- Ряды — в time series
- Источник — в metaField
- Text-индекс один
- Подстроки не ищет
- Векторы — Atlas

## Минимальный пример

```javascript
db.createCollection("temps", { timeseries: { timeField: "at", metaField: "sensor", granularity: "minutes" } });
const docs = [];
for (let i = 0; i < 240; i++) docs.push({ at: new Date(Date.UTC(2026, 0, 1, 0, i)), sensor: { id: i % 2 }, value: 20 + (i % 10) });
db.temps.insertMany(docs);
printjson(db.temps.countDocuments());
db.getCollectionInfos({ name: "temps" })[0].type
```

```text
240
timeseries
```

## Когда это нужно

- **Нужно:** телеметрия и простой поиск.
- **Мало:** сложный поиск с ранжированием и фасетами.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | временной ряд и агрегация |
| [2. Продвинутая](advanced.ru.md) | text-поиск, Atlas Search |
| [3. Экспертная](expert.ru.md) | корзины и ограничения |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: MongoDB в приложениях](../16-mongodb-in-applications/overview.ru.md)
- [OpenSearch](../../../opensearch/overview.ru.md)
- [ClickHouse](../../../clickhouse/overview.ru.md)
- [LLM: эмбеддинги и RAG](../../../llm/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
