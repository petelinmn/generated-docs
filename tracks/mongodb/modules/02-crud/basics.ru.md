---
title: "CRUD: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Документная модель](../01-document-model/overview.ru.md) · **Время:** ~2 ч

Модуль о базовых операциях и атомарности. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Вставка и чтение

```javascript
db.users.insertMany([
  { _id: 1, name: "Ada", age: 36, tags: ["admin"] },
  { _id: 2, name: "Bob", age: 17, tags: [] },
  { _id: 3, name: "Cy", age: 52 }
])
```

```text
{ acknowledged: true, insertedIds: { '0': 1, '1': 2, '2': 3 } }
```

```javascript
db.users.find({ age: { $gte: 18 } }, { _id: 0, name: 1 }).sort({ age: -1 }).toArray()
```

```text
[ { name: 'Cy' }, { name: 'Ada' } ]
```

Фильтр — документ; `$gte` — оператор сравнения; второй аргумент — проекция.

## Обновление и удаление

```javascript
db.users.updateOne({ _id: 1 }, { $set: { city: "London" }, $inc: { age: 1 }, $push: { tags: "author" } });
db.users.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Ada',
  age: 37,
  tags: [ 'admin', 'author' ],
  city: 'London'
}
```

```javascript
printjson(db.users.deleteMany({ age: { $lt: 18 } }));
db.users.countDocuments()
```

```text
{
  acknowledged: true,
  deletedCount: 1
}
2
```

## Что запомнить

- Операторы обновления
- Один документ атомарен
- Условие в фильтре
- Upsert с индексом
- Проверяйте счётчики результата

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
