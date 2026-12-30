---
title: "Упражнения: Основы GraphQL"
lang: ru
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

# Упражнения: Основы GraphQL

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Новое поле

**Задача:** добавить товару `origin: String`.

**Ожидаемый результат:** запрос возвращает страну или `null`.

<details><summary>Подсказка</summary>

Схема и данные.

</details>

<details><summary>Решение</summary>

```js
// in the schema
//   origin: String
// in the data
{ id: '1', name: 'Green tea', price: 4.5, stock: 12, origin: 'Japan' }
```

</details>

## 2. 🟡 Новый запрос

**Задача:** добавить `inStock: [Product!]!`.

**Ожидаемый результат:** только «Green tea».

<details><summary>Подсказка</summary>

Функция в `root`.

</details>

<details><summary>Решение</summary>

```js
// in type Query
//   inStock: [Product!]!
inStock: () => products.filter(p => p.stock > 0),
```

</details>

## 3. 🔴 Клиент с ошибками

**Задача:** написать функцию, бросающую исключение при `errors`.

**Ожидаемый результат:** ошибочный запрос даёт исключение.

<details><summary>Подсказка</summary>

Проверьте тело ответа.

</details>

<details><summary>Решение</summary>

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
