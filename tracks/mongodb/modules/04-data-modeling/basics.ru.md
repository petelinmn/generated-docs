---
title: "Моделирование данных: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 04-data-modeling
part: 1
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Моделирование данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [CRUD](../02-crud/overview.ru.md), [Запросы](../03-querying/overview.ru.md) · **Время:** ~3 ч

Модуль о выборе между вложением и ссылкой и о типовых паттернах схемы. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Вложение

```javascript
db.orders.insertOne({
  _id: 100,
  customer: { id: 7, name: "Ada" },          // a snapshot of the name
  lines: [{ sku: "pen", title: "Pen", qty: 3, price: 2 }],
  status: "new"
});
db.orders.findOne({ _id: 100 }).lines
```

```text
[ { sku: 'pen', title: 'Pen', qty: 3, price: 2 } ]
```

Заказ читается одним запросом. Имя покупателя и цена — **снимки** на момент заказа: это не дубликат по ошибке, а история.

## Ссылка

```javascript
db.authors.insertOne({ _id: 1, name: "Ada" });
db.posts.insertMany([{ _id: 1, authorId: 1, title: "One" }, { _id: 2, authorId: 1, title: "Two" }]);
db.posts.aggregate([
  { $match: { authorId: 1 } },
  { $lookup: { from: "authors", localField: "authorId", foreignField: "_id", as: "author" } },
  { $unwind: "$author" },
  { $project: { _id: 0, title: 1, "author.name": 1 } }
]).toArray()
```

```text
[
  { title: 'One', author: { name: 'Ada' } },
  { title: 'Two', author: { name: 'Ada' } }
]
```

Статьи ссылаются на автора по `_id`; объединяет их `$lookup`.

## Как выбрать

| Вопрос | Вложить | Ссылаться |
|---|---|---|
| читаются вместе? | да | нет |
| связь | один — немного | один — очень много, многие — многие |
| дочерние растут без предела? | нет | да |
| нужно менять отдельно и часто? | редко | часто |

## Что запомнить

- Модель от запросов
- Вместе читается — вместе лежит
- Массивы ограничивайте
- Дубли бывают осознанными
- Целостность — в приложении

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Data Modeling](https://www.mongodb.com/docs/manual/data-modeling/)
- [MongoDB Manual: Schema design patterns](https://www.mongodb.com/docs/manual/data-modeling/design-patterns/)
- [MongoDB Manual: $lookup](https://www.mongodb.com/docs/manual/reference/operator/aggregation/lookup/)
