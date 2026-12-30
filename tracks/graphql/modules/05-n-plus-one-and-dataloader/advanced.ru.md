---
title: "N+1 и DataLoader: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# N+1 и DataLoader: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Один ко многим

```js
new DataLoader(async productIds => {
  const rows = await db.reviewsFor(productIds);
  return productIds.map(id => rows.filter(r => r.productId === id));
});
```

## Настройки

`maxBatchSize` ограничивает размер `IN`; `cacheKeyFn` нужен для составных ключей; `clear(key)` после изменения данных.

## Отсутствующие значения

Элемент `Error` в результате отклоняет только свой `load`.

## Частые ошибки

- ❌ Ключ-объект без `cacheKeyFn`: кеш не срабатывает.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [DataLoader API](https://github.com/graphql/dataloader#api)
