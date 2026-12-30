---
title: "Exercises: GraphQL basics"
lang: en
track: graphql
kind: module
doc: exercises
slug: 01-graphql-basics
part: 1
tags: [graphql, api, query, rest, http]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: GraphQL basics

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A new field

**Task:** add `origin: String` to a product.

**Expected result:** the query returns a country or `null`.

<details><summary>Hint</summary>

Schema and data.

</details>

<details><summary>Solution</summary>

```js
// in the schema
//   origin: String
// in the data
{ id: '1', name: 'Green tea', price: 4.5, stock: 12, origin: 'Japan' }
```

</details>

## 2. 🟡 A new query

**Task:** add `inStock: [Product!]!`.

**Expected result:** only "Green tea".

<details><summary>Hint</summary>

A function in `root`.

</details>

<details><summary>Solution</summary>

```js
// in type Query
//   inStock: [Product!]!
inStock: () => products.filter(p => p.stock > 0),
```

</details>

## 3. 🔴 A client with errors

**Task:** write a function that throws on `errors`.

**Expected result:** a wrong query gives an exception.

<details><summary>Hint</summary>

Check the response body.

</details>

<details><summary>Solution</summary>

```js
async function gql(url, query, variables) {
  const reply = await fetch(url, {
    method: 'POST',
    headers: { 'content-type': 'application/json' },
    body: JSON.stringify({ query, variables }),
  });
  const { data, errors } = await reply.json();
  if (errors) throw new Error(errors.map(e => e.message).join('; '));
  return data;
}
```

</details>
