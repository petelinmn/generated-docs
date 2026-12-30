---
title: "Основы GraphQL: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Основы GraphQL: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Интроспекция

Схему можно запросить самим GraphQL: поля `__schema`, `__type`, `__typename`. На этом построены автодополнение и генерация типов.

```graphql
{ __type(name: "Product") { fields { name } } }
```

## Имя операции

`query ProductCard { … }` помогает в журналах и метриках; если в документе несколько операций, имя указывают в `operationName`.

## Коды HTTP и ошибки

Ошибки разбора и проверки — вина клиента; ошибки резолверов — часть ответа с данными.

## Лучшие практики

- Значения только через переменные.
- Называть операции.

## Частые ошибки

- ❌ Ждать, что неизвестное поле вернётся как `null`.

## Связанные материалы

- [Веб-платформа](../../../web-platform/overview.ru.md)

## Источники

- [Introspection](https://graphql.org/learn/introspection/)
- [GraphQL over HTTP (draft)](https://graphql.github.io/graphql-over-http/draft/)
