---
title: "Схема и типы: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Схема и типы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Свои скаляры

```js
import { GraphQLScalarType } from 'graphql';

export const DateTime = new GraphQLScalarType({
  name: 'DateTime',
  serialize: value => value.toISOString(),
  parseValue: value => new Date(value),
});
```

> ⚠️ Проверить: в graphql 17 методы скаляра переименованы (`coerceOutputValue` и др.); фрагмент не запускался — сверьтесь с документацией своей версии.

## Директивы

`@deprecated(reason: "…")` в схеме, `@include(if:)` и `@skip(if:)` в запросах.

## Описания

Строки в тройных кавычках перед типом и полем видны в инструментах.

## Лучшие практики

- Деньги — не `Float`: целые минорные единицы и код валюты.

## Частые ошибки

- ❌ Удалять значения `enum` без периода устаревания.

## Связанные материалы

- [Базы данных: SQL](../../../sql/overview.ru.md)

## Источники

- [Spec: Type System](https://spec.graphql.org/September2025/#sec-Type-System)
- [graphql-js: custom scalars](https://www.graphql-js.org/docs/custom-scalars/)
