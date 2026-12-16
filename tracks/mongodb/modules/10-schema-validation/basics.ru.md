---
title: "Валидация схемы и её эволюция: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Валидация схемы и её эволюция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Моделирование данных](../04-data-modeling/overview.ru.md) · **Время:** ~2 ч

Модуль о проверке документов и безопасном изменении их формы. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Коллекция с правилами

```javascript
db.createCollection("users", { validator: { $jsonSchema: {
  bsonType: "object",
  required: ["email", "age"],
  properties: {
    email: { bsonType: "string", pattern: "@" },
    age: { bsonType: "int", minimum: 0 }
  }
} } });
db.users.insertOne({ email: "a@x.com", age: NumberInt(30) })
```

```text
{
  acknowledged: true,
  insertedId: ObjectId('6b22b232d15a5634f53a0c0c')
}
```

## Отклонённый документ

```javascript
try {
  db.users.insertOne({ email: "nope", age: NumberInt(-1) });
} catch (e) {
  print(e.code, e.message);
  printjson(e.errInfo.details.schemaRulesNotSatisfied[0].propertiesNotSatisfied.map(p => p.propertyName));
}
```

```text
121 Document failed validation
[
  'email',
  'age'
]
```

`errInfo` перечисляет свойства, не прошедшие проверку.

## Что запомнить

- Гибкость с правилами
- Проверка при записи
- Старые данные проверяйте запросом
- Меняйте поэтапно
- Версия документа помогает

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
