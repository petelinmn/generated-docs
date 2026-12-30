---
title: "Упражнения: Схема и типы"
lang: ru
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

# Упражнения: Схема и типы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Третий тип

**Задача:** добавить `Teapot implements Item` с `volumeMl`.

**Ожидаемый результат:** виден в `items`.

<details><summary>Подсказка</summary>

`__typename` в данных.

</details>

<details><summary>Решение</summary>

```js
// schema: type Teapot implements Item { id: ID! name: String! volumeMl: Int! }
// data:
{ __typename: 'Teapot', id: '3', name: 'Kyusu', volumeMl: 300 }
```

</details>

## 2. 🟡 Локализовать ошибку

**Задача:** сделать так, чтобы отказ `broken` не обнулял `partly`.

**Ожидаемый результат:** `partly` на месте.

<details><summary>Подсказка</summary>

Уберите один `!`.

</details>

<details><summary>Решение</summary>

```graphql
type Query {
  broken: [String!]
  partly: [String]!
}
```

</details>

## 3. 🔴 Результат поиска

**Задача:** добавить `Cup` и `Tea` общий фрагмент.

**Ожидаемый результат:** запрос без повторов.

<details><summary>Подсказка</summary>

Фрагмент на интерфейсе `Item`.

</details>

<details><summary>Решение</summary>

```graphql
{
  search(text: "cha") {
    ... on Item { id name }
  }
}
```

</details>
