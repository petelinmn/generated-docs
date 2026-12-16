---
title: "Документная модель: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Документная модель: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Уникальность `_id`

```javascript
try {
  db.products.insertOne({ _id: 1, name: "Duplicate" });
} catch (e) {
  print(e.code, e.message.split(" dup key")[0]);
}
```

```text
11000 E11000 duplicate key error collection: learnmongo01.products index: _id_
```

Код 11000 — нарушение уникального индекса, `_id` индексирован всегда.

## Типы важны

```javascript
db.t.insertOne({ _id: 1, a: 1, b: NumberInt(1), c: NumberLong("1"), d: NumberDecimal("0.1"), e: "1", f: null });
db.t.aggregate([{ $project: {
  _id: 0, a: { $type: "$a" }, b: { $type: "$b" }, c: { $type: "$c" },
  d: { $type: "$d" }, e: { $type: "$e" }, f: { $type: "$f" }, g: { $type: "$g" } } }]).toArray()
```

```text
[
  {
    a: 'int',
    b: 'int',
    c: 'long',
    d: 'decimal',
    e: 'string',
    f: 'null',
    g: 'missing'
  }
]
```

`1`, `NumberInt(1)` и `"1"` — разные типы: `mongosh` сохраняет небольшое целое JavaScript как `int`, а дробное — как `double`. Для денег берите `decimal`. Отсутствующее поле — `missing`, и это не то же самое, что `null`.

## ObjectId

```javascript
const id = ObjectId("65a4f0000000000000000000");
printjson(id.getTimestamp());
printjson(ObjectId().toString().length)
```

```text
ISODate('2024-01-15T08:42:40.000Z')
24
```

12 байт: 4 — время создания, 5 — случайное значение процесса, 3 — счётчик. Строковый вид — 24 шестнадцатеричных знака.

## Предел размера

```javascript
try {
  db.big.insertOne({ data: "x".repeat(16 * 1024 * 1024) });
} catch (e) {
  print(e.name + ": " + e.message.slice(0, 80));
}
```

```text
MongoServerError: object to insert too large. size in bytes: 16777249, max size: 16777216
```

Документ не больше 16 МиБ; растущий без конца массив — ошибка моделирования.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
