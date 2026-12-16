---
title: "Упражнения: безопасность и эксплуатация"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 14-security-and-operations
part: 3
tags: [mongodb, authentication, rbac, encryption, backup]
status: draft
updated: 2026-12-16
---

# Упражнения: безопасность и эксплуатация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Своя роль

Создайте роль только на чтение коллекции `orders`.

<details><summary>Подсказка</summary>

`createRole`.

</details>

<details><summary>Решение</summary>

```javascript
db.createRole({ role: "ordersReader", privileges: [{ resource: { db: "shop", collection: "orders" }, actions: ["find"] }], roles: [] })
```

</details>

## 2. Плановое восстановление

Опишите проверку бэкапов.

<details><summary>Подсказка</summary>

Восстановить в отдельный стенд.

</details>

<details><summary>Решение</summary>

По расписанию восстанавливать копию в чистое окружение, сверять количество документов и ключевые выборки, фиксировать время восстановления.

</details>

## 3. Ввод

Защитите фильтр от `{$ne: null}`.

<details><summary>Подсказка</summary>

Тип.

</details>

<details><summary>Решение</summary>

```javascript
if (typeof input !== "string") throw new Error("bad input")
```

</details>
