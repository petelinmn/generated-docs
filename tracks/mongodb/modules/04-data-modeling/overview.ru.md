---
title: "Моделирование данных"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 04-data-modeling
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, data-modeling, embedding, referencing, schema-patterns]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Моделирование данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модель строят **от запросов**: что читается вместе, лежит вместе. **Вложение** даёт быстрое чтение и атомарность, **ссылки** — отсутствие дублей и рост без ограничений. Массивы не должны расти бесконечно; для этого есть паттерны subset, bucket и computed.

## Ключевые идеи

- Модель от запросов
- Вместе читается — вместе лежит
- Массивы ограничивайте
- Дубли бывают осознанными
- Целостность — в приложении

## Минимальный пример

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

## Когда это нужно

- **Нужно:** перед созданием коллекций.
- **Пересмотр:** когда меняются запросы и объёмы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | вложение и ссылка |
| [2. Продвинутая](advanced.ru.md) | паттерны subset, bucket, computed |
| [3. Экспертная](expert.ru.md) | дублирование и целостность |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: индексы](../05-indexes/overview.ru.md)
- [Aggregation pipeline](../06-aggregation/overview.ru.md)
- [Нормализация в SQL](../../../sql/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
