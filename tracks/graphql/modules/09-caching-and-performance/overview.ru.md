---
title: "Кеширование и производительность"
lang: ru
track: graphql
kind: module
doc: overview
slug: 09-caching-and-performance
part: 3
levels: [1, 2, 3, 4]
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Кеширование и производительность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один `POST`-адрес мешает обычному HTTP-кешу, поэтому кешируют на нескольких уровнях и передают запросы по их хешу.

## Ключевые идеи

- Разбор и проверку можно кешировать по тексту.
- Persisted query: вместо текста — хеш.
- Клиент кеширует объекты по типу и `id`.
- Сначала измеряют, потом оптимизируют.

## Минимальный пример

```json
{ "extensions": { "persistedQuery": { "version": 1, "sha256Hash": "…" } } }
```

## Когда это нужно

- ✅ Заметная нагрузка и повторяющиеся запросы.
- ❌ Кешировать до измерения и без правил сброса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | уровни кеша, кеш разбора, persisted queries |
| [2. Продвинутая теория](advanced.ru.md) | HTTP GET и CDN, кеш клиента |
| [3. Экспертная теория](expert.ru.md) | инвалидация, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 09-caching-and-performance level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 09-caching-and-performance level 6` |

## Связанные материалы

- Раньше: [05](../05-n-plus-one-and-dataloader/overview.ru.md)
- Дальше: [10 · Федерация](../10-federation-and-evolution/overview.ru.md)
- [Redis](../../../redis/overview.ru.md), [Веб-платформа](../../../web-platform/overview.ru.md)
