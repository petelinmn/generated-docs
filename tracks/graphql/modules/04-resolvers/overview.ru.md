---
title: "Резолверы"
lang: ru
track: graphql
kind: module
doc: overview
slug: 04-resolvers
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Резолверы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Сервер обходит запрос как дерево и для каждого поля вызывает резолвер. Ошибка одного поля не отменяет остальные.

## Ключевые идеи

- Резолвер получает родителя, аргументы, контекст и сведения о поле.
- Поле без резолвера берёт одноимённое свойство.
- Асинхронные соседние поля выполняются одновременно.
- Контекст создаётся на каждый запрос.

## Минимальный пример

```js
resolve: (parent, args, context) => context.db.reviews(parent.id)
```

## Когда это нужно

- ✅ Реализация любого GraphQL-сервера.
- ❌ Бизнес-логика прямо в резолверах: ей место в отдельном слое.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | дерево выполнения, аргументы резолвера, context, асинхронность, частичные ошибки |
| [2. Продвинутая теория](advanced.ru.md) | слои, маскировка ошибок, тесты |
| [3. Экспертная теория](expert.ru.md) | алгоритм выполнения, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 04-resolvers level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 04-resolvers level 6` |

## Связанные материалы

- Раньше: [03](../03-queries-and-mutations/overview.ru.md)
- Дальше: [05 · N+1 и DataLoader](../05-n-plus-one-and-dataloader/overview.ru.md)
- [JavaScript](../../../javascript/overview.ru.md)
