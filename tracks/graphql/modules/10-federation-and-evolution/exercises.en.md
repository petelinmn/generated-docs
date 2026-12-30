---
title: "Exercises: Federation and evolution"
lang: en
track: graphql
kind: module
doc: exercises
slug: 10-federation-and-evolution
part: 3
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Exercises: Federation and evolution

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A CI check

**Task:** exit with code 1 on breaking changes.

**Expected result:** code 1 on the example.

<details><summary>Hint</summary>

`process.exitCode`.

</details>

<details><summary>Solution</summary>

```js
if (findBreakingChanges(before, after).length) process.exitCode = 1;
```

</details>

## 2. 🟡 A safe version

**Task:** change the new schema so there are no breaking changes.

**Expected result:** an empty BREAKING list.

<details><summary>Hint</summary>

`price` and `locale`.

</details>

<details><summary>Solution</summary>

```graphql
type Product { id: ID! title: String! name: String! @deprecated(reason: "Use title") price: Float! }
type Query { product(id: ID!, locale: String): Product status: Status }
```

</details>

## 3. 🔴 Deprecated list

**Task:** list deprecated fields of a schema.

**Expected result:** `Product.name`.

<details><summary>Hint</summary>

`deprecationReason`.

</details>

<details><summary>Solution</summary>

```js
import { isObjectType } from 'graphql';

for (const type of Object.values(after.getTypeMap())) {
  if (!isObjectType(type) || type.name.startsWith('__')) continue;
  for (const field of Object.values(type.getFields())) {
    if (field.deprecationReason) console.log(`${type.name}.${field.name}: ${field.deprecationReason}`);
  }
}
```

</details>
