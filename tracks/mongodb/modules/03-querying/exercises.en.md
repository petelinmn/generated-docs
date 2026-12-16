---
title: "Exercises: querying"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
status: draft
updated: 2026-12-16
---

# Exercises: querying

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A filter

Find Ada orders above 50.

<details><summary>Hint</summary>

Two fields.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.find({ customer: "Ada", total: { $gt: 50 } })
```

</details>

## 2. Many lines

Find orders with two or more lines.

<details><summary>Hint</summary>

`items.1`.

</details>

<details><summary>Solution</summary>

```javascript
db.orders.find({ "items.1": { $exists: true } })
```

</details>

## 3. Protection

A login takes `{user, password}` from JSON. What is wrong and how to fix it?

<details><summary>Hint</summary>

The value type.

</details>

<details><summary>Solution</summary>

```javascript
if (typeof password !== "string") throw new Error("bad input");
```

An object `{$ne: null}` instead of a string would match any password; check types at the input (and never store passwords in clear).

</details>
