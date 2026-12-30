---
title: "Кеширование и производительность: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Кеширование и производительность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## GET и заголовки

Запросы чтения по хешу отправляют `GET` и отдают `Cache-Control`. Срок ответа — минимальный из сроков полей.

## Клиентский кеш

Мутация должна возвращать изменённый объект с `id`: клиент обновит его везде. Добавление и удаление из списков требуют явного обновления.

## Измерения

Время на поле, число запросов к базе на операцию, размер ответа; имя операции — метка метрик.

## Частые ошибки

- ❌ Мутация без `id` в ответе.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [MDN: Cache-Control](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [OpenTelemetry semantic conventions: GraphQL](https://opentelemetry.io/docs/specs/semconv/graphql/)
