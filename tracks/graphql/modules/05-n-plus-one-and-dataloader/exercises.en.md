---
title: "Exercises: N+1 and DataLoader"
lang: en
track: graphql
kind: module
doc: exercises
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: N+1 and DataLoader

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Counting

**Task:** add three more authors and check the numbers.

**Expected result:** with the loader — 1 query.

<details><summary>Hint</summary>

Change `authors` and `reviews`.

</details>

<details><summary>Solution</summary>

```js
const authors = { 1: 'Ann', 2: 'Bob', 3: 'Cid', 4: 'Dee', 5: 'Eve' };
const reviews = [1, 2, 3, 4, 5].map((authorId, i) => ({ text: `review ${i + 1}`, authorId }));
```

</details>

## 2. 🟡 A missing author

**Task:** return `null` for an unknown id.

**Expected result:** order kept.

<details><summary>Hint</summary>

`??`.

</details>

<details><summary>Solution</summary>

```js
authors: async ids => ids.map(id => (authors[id] ? { id, name: authors[id] } : null)),
```

</details>

## 3. 🔴 A query count test

**Task:** write a check `queries.length === 1`.

**Expected result:** the test fails on the naive version.

<details><summary>Hint</summary>

`node:assert`.

</details>

<details><summary>Solution</summary>

```js
import assert from 'node:assert/strict';

await run('dataloader', (context, id) => context.authorLoader.load(id));
assert.equal(queries.length, 1);
```

</details>
