---
title: "Валидация схемы и её эволюция: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Валидация схемы и её эволюция: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Уровни и действие

```javascript
db.legacy.insertOne({ _id: 1, name: "old" });          // no validator yet
db.runCommand({ collMod: "legacy",
  validator: { $jsonSchema: { required: ["name", "version"] } },
  validationLevel: "moderate" });
printjson(db.legacy.updateOne({ _id: 1 }, { $set: { name: "still old" } }).modifiedCount);
try { db.legacy.insertOne({ name: "new" }); } catch (e) { print(e.code); }
```

```text
1
121
```

`moderate` не трогает уже существующие неподходящие документы при обновлении, но новые проверяет.

```javascript
db.runCommand({ collMod: "legacy", validationAction: "warn", validationLevel: "strict" });
db.legacy.insertOne({ _id: 2, name: "accepted with a warning in the log" });
db.legacy.countDocuments()
```

```text
2
```

## Найти нарушителей

```javascript
db.legacy.find({ $nor: [{ $jsonSchema: { required: ["name", "version"] } }] }, { _id: 1 }).toArray()
```

```text
[ { _id: 1 }, { _id: 2 } ]
```

## Миграция

```javascript
db.legacy.updateMany(
  { version: { $exists: false } },
  [{ $set: { version: 2, title: "$name" } }, { $unset: "name" }],
  { bypassDocumentValidation: true });
db.legacy.find().sort({ _id: 1 }).toArray()
```

```text
[
  { _id: 1, version: 2, title: 'still old' },
  { _id: 2, version: 2, title: 'accepted with a warning in the log' }
]
```

Обновление конвейером переименовывает поле на сервере.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
