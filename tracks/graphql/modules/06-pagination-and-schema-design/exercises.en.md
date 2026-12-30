---
title: "Exercises: Pagination and schema design"
lang: en
track: graphql
kind: module
doc: exercises
slug: 06-pagination-and-schema-design
part: 2
tags: [graphql, pagination, cursor, connections, schema-design]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Pagination and schema design

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A bound

**Task:** reject `first` outside 1–100.

**Expected result:** an error on 1000.

<details><summary>Hint</summary>

`GraphQLError`.

</details>

<details><summary>Solution</summary>

```js
if (first < 1 || first > 100) throw new GraphQLError('first must be between 1 and 100');
```

</details>

## 2. 🟡 nodes

**Task:** add a `nodes` field to the connection.

**Expected result:** a list without `edges`.

<details><summary>Hint</summary>

The same as `page`.

</details>

<details><summary>Solution</summary>

```js
// type ProductConnection { nodes: [Product!]! ... }
return { nodes: page, edges: /* as before */ [], pageInfo };
```

</details>

## 3. 🔴 By name

**Task:** page by `(name, id)`.

**Expected result:** equal names are not lost.

<details><summary>Hint</summary>

The cursor is JSON of two values.

</details>

<details><summary>Solution</summary>

```js
const encode = p => Buffer.from(JSON.stringify([p.name, p.id])).toString('base64');
const after = (p, [name, id]) => p.name > name || (p.name === name && p.id > id);
// sort by name, then id; filter with `after`; take first + 1
```

</details>
