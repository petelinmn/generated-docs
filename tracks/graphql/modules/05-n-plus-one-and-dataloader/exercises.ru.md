---
title: "Упражнения: N+1 и DataLoader"
lang: ru
track: graphql
kind: module
doc: exercises
slug: 05-n-plus-one-and-dataloader
part: 2
tags: [graphql, n-plus-one, dataloader, batching, performance]
versions: "graphql-js 17, DataLoader 2, Node.js 24"
status: draft
updated: 2026-12-30
---

# Упражнения: N+1 и DataLoader

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Подсчёт

**Задача:** добавить ещё трёх авторов и проверить числа.

**Ожидаемый результат:** с загрузчиком — 1 запрос.

<details><summary>Подсказка</summary>

Изменить `authors` и `reviews`.

</details>

<details><summary>Решение</summary>

```js
const authors = { 1: 'Ann', 2: 'Bob', 3: 'Cid', 4: 'Dee', 5: 'Eve' };
const reviews = [1, 2, 3, 4, 5].map((authorId, i) => ({ text: `review ${i + 1}`, authorId }));
```

</details>

## 2. 🟡 Отсутствующий автор

**Задача:** вернуть `null` для неизвестного id.

**Ожидаемый результат:** порядок сохранён.

<details><summary>Подсказка</summary>

`??`.

</details>

<details><summary>Решение</summary>

```js
authors: async ids => ids.map(id => (authors[id] ? { id, name: authors[id] } : null)),
```

</details>

## 3. 🔴 Тест на число запросов

**Задача:** написать проверку `queries.length === 1`.

**Ожидаемый результат:** тест падает на наивном варианте.

<details><summary>Подсказка</summary>

`node:assert`.

</details>

<details><summary>Решение</summary>

```js
import assert from 'node:assert/strict';

await run('dataloader', (context, id) => context.authorLoader.load(id));
assert.equal(queries.length, 1);
```

</details>
