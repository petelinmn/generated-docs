---
title: "Упражнения: Резолверы"
lang: ru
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

# Упражнения: Резолверы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Вычисляемое поле

**Задача:** добавить `Product.shout` — имя заглавными.

**Ожидаемый результат:** `GREEN TEA`.

<details><summary>Подсказка</summary>

Резолвер с `product`.

</details>

<details><summary>Решение</summary>

```js
shout: { type: GraphQLString, resolve: product => product.name.toUpperCase() },
```

</details>

## 2. 🟡 Аргумент

**Задача:** дать `label` аргумент `brackets: Boolean = true`.

**Ожидаемый результат:** без скобок при `false`.

<details><summary>Подсказка</summary>

`args` в определении и резолвере.

</details>

<details><summary>Решение</summary>

```js
label: {
  type: GraphQLString,
  args: { brackets: { type: GraphQLBoolean, defaultValue: true } },
  resolve: (product, { brackets }, { currency }) =>
    brackets ? `${product.name} [${currency}]` : `${product.name} ${currency}`,
},
```

</details>

## 3. 🔴 Замер

**Задача:** обернуть резолвер так, чтобы он писал длительность.

**Ожидаемый результат:** строка на каждый вызов.

<details><summary>Подсказка</summary>

Функция высшего порядка.

</details>

<details><summary>Решение</summary>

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
