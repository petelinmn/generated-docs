---
title: "N+1 и DataLoader"
lang: ru
track: graphql
kind: module
doc: overview
slug: 05-n-plus-one-and-dataloader
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 и DataLoader

🌐 **Русский** · [English](overview.en.md)

## Коротко

Резолвер, ходящий в базу за каждым элементом списка, даёт N+1 запрос. DataLoader собирает ключи и делает один.

## Ключевые идеи

- N+1 возникает из независимости резолверов.
- DataLoader группирует вызовы одного шага.
- Пакетная функция возвращает результаты в порядке ключей.
- Загрузчик создаётся на запрос.

## Минимальный пример

```js
const authorLoader = new DataLoader(ids => db.authors(ids));
await authorLoader.load(1);
```

## Когда это нужно

- ✅ Связанные данные в списках.
- ❌ Один объект без списков: выигрыша нет.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проблема N+1, пакетная загрузка, кеш на запрос |
| [2. Продвинутая теория](advanced.ru.md) | порядок ключей, один-ко-многим, альтернативы |
| [3. Экспертная теория](expert.ru.md) | планирование пакета, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 05-n-plus-one-and-dataloader level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 05-n-plus-one-and-dataloader level 6` |

## Связанные материалы

- Раньше: [04](../04-resolvers/overview.ru.md)
- Дальше: [06 · Пагинация](../06-pagination-and-schema-design/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md), [SQL](../../../sql/overview.ru.md)
