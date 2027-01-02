---
title: "Запросы"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 03-querying
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, querying, elemmatch, pagination, projection]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Запросы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Фильтр описывается документом с операторами. Для массивов важно отличать «любой элемент подходит под каждое условие» от `$elemMatch` — «один элемент под все». Сортировка должна быть однозначной, а глубокую пагинацию делают по ключу, а не через `skip`.

## Ключевые идеи

- Фильтр — это документ
- `$elemMatch` для одного элемента
- Однозначная сортировка
- Keyset вместо skip
- Типы ввода проверяйте

## Минимальный пример

```javascript
const ids = f => db.orders.find(f, { _id: 1 }).toArray().map(d => d._id);
printjson(ids({ total: { $gt: 50, $lt: 100 } }));
printjson(ids({ $or: [{ customer: "Bob" }, { total: 30 }] }));
printjson(ids({ customer: { $in: ["Ada", "Cy"] } }));
printjson(ids({ customer: /^a/i }))
```

```text
[
  3,
  4
]
[
  1,
  2
]
[
  1,
  3,
  4
]
[
  1,
  3
]
```

## Когда это нужно

- **Нужно:** любые выборки.
- **Не подходит:** сложные отчёты — [aggregation pipeline](../06-aggregation/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | фильтры и сортировка |
| [2. Продвинутая](advanced.ru.md) | массивы, пагинация, курсоры |
| [3. Экспертная](expert.ru.md) | поведение курсора и индексы |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: моделирование данных](../04-data-modeling/overview.ru.md)
- [Индексы](../05-indexes/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
