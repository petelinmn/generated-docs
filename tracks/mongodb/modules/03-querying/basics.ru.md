---
title: "Запросы: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Запросы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md) · **Время:** ~2 ч

Модуль о фильтрах, массивах, сортировке, курсорах и пагинации. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Данные

```javascript
db.orders.insertMany([
  { _id: 1, customer: "Ada", total: 30,  items: [{ sku: "pen", qty: 10 }, { sku: "pad", qty: 1 }] },
  { _id: 2, customer: "Bob", total: 120, items: [{ sku: "pc",  qty: 1 }] },
  { _id: 3, customer: "Ada", total: 75,  items: [{ sku: "pen", qty: 1 }, { sku: "pc", qty: 2 }] },
  { _id: 4, customer: "Cy",  total: 75,  items: [] }
]);
db.orders.countDocuments()
```

```text
4
```

## Фильтры

```javascript
const ids = f => db.orders.find(f, { _id: 1 }).toArray().map(d => d._id);
printjson(ids({ total: { $gt: 50, $lt: 100 } }));
printjson(ids({ $or: [{ customer: "Bob" }, { total: 30 }] }));
printjson(ids({ customer: { $in: ["Ada", "Cy"] } }));
printjson(ids({ customer: /^a/i }))
```

```text
[
  3,
  4
]
[
  1,
  2
]
[
  1,
  3,
  4
]
[
  1,
  3
]
```

Условия на разные поля объединяются по И; `$or` — по ИЛИ.

## Сортировка и лимит

```javascript
db.orders.find({}, { total: 1 }).sort({ total: -1, _id: 1 }).limit(3).toArray()
```

```text
[
  { _id: 2, total: 120 },
  { _id: 3, total: 75 },
  { _id: 4, total: 75 }
]
```

`_id` добавлен, чтобы порядок равных сумм был определён.

## Что запомнить

- Фильтр — это документ
- `$elemMatch` для одного элемента
- Однозначная сортировка
- Keyset вместо skip
- Типы ввода проверяйте

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Query documents](https://www.mongodb.com/docs/manual/tutorial/query-documents/)
- [MongoDB Manual: Query an array](https://www.mongodb.com/docs/manual/tutorial/query-arrays/)
- [MongoDB Manual: $elemMatch](https://www.mongodb.com/docs/manual/reference/operator/query/elemMatch/)
- [MongoDB Manual: cursor.sort](https://www.mongodb.com/docs/manual/reference/method/cursor.sort/)
