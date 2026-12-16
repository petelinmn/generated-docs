---
title: "CRUD: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# CRUD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Upsert

```javascript
const result = db.users.updateOne(
  { _id: 4 },
  { $set: { name: "Di" }, $setOnInsert: { createdBy: "import" } },
  { upsert: true });
printjson({ matched: result.matchedCount, upsertedId: result.insertedId });
db.users.findOne({ _id: 4 })
```

```text
{
  matched: 0,
  upsertedId: 4
}
{ _id: 4, createdBy: 'import', name: 'Di' }
```

Если документ не найден, он создаётся из фильтра и операторов; `$setOnInsert` действует только при создании.

## `replaceOne` заменяет весь документ

```javascript
db.users.replaceOne({ _id: 3 }, { name: "Cy" });  // age is gone
db.users.findOne({ _id: 3 })
```

```text
{ _id: 3, name: 'Cy' }
```

## Атомарное условие и изменение

```javascript
db.stock.insertOne({ _id: "mug", left: 1 });
const sell = () => db.stock.findOneAndUpdate(
  { _id: "mug", left: { $gt: 0 } },   // condition and change are one atomic step
  { $inc: { left: -1 } },
  { returnDocument: "after" });
printjson(sell());
printjson(sell())
```

```text
{
  _id: 'mug',
  left: 0
}
null
```

Проверка «есть остаток» и списание происходят за один шаг, поэтому два покупателя не получат последнюю кружку. `findOneAndUpdate` возвращает документ, второй вызов — `null`.

## Ordered и unordered

```javascript
for (const ordered of [true, false]) {
  db.n.drop(); db.n.insertOne({ _id: 2 });
  try { db.n.insertMany([{ _id: 1 }, { _id: 2 }, { _id: 3 }], { ordered }); }
  catch (e) { print("ordered=" + ordered, "inserted:", e.result.insertedCount); }
  printjson(db.n.find().toArray().map(d => d._id));
}
```

```text
ordered=true inserted: 1
[
  2,
  1
]
ordered=false inserted: 2
[
  2,
  1,
  3
]
```

По умолчанию `insertMany` останавливается на первой ошибке; с `ordered: false` пропускает её и идёт дальше.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: CRUD operations](https://www.mongodb.com/docs/manual/crud/)
- [MongoDB Manual: Update operators](https://www.mongodb.com/docs/manual/reference/operator/update/)
- [MongoDB Manual: Atomicity and transactions](https://www.mongodb.com/docs/manual/core/write-operations-atomicity/)
- [MongoDB Manual: Retryable writes](https://www.mongodb.com/docs/manual/core/retryable-writes/)
