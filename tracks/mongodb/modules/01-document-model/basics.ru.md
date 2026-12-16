---
title: "Документная модель: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Документная модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md) · **Время:** ~2 ч

Модуль о документах, типах BSON и отличиях от таблиц. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Документ

```javascript
db.products.insertOne({
  _id: 1,
  name: "Laptop",
  price: NumberDecimal("999.90"),
  tags: ["computer", "office"],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate("2026-01-15")
});
db.products.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Laptop',
  price: Decimal128('999.90'),
  tags: [ 'computer', 'office' ],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate('2026-01-15T00:00:00.000Z')
}
```

Вложенный объект `spec` и массив `tags` — часть документа, соединения не нужны. `_id` уникален в коллекции; если его не задать, драйвер добавит `ObjectId`.

## Соответствие понятий

| SQL | MongoDB |
|---|---|
| база | база |
| таблица | коллекция |
| строка | документ |
| столбец | поле |
| первичный ключ | `_id` |
| join | вложение или `$lookup` |

## Разные поля

```javascript
db.products.insertOne({ _id: 2, name: "Mug", price: NumberDecimal("7.50"), colour: "red" });
db.products.find({}, { _id: 0, name: 1, colour: 1, "spec.ramGb": 1 }).toArray()
```

```text
[
  { name: 'Laptop', spec: { ramGb: 16 } },
  { name: 'Mug', colour: 'red' }
]
```

У `Mug` нет `spec`, и это допустимо.

## Что запомнить

- Документ — агрегат
- Схема гибкая, но не отсутствует
- Типы имеют значение
- `_id` всегда уникален
- Не более 16 МиБ

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
