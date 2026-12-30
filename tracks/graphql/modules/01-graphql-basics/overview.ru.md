---
title: "Основы GraphQL"
lang: ru
track: graphql
kind: module
doc: overview
slug: 01-graphql-basics
part: 1
levels: [1, 2, 3, 4]
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Основы GraphQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

GraphQL — язык запросов к API и типизированная схема. Клиент перечисляет нужные поля и получает ответ той же формы.

## Ключевые идеи

- Один адрес, форму ответа задаёт клиент.
- Схема описывает всё, что можно запросить.
- Запрос проверяется по схеме до выполнения.
- Ошибки приходят в поле `errors`, часто вместе с данными.

## Минимальный пример

```graphql
{
  product(id: "1") {
    name
    price
  }
}
```

## Когда это нужно

- ✅ Несколько клиентов с разными нуждами и связанные данные.
- ❌ Простой CRUD с одним клиентом, выдача файлов, тяжёлый HTTP-кеш.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | запрос, схема, ответ, ошибки, HTTP, сравнение с REST |
| [2. Продвинутая теория](advanced.ru.md) | транспорт, инструменты, интроспекция |
| [3. Экспертная теория](expert.ru.md) | выполнение, спецификация, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 01-graphql-basics level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 01-graphql-basics level 6` |

## Связанные материалы

- Дальше: [02 · Схема и типы](../02-schema-and-types/overview.ru.md)
- [gRPC](../../../grpc-and-protobuf/overview.ru.md), [ASP.NET Core](../../../aspnet-core/overview.ru.md)
