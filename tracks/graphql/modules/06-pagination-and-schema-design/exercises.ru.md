---
title: "Упражнения: Пагинация и дизайн схемы"
lang: ru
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

# Упражнения: Пагинация и дизайн схемы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Предел

**Задача:** отклонить `first` вне 1–100.

**Ожидаемый результат:** ошибка на 1000.

<details><summary>Подсказка</summary>

`GraphQLError`.

</details>

<details><summary>Решение</summary>

```js
if (first < 1 || first > 100) throw new GraphQLError('first must be between 1 and 100');
```

</details>

## 2. 🟡 nodes

**Задача:** добавить к connection поле `nodes`.

**Ожидаемый результат:** список без `edges`.

<details><summary>Подсказка</summary>

То же, что `page`.

</details>

<details><summary>Решение</summary>

```js
// type ProductConnection { nodes: [Product!]! ... }
return { nodes: page, edges: /* as before */ [], pageInfo };
```

</details>

## 3. 🔴 По имени

**Задача:** листать по `(name, id)`.

**Ожидаемый результат:** одинаковые имена не теряются.

<details><summary>Подсказка</summary>

Курсор — JSON из двух значений.

</details>

<details><summary>Решение</summary>

```js
const encode = p => Buffer.from(JSON.stringify([p.name, p.id])).toString('base64');
const after = (p, [name, id]) => p.name > name || (p.name === name && p.id > id);
// sort by name, then id; filter with `after`; take first + 1
```

</details>
