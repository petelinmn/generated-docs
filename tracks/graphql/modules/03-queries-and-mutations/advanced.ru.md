---
title: "Запросы и мутации: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Запросы и мутации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порядок мутаций

Поля верхнего уровня одной мутации выполняются по очереди, но это не транзакция: сбой второго не отменяет первое.

## Идемпотентность

Для повторов после обрыва связи клиент передаёт ключ: `placeOrder(input: { …, idempotencyKey: "…" })`, сервер запоминает результат.

## Директивы запроса

`@include(if: $full)`, `@skip(if: $short)`.

## Коды ошибок

Машинно читаемый код кладут в `extensions.code`.

## Частые ошибки

- ❌ Изменять данные в резолвере `query`: клиенты и инструменты вправе повторять и кешировать запросы.

## Связанные материалы

- [SQL](../../../sql/overview.ru.md), [микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Spec: Normal and Serial Execution](https://spec.graphql.org/September2025/#sec-Normal-and-Serial-Execution)
- [graphql-js: mutations](https://www.graphql-js.org/docs/mutations-and-input-types/)
