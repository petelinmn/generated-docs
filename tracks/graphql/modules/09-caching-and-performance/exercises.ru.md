---
title: "Упражнения: Кеширование и производительность"
lang: ru
track: graphql
kind: module
doc: exercises
slug: 09-caching-and-performance
part: 3
tags: [graphql, caching, persisted-queries, performance, http-cache]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Упражнения: Кеширование и производительность

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Ограничить кеш

**Задача:** держать не больше 100 документов.

**Ожидаемый результат:** старые вытесняются.

<details><summary>Подсказка</summary>

`Map` хранит порядок вставки.

</details>

<details><summary>Решение</summary>

```js
if (documents.size >= 100) documents.delete(documents.keys().next().value);
documents.set(hash, document);
```

</details>

## 2. 🟡 Только свои

**Задача:** отклонять незарегистрированные запросы.

**Ожидаемый результат:** текст от клиента не принимается.

<details><summary>Подсказка</summary>

Заполнить `Map` заранее.

</details>

<details><summary>Решение</summary>

```js
async function handleTrusted({ hash }) {
  const document = documents.get(hash);
  if (!document) return { error: 'unknown query' };
  return execute({ schema, document, rootValue });
}
```

</details>

## 3. 🔴 Счётчик попаданий

**Задача:** считать долю запросов без разбора.

**Ожидаемый результат:** в примере с тремя обращениями — 1 из 3.

<details><summary>Подсказка</summary>

Счётчик в ветке `documents.get`.

</details>

<details><summary>Решение</summary>

```js
let hits = 0;
let total = 0;
// inside handle():
total++;
if (documents.has(hash)) hits++;
```

</details>
