---
title: "Индексы: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Индексы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Запросы](../03-querying/overview.ru.md) · **Время:** ~3 ч

Модуль о видах индексов и о том, как прочитать, использован ли индекс. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Данные и помощник

```javascript
const docs = [];
for (let i = 1; i <= 10000; i++)
  docs.push({ _id: i, status: i % 4 ? "done" : "new", user: i % 100, total: (i * 37) % 1000, tags: ["t" + (i % 3), "all"] });
db.orders.insertMany(docs);
db.orders.countDocuments()
```

```text
10000
```

Функция `plan` печатает стадии выигравшего плана и счётчики из `explain`:

```javascript
const stages = p => p.stage + (p.indexName ? "(" + p.indexName + ")" : "") + (p.inputStage ? " <- " + stages(p.inputStage) : "");
const plan = c => { const e = c.explain("executionStats"); const s = e.executionStats;
  print(stages(e.queryPlanner.winningPlan), "| returned", s.nReturned, "keys", s.totalKeysExamined, "docs", s.totalDocsExamined); };
```

## Скан и индекс

```javascript
plan(db.orders.find({ user: 7 }));
db.orders.createIndex({ user: 1 });
plan(db.orders.find({ user: 7 }))
```

```text
COLLSCAN | returned 100 keys 0 docs 10000
FETCH <- IXSCAN(user_1) | returned 100 keys 100 docs 100
```

Было 10000 прочитанных документов ради 100 результатов, стало 100.

## Что запомнить

- Индекс под запрос
- ESR
- Префикс имеет значение
- Проверяйте explain
- Индексы не бесплатны

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
