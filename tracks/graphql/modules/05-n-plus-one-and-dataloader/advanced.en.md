---
title: "N+1 and DataLoader: advanced"
lang: en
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

# N+1 and DataLoader: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## One to many

```js
new DataLoader(async productIds => {
  const rows = await db.reviewsFor(productIds);
  return productIds.map(id => rows.filter(r => r.productId === id));
});
```

## Options

`maxBatchSize` limits the size of `IN`; `cacheKeyFn` is needed for composite keys; `clear(key)` after data changes.

## Missing values

An `Error` item in the result rejects only its own `load`.

## Common mistakes

- ❌ An object key without `cacheKeyFn`: the cache does not work.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [DataLoader API](https://github.com/graphql/dataloader#api)
