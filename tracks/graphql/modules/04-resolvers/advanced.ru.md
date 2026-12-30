---
title: "Резолверы: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Резолверы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Маскировка ошибок

Библиотека кладёт сообщение исключения в ответ как есть. В продакшене неожиданные ошибки заменяют общим текстом и идентификатором, а подробности пишут в журнал.

```js
const safe = result.errors?.map(e =>
  e.originalError instanceof GraphQLError || !e.originalError ? e : new GraphQLError('Internal error', { path: e.path }));
```

## Тестирование

Схему проверяют вызовом `graphql()` без HTTP, резолверы — как обычные функции с поддельным context.

## Отмена

При отключении клиента работу стоит прекращать: сигнал отмены передают через context.

## Частые ошибки

- ❌ Открывать соединение с базой в каждом резолвере.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [graphql-js: errors](https://www.graphql-js.org/docs/graphql-errors/)
- [Spec: Errors](https://spec.graphql.org/September2025/#sec-Errors)
