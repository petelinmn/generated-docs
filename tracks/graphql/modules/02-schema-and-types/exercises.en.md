---
title: "Exercises: Schema and types"
lang: en
track: graphql
kind: module
doc: exercises
slug: 02-schema-and-types
part: 1
tags: [graphql, schema, types, nullability, union, interface]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Schema and types

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A third type

**Task:** add `Teapot implements Item` with `volumeMl`.

**Expected result:** visible in `items`.

<details><summary>Hint</summary>

`__typename` in data.

</details>

<details><summary>Solution</summary>

```js
// schema: type Teapot implements Item { id: ID! name: String! volumeMl: Int! }
// data:
{ __typename: 'Teapot', id: '3', name: 'Kyusu', volumeMl: 300 }
```

</details>

## 2. 🟡 Contain the error

**Task:** make a failure of `broken` not null `partly`.

**Expected result:** `partly` stays.

<details><summary>Hint</summary>

Remove one `!`.

</details>

<details><summary>Solution</summary>

```graphql
type Query {
  broken: [String!]
  partly: [String]!
}
```

</details>

## 3. 🔴 A search result

**Task:** add a common fragment for `Cup` and `Tea`.

**Expected result:** a query without repetition.

<details><summary>Hint</summary>

A fragment on the `Item` interface.

</details>

<details><summary>Solution</summary>

```graphql
{
  search(text: "cha") {
    ... on Item { id name }
  }
}
```

</details>
