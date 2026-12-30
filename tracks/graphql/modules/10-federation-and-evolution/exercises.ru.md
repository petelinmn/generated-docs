---
title: "Упражнения: Федерация и развитие"
lang: ru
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

# Упражнения: Федерация и развитие

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверка для CI

**Задача:** завершать процесс кодом 1 при ломающих изменениях.

**Ожидаемый результат:** код 1 на примере.

<details><summary>Подсказка</summary>

`process.exitCode`.

</details>

<details><summary>Решение</summary>

```js
if (findBreakingChanges(before, after).length) process.exitCode = 1;
```

</details>

## 2. 🟡 Безопасная версия

**Задача:** изменить новую схему так, чтобы ломающих изменений не было.

**Ожидаемый результат:** пустой список BREAKING.

<details><summary>Подсказка</summary>

`price` и `locale`.

</details>

<details><summary>Решение</summary>

```graphql
type Product { id: ID! title: String! name: String! @deprecated(reason: "Use title") price: Float! }
type Query { product(id: ID!, locale: String): Product status: Status }
```

</details>

## 3. 🔴 Список устаревших

**Задача:** вывести устаревшие поля схемы.

**Ожидаемый результат:** `Product.name`.

<details><summary>Подсказка</summary>

`deprecationReason`.

</details>

<details><summary>Решение</summary>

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
