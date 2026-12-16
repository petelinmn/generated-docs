---
title: "Планы запросов: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 07-query-plans
part: 2
tags: [mongodb, explain, query-optimizer, profiler]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Планы запросов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Регулярные выражения

```javascript
db.users.insertMany(["anna", "bob", "joanna"].map(n => ({ name: n })));
db.users.createIndex({ name: 1 });
for (const q of [/^ann/, /ann/]) {
  const s = db.users.find({ name: q }).explain("executionStats").executionStats;
  print(String(q), "returned", s.nReturned, "keys", s.totalKeysExamined);
}
```

```text
/^ann/ returned 2 keys 3
/ann/ returned 4 keys 6
```

Якорь `^` позволяет идти по диапазону индекса; без него просматриваются все ключи.

## Профилировщик

```javascript
db.setProfilingLevel(2);
db.orders.find({ total: 42 }).toArray();
db.setProfilingLevel(0);
const p = db.system.profile.find({ ns: db.getName() + ".orders", op: "query" }).sort({ ts: -1 }).limit(1).next();
printjson({ plan: p.planSummary, docs: p.docsExamined, returned: p.nreturned })
```

```text
{
  plan: 'COLLSCAN',
  docs: 20000,
  returned: 40
}
```

| Уровень | Что пишется |
|---|---|
| 0 | только медленные в лог |
| 1 | медленные (`slowms`, по умолчанию 100 мс) в `system.profile` |
| 2 | все операции — только временно |

## Использование индексов

```javascript
db.orders.find({ user: 1, city: "c1" }).toArray();  // uses one index
db.orders.aggregate([{ $indexStats: {} }]).toArray().map(i => i.name + " used=" + (Number(i.accesses.ops) > 0)).sort()
```

```text
[
  '_id_ used=false',
  'city_1 used=false',
  'user_1 used=false',
  'user_1_city_1 used=true'
]
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: explain results](https://www.mongodb.com/docs/manual/reference/explain-results/)
- [MongoDB Manual: Query plans](https://www.mongodb.com/docs/manual/core/query-plans/)
- [MongoDB Manual: Database profiler](https://www.mongodb.com/docs/manual/tutorial/manage-the-database-profiler/)
- [MongoDB Manual: $indexStats](https://www.mongodb.com/docs/manual/reference/operator/aggregation/indexStats/)
