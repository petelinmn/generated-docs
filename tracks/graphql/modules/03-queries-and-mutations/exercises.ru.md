---
title: "Упражнения: Запросы и мутации"
lang: ru
track: graphql
kind: module
doc: exercises
slug: 03-queries-and-mutations
part: 1
tags: [graphql, mutation, variables, fragments, errors]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Упражнения: Запросы и мутации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Переменная по умолчанию

**Задача:** запросить заказ с `$id: ID! = "1"`.

**Ожидаемый результат:** без переменных приходит заказ 1.

<details><summary>Подсказка</summary>

Значение в объявлении.

</details>

<details><summary>Решение</summary>

Значение по умолчанию пишется прямо в объявлении; без переменных запрос использует его:

```graphql
query ($id: ID! = "1") { order(id: $id) { item } }
```

</details>

## 2. 🟡 Отмена

**Задача:** добавить `cancelOrder(id: ID!): OrderPayload!`.

**Ожидаемый результат:** для несуществующего — `userErrors`.

<details><summary>Подсказка</summary>

`orders.delete`.

</details>

<details><summary>Решение</summary>

```js
cancelOrder: ({ id }) => {
  const order = orders.get(id);
  if (!order) return { order: null, userErrors: [{ field: 'id', message: 'no such order' }] };
  orders.delete(id);
  return { order, userErrors: [] };
},
```

</details>

## 3. 🔴 Идемпотентный заказ

**Задача:** не создавать второй заказ при повторе с тем же ключом.

**Ожидаемый результат:** один и тот же `id`.

<details><summary>Подсказка</summary>

`Map` ключ → результат.

</details>

<details><summary>Решение</summary>

```js
const done = new Map();

// input OrderInput { item: String! quantity: Int! = 1 key: String! }
placeOrder: ({ input }) => {
  if (done.has(input.key)) return done.get(input.key);
  const order = { id: String(orders.size + 1), ...input };
  orders.set(order.id, order);
  const result = { order, userErrors: [] };
  done.set(input.key, result);
  return result;
},
```

</details>
