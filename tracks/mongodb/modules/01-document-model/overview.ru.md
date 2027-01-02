---
title: "Документная модель"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 01-document-model
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Документная модель

🌐 **Русский** · [English](overview.en.md)

## Коротко

MongoDB хранит **документы** — вложенные структуры в формате **BSON** — в **коллекциях**. Схема не обязательна: документы одной коллекции могут различаться. То, что в реляционной модели лежало бы в нескольких таблицах, часто хранится одним документом.

## Ключевые идеи

- Документ — агрегат
- Схема гибкая, но не отсутствует
- Типы имеют значение
- `_id` всегда уникален
- Не более 16 МиБ

## Минимальный пример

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

## Когда это нужно

- **Подходит:** вложенные агрегаты, гибкие атрибуты.
- **Не подходит:** много связей и произвольные отчёты с соединениями.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | документы и соответствие понятий |
| [2. Продвинутая](advanced.ru.md) | типы, ObjectId, пределы |
| [3. Экспертная](expert.ru.md) | BSON и схема |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: CRUD](../02-crud/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [OpenSearch](../../../opensearch/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
