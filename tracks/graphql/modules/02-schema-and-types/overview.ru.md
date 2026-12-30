---
title: "Схема и типы"
lang: ru
track: graphql
kind: module
doc: overview
slug: 02-schema-and-types
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Схема и типы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Типы схемы — договор между сервером и клиентом. Особое значение имеют `!`, interface и union.

## Ключевые идеи

- Пять встроенных скаляров и свои.
- По умолчанию поле может быть `null`.
- `null` в обязательном поле поднимается к родителю.
- Interface — общие поля, union — разные варианты.

## Минимальный пример

```graphql
interface Item { id: ID! name: String! }
type Tea implements Item { id: ID! name: String! grams: Int! }
```

## Когда это нужно

- ✅ Проектирование любой схемы.
- ❌ Тип `JSON` вместо описания полей.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | скаляры, объекты, enum, списки, null, interface, union |
| [2. Продвинутая теория](advanced.ru.md) | input-типы, свои скаляры, директивы |
| [3. Экспертная теория](expert.ru.md) | распространение null, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 02-schema-and-types level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 02-schema-and-types level 6` |

## Связанные материалы

- Раньше: [01](../01-graphql-basics/overview.ru.md)
- Дальше: [03 · Запросы и мутации](../03-queries-and-mutations/overview.ru.md)
- [TypeScript](../../../typescript/overview.ru.md)
