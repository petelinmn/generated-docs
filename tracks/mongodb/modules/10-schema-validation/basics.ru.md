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
updated: 2026-12-24
---

# Валидация схемы и её эволюция: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Моделирование данных](../04-data-modeling/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 04](../04-data-modeling/basics.ru.md) схема документов выбиралась на этапе проектирования, но сама коллекция не мешала записать что угодно. Теперь правила проверяет база. К концу модуля читатель умеет:

- задавать правила полей через `$jsonSchema` и читать причину отказа;
- вводить правила в уже заполненную коллекцию и находить нарушителей;
- выбирать `validationLevel` и `validationAction` и исправлять данные конвейером обновления.

## Модель: вахтёр на входе

MongoDB по умолчанию принимает любой документ, и это удобно для прототипа, но с ростом приложения мусор копится: возраст строкой, почта без `@`. **Проверка схемы** (schema validation) — вахтёр на входе коллекции: каждая запись проходит проверку по правилам, записанным как **JSON Schema** (`$jsonSchema`): какие поля обязательны, какого они типа, какие у них границы. Правила хранятся в самой коллекции. Две настройки определяют строгость: **`validationAction`** (что делать с нарушителем: `error` — отклонить, `warn` — пустить и записать предупреждение в журнал) и **`validationLevel`** (кого проверять: `strict` — все записи, `moderate` — только документы, которые правилам уже соответствуют). Гибкость схемы сохраняется: правила можно добавлять и менять на живой коллекции.

