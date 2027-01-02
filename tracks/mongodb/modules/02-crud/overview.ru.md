---
title: "CRUD"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 02-crud
part: 1
levels: [1, 2, 3, 4]
tags: [mongodb, crud, update-operators, upsert, atomicity]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# CRUD

🌐 **Русский** · [English](overview.en.md)

## Коротко

Четыре группы операций: `insert…`, `find…`, `update…`/`replace…`, `delete…`. Обновляют **операторами** (`$set`, `$inc`, `$push`), а не переписыванием документа. Изменение одного документа атомарно.

## Ключевые идеи

- Операторы обновления
- Один документ атомарен
- Условие в фильтре
- Upsert с индексом
- Проверяйте счётчики результата

## Минимальный пример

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

## Когда это нужно

- **Нужно:** повседневная работа с данными.
- **Осторожно:** массовые изменения без фильтра.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | вставка, чтение, изменение, удаление |
| [2. Продвинутая](advanced.ru.md) | upsert, replace, атомарность, ordered |
| [3. Экспертная](expert.ru.md) | гарантии записи |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: запросы](../03-querying/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
