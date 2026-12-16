---
title: "Exercises: security and operations"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
status: draft
updated: 2026-12-16
---

# Exercises: security and operations

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A custom role

Create a role that only reads the `orders` collection.

<details><summary>Hint</summary>

`createRole`.

</details>

<details><summary>Solution</summary>

```javascript
db.createRole({ role: "ordersReader", privileges: [{ resource: { db: "shop", collection: "orders" }, actions: ["find"] }], roles: [] })
```

</details>

## 2. A planned restore

Describe checking backups.

<details><summary>Hint</summary>

Restore into a separate bench.

</details>

<details><summary>Solution</summary>

Restore a copy into a clean environment on a schedule, compare document counts and key selections, record the restore time.

</details>

## 3. Input

Protect a filter from `{$ne: null}`.

<details><summary>Hint</summary>

The type.

</details>

<details><summary>Solution</summary>

```javascript
if (typeof input !== "string") throw new Error("bad input")
```

</details>