```mermaid
flowchart LR
  W["insert / update"] --> V{"validator: $jsonSchema"}
  V -->|"valid"| S["stored"]
  V -->|"invalid, action = error"| E["rejected: code 121"]
  V -->|"invalid, action = warn"| L["stored + log warning"]
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы используют коллекцию `users`, сценарий — `members`; чтобы выполнить примеры заново, коллекции сбрасывают командами `db.users.drop()` и `db.members.drop()`.

```javascript
use shop
db.users.drop()
db.members.drop()
```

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

## Сценарий: ввести правила в уже заполненную коллекцию

В коллекции `members` уже есть данные, среди них некорректный документ: почта без `@` и возраст строкой. Сценарий показывает, как включить схему на лету, найти нарушителей, чем отличаются уровни `moderate` и `strict`, как исправить данные конвейером обновления и что делает действие `warn`.

```javascript
const schema = { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@" }, age: { bsonType: "int", minimum: 0 } } }

db.members.insertMany([{ _id: 1, email: "ann@x.com", age: 30 }, { _id: 2, email: "bob", age: "41" }]).acknowledged

db.runCommand({ collMod: "members", validator: { $jsonSchema: schema }, validationLevel: "moderate", validationAction: "error" }).ok

db.members.find({ $nor: [{ $jsonSchema: schema }] }, { email: 1, age: 1 })

db.members.updateOne({ _id: 2 }, { $set: { note: "checked" } }).modifiedCount

db.runCommand({ collMod: "members", validationLevel: "strict" }).ok

db.members.updateOne({ _id: 2 }, { $set: { note: "checked again" } })

db.members.updateOne({ _id: 2 }, [{ $set: { age: { $toInt: "$age" }, email: { $concat: ["$email", "@x.com"] } } }]).modifiedCount

db.members.find({ $nor: [{ $jsonSchema: schema }] }).toArray().length

db.members.insertOne({ email: "eve@x.com", age: 25 }).acknowledged

db.members.insertOne({ email: "zed@x.com", age: 25.5 })

db.runCommand({ collMod: "members", validationAction: "warn" }).ok

db.members.insertOne({ email: "zed", age: -1 }).acknowledged

db.members.countDocuments()
```

```text
const schema = { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@" }, age: { bsonType: "int", minimum: 0 } } }
db.members.insertMany([{ _id: 1, email: "ann@x.com", age: 30 }, { _id: 2, email: "bob", age: "41" }]).acknowledged
true
db.runCommand({ collMod: "members", validator: { $jsonSchema: schema }, validationLevel: "moderate", validationAction: "error" }).ok
1
db.members.find({ $nor: [{ $jsonSchema: schema }] }, { email: 1, age: 1 })
[ { _id: 2, email: 'bob', age: '41' } ]
db.members.updateOne({ _id: 2 }, { $set: { note: "checked" } }).modifiedCount
1
db.runCommand({ collMod: "members", validationLevel: "strict" }).ok
1
db.members.updateOne({ _id: 2 }, { $set: { note: "checked again" } })
Uncaught MongoServerError: Plan executor error during update :: caused by :: Document failed validation
db.members.updateOne({ _id: 2 }, [{ $set: { age: { $toInt: "$age" }, email: { $concat: ["$email", "@x.com"] } } }]).modifiedCount
1
db.members.find({ $nor: [{ $jsonSchema: schema }] }).toArray().length
0
db.members.insertOne({ email: "eve@x.com", age: 25 }).acknowledged
true
db.members.insertOne({ email: "zed@x.com", age: 25.5 })
Uncaught MongoServerError: Document failed validation
db.runCommand({ collMod: "members", validationAction: "warn" }).ok
1
db.members.insertOne({ email: "zed", age: -1 }).acknowledged
true
db.members.countDocuments()
4
```

### Разбор

- Правила добавлены командой `collMod` к существующей коллекции: старые документы не проверяются и не изменяются. Запрос `$nor: [{ $jsonSchema: schema }]` находит документы, нарушающие схему: найден документ 2.
- На уровне `moderate` проверяются вставки и изменения только тех документов, которые схеме уже соответствовали; нарушитель 2 обновился (`note`) без ошибки. После перехода на `strict` то же изменение отклонено: `Document failed validation`. Строгий уровень проверяет любой документ при записи.
- Исправление конвейером обновления `[{ $set: { age: { $toInt: "$age" }, email: { $concat: [...] } } }]` вычисляет новые значения из старых в одной операции. Итоговый документ соответствует схеме, поэтому `strict` его принял; нарушителей больше нет (0).
- Новая вставка с `age: 25` принята, с `25.5` — отклонена: `bsonType: "int"` не допускает дробное число. Целые числа JavaScript `mongosh` сохраняет как `int`.
- `validationAction: "warn"` не отклоняет документ, а пишет предупреждение в журнал сервера: документ с почтой `zed` и возрастом `-1` вставлен, и в коллекции стало 4 документа. Такой режим удобен для безопасного внедрения правил: сначала смотрят журнал, затем включают `error`.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| несколько приложений пишут в одну коллекцию | проверка схемы в базе | договорённость «все пишут правильно» |
| обязательные поля, типы, диапазоны | `$jsonSchema` | проверка только в приложении |
| коллекция уже содержит старые данные | `moderate`, затем исправление и `strict` | сразу `strict`: старые документы нельзя изменить |
| безопасное внедрение правил | `warn`, потом `error` | сразу `error` в проде |
| исправить форму данных | конвейер обновления с `$set` и `$toInt` | цикл в приложении |
| сложная бизнес-логика (связи между документами) | код приложения и транзакции | валидатор: он видит только один документ |
| прототип, схема не определена | без валидатора | жёсткие правила, которые меняются каждый день |

Сравнение с аналогами: В реляционной базе схему задаёт `CREATE TABLE` и ограничения `CHECK`, `NOT NULL`, внешние ключи ([SQL: DDL](../../../sql/modules/06-ddl-and-constraints/basics.ru.md)), и изменить её нельзя без миграции. В MongoDB схема необязательна и меняется на лету, а проверка работает при записи и только в пределах одного документа: ссылочной целостности нет. Для типизированных клиентов добавляют проверку в приложении ([Pydantic](../../../python/libraries/pydantic/overview.ru.md), [MongoDB в приложениях](../16-mongodb-in-applications/basics.ru.md)); обе проверки дополняют друг друга.

## Попробуйте сами

1. Что делает `collMod` с документами, которые уже лежат в коллекции?
2. Чем `moderate` отличается от `strict`?
3. Для чего режим `warn`?

<details>
<summary>Ответы</summary>

1. Добавляет правила для будущих записей, а существующие документы не проверяет и не меняет; нарушителей находят запросом `$nor: [{ $jsonSchema: ... }]` (сценарий).
2. `moderate` проверяет только документы, которые схеме уже соответствуют, а нарушитель обновляется без ошибки; `strict` проверяет любой документ при записи (сценарий).
3. Он пропускает нарушителя и пишет предупреждение в журнал, поэтому правила можно внедрять без отказов, а потом переключить на `error` (сценарий).

</details>

## Итоги

- Проверка схемы хранится в коллекции и выполняется при записи; правила задаются через `$jsonSchema`.
- Отказ имеет код `121` и подробности в `errInfo`.
- `validationAction` выбирает отклонять (`error`) или предупреждать (`warn`); `validationLevel` — проверять все записи (`strict`) или только соответствующие правилам (`moderate`).
- Правила можно ввести на живой коллекции через `collMod`; существующие данные не меняются.
- Данные исправляют конвейером обновления; нарушителей находят через `$nor` и `$jsonSchema`.

**Дальше:** правила проверяют запись, а что если нужно реагировать на изменения? Потоки изменений — в [модуле 11](../11-change-streams/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Schema validation](https://www.mongodb.com/docs/manual/core/schema-validation/)
- [MongoDB Manual: $jsonSchema](https://www.mongodb.com/docs/manual/reference/operator/query/jsonSchema/)
- [MongoDB Manual: Specify validation level](https://www.mongodb.com/docs/manual/core/schema-validation/specify-validation-level/)
- [MongoDB Manual: Updates with aggregation pipeline](https://www.mongodb.com/docs/manual/tutorial/update-documents-with-aggregation-pipeline/)
