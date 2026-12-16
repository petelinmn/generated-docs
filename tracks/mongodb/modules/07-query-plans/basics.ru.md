---
title: "Планы запросов: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Планы запросов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md) · **Время:** ~2 ч

Модуль о чтении плана, выборе индекса и поиске медленных запросов. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Данные и два индекса

```javascript
const docs = [];
for (let i = 1; i <= 20000; i++) docs.push({ _id: i, user: i % 200, city: "c" + (Math.floor(i / 200) % 10), total: (i * 13) % 500 });
db.orders.insertMany(docs);
db.orders.createIndex({ user: 1 });
db.orders.createIndex({ city: 1 });
db.orders.countDocuments()
```

```text
MongoBulkWriteError: E11000 duplicate key error collection: learnmongo07.orders index: _id_ dup key: { _id: 1 }
```

## Читаем план

Функция `stages` записывает стадии плана одной строкой:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "") + (p.inputStages ? " [" + p.inputStages.map(stages).join(", ") + "]" : "");
```

```javascript
const e = db.orders.find({ user: 5, city: "c5" }).explain("executionStats");
print(stages(e.queryPlanner.winningPlan));
print("rejected:", e.queryPlanner.rejectedPlans.length);
const s = e.executionStats;
printjson({ returned: s.nReturned, keys: s.totalKeysExamined, docs: s.totalDocsExamined })
```

```text
FETCH <- IXSCAN(user_1_city_1)
rejected: 2
{
  returned: 10,
  keys: 10,
  docs: 10
}
```

Прочитано 100 документов ради результата: индекс выбрал по одному полю, второе проверяется после чтения.

## Составной индекс

```javascript
db.orders.createIndex({ user: 1, city: 1 });
const e = db.orders.find({ user: 5, city: "c5" }).explain("executionStats");
print(stages(e.queryPlanner.winningPlan));
printjson({ returned: e.executionStats.nReturned, keys: e.executionStats.totalKeysExamined, docs: e.executionStats.totalDocsExamined })
```

```text
FETCH <- IXSCAN(user_1_city_1)
{
  returned: 10,
  keys: 10,
  docs: 10
}
```

## Что запомнить

- Смотрите соотношения
- Составной лучше двух
- Префикс regex
- Профилируйте кратко
- Проверяйте на реальных объёмах

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
