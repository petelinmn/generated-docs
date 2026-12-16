---
title: "Индексы: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 05-indexes
part: 1
tags: [mongodb, indexes, compound-index, esr-rule, ttl-index]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Индексы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## ESR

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

С порядком равенство—диапазон—сортировка есть стадия `SORT` в памяти. С ESR сортировку даёт индекс; ключей читается больше, но сортировки нет и `limit` может остановиться рано.

## Покрывающий запрос

```javascript
db.orders.createIndex({ user: 1, total: 1 });
plan(db.orders.find({ user: 7 }, { _id: 0, total: 1 }).hint("user_1_total_1"))
```

```text
PROJECTION_COVERED <- IXSCAN(user_1_total_1) | returned 100 keys 100 docs 0
```

`docs 0`: все поля взяты из индекса.

## Partial и multikey

```javascript
db.orders.createIndex({ total: 1 }, { name: "newOnly", partialFilterExpression: { status: "new" } });
plan(db.orders.find({ total: 500, status: "new" }).hint("newOnly"));
plan(db.orders.find({ total: 500 }))
```

```text
FETCH <- IXSCAN(newOnly) | returned 10 keys 10 docs 10
COLLSCAN | returned 10 keys 0 docs 10000
```

Частичный индекс используется, только если запрос гарантированно входит в его условие.

```javascript
db.orders.createIndex({ tags: 1 });
const e = db.orders.find({ tags: "t1" }).hint("tags_1").explain();
print("multikey:", e.queryPlanner.winningPlan.inputStage.isMultiKey)
```

```text
multikey: true
```

## Unique, collation и TTL

```javascript
db.u.createIndex({ email: 1 }, { unique: true, collation: { locale: "en", strength: 2 } });
db.u.insertOne({ email: "a@x.com" });
try { db.u.insertOne({ email: "A@x.com" }); } catch (e) { print(e.code, "duplicate despite the case"); }
```

```text
11000 duplicate despite the case
```

```javascript
db.sessions.createIndex({ createdAt: 1 }, { expireAfterSeconds: 3600 });
db.sessions.getIndexes().map(i => ({ name: i.name, ttl: i.expireAfterSeconds }))
```

```text
[
  { name: '_id_', ttl: undefined },
  { name: 'createdAt_1', ttl: 3600 }
]
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Indexes](https://www.mongodb.com/docs/manual/indexes/)
- [MongoDB Manual: ESR guideline](https://www.mongodb.com/docs/manual/tutorial/equality-sort-range-guideline/)
- [MongoDB Manual: TTL indexes](https://www.mongodb.com/docs/manual/core/index-ttl/)
- [MongoDB Manual: Partial indexes](https://www.mongodb.com/docs/manual/core/index-partial/)
