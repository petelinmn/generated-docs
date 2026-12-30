---
title: "Запросы и мутации"
lang: ru
track: graphql
kind: module
doc: overview
slug: 03-queries-and-mutations
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Запросы и мутации

🌐 **Русский** · [English](overview.en.md)

## Коротко

Аргументы и переменные делают запросы параметрическими, мутации изменяют данные, а ожидаемые отказы описывают в схеме.

## Ключевые идеи

- Переменные объявляют с типами.
- Фрагменты убирают повторы.
- Мутации возвращают payload.
- Ошибки пользователя — данные, сбои — `errors`.

## Минимальный пример

```graphql
mutation Place($input: OrderInput!) {
  placeOrder(input: $input) {
    order { id }
    userErrors { field message }
  }
}
```

## Когда это нужно

- ✅ Любое изменение данных через GraphQL.
- ❌ Изменение данных в `query`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аргументы, переменные, фрагменты, алиасы, мутации, два вида ошибок |
| [2. Продвинутая теория](advanced.ru.md) | операции, директивы |
| [3. Экспертная теория](expert.ru.md) | идемпотентность, порядок мутаций, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 03-queries-and-mutations level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 03-queries-and-mutations level 6` |

## Связанные материалы

- Раньше: [02](../02-schema-and-types/overview.ru.md)
- Дальше: [04 · Резолверы](../04-resolvers/overview.ru.md)
