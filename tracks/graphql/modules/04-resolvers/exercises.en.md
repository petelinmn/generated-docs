---
title: "Exercises: Resolvers"
lang: en
track: graphql
kind: module
doc: exercises
slug: 04-resolvers
part: 1
tags: [graphql, resolvers, execution, context, partial-errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Resolvers

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A computed field

**Task:** add `Product.shout`, the name in capitals.

**Expected result:** `GREEN TEA`.

<details><summary>Hint</summary>

A resolver with `product`.

</details>

<details><summary>Solution</summary>

```js
shout: { type: GraphQLString, resolve: product => product.name.toUpperCase() },
```

</details>

## 2. 🟡 An argument

**Task:** give `label` an argument `brackets: Boolean = true`.

**Expected result:** no brackets when `false`.

<details><summary>Hint</summary>

`args` in the definition and resolver.

</details>

<details><summary>Solution</summary>

```js
label: {
  type: GraphQLString,
  args: { brackets: { type: GraphQLBoolean, defaultValue: true } },
  resolve: (product, { brackets }, { currency }) =>
    brackets ? `${product.name} [${currency}]` : `${product.name} ${currency}`,
},
```

</details>

## 3. 🔴 Timing

**Task:** wrap a resolver so it logs its duration.

**Expected result:** a line per call.

<details><summary>Hint</summary>

A higher-order function.

</details>

<details><summary>Solution</summary>

```js
const timed = resolve => async (parent, args, context, info) => {
  const start = performance.now();
  try {
    return await resolve(parent, args, context, info);
  } finally {
    console.log(`${info.parentType.name}.${info.fieldName}: ${(performance.now() - start).toFixed(1)} ms`);
  }
};
```

</details>
