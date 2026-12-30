---
title: "Exercises: Caching and performance"
lang: en
track: graphql
kind: module
doc: exercises
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Caching and performance

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Bound the cache

**Task:** keep at most 100 documents.

**Expected result:** old ones are evicted.

<details><summary>Hint</summary>

`Map` keeps insertion order.

</details>

<details><summary>Solution</summary>

```js
if (documents.size >= 100) documents.delete(documents.keys().next().value);
documents.set(hash, document);
```

</details>

## 2. 🟡 Only your own

**Task:** reject unregistered queries.

**Expected result:** client text is not accepted.

<details><summary>Hint</summary>

Fill the `Map` beforehand.

</details>

<details><summary>Solution</summary>

```js
async function handleTrusted({ hash }) {
  const document = documents.get(hash);
  if (!document) return { error: 'unknown query' };
  return execute({ schema, document, rootValue });
}
```

</details>

## 3. 🔴 A hit counter

**Task:** count the share of requests without parsing.

**Expected result:** in the three-call example, 1 hit of 3.

<details><summary>Hint</summary>

A counter in the `documents.get` branch.

</details>

<details><summary>Solution</summary>

```js
let hits = 0;
let total = 0;
// inside handle():
total++;
if (documents.has(hash)) hits++;
```

</details>
