---
title: "Федерация и развитие: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Федерация и развитие: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Сущности федерации

```graphql
# catalogue subgraph
type Product @key(fields: "id") { id: ID! name: String! }

# reviews subgraph
type Product @key(fields: "id") { id: ID! reviews: [Review!]! }
```

Роутер получает `id` и `name` из каталога, затем по ключу запрашивает `reviews` у второго сервиса.

> ⚠️ Проверить: федерация здесь не запускалась; синтаксис директив — по документации Apollo Federation 2.

## Проверки в CI

Сравнить схему из ветки с опубликованной и с реально используемыми операциями.

## Частые ошибки

- ❌ Цепочки запросов между subgraph, образующие N+1 на уровне сети.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Federation directives](https://www.apollographql.com/docs/graphos/schema-design/federated-schemas/reference/directives)
- [GraphQL composite schemas working group](https://github.com/graphql/composite-schemas-spec)
