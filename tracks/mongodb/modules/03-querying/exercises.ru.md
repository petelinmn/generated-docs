---
title: "Упражнения: запросы"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
status: draft
updated: 2026-12-16
---

# Упражнения: запросы

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Фильтр

Найдите заказы Ada дороже 50.

<details><summary>Подсказка</summary>

Два поля.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.find({ customer: "Ada", total: { $gt: 50 } })
```

</details>

## 2. Много позиций

Найдите заказы с двумя и более позициями.

<details><summary>Подсказка</summary>

`items.1`.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.find({ "items.1": { $exists: true } })
```

</details>

## 3. Защита

Логин принимает `{user, password}` из JSON. Что не так и как исправить?

<details><summary>Подсказка</summary>

Тип значения.

</details>

<details><summary>Решение</summary>

```javascript
if (typeof password !== "string") throw new Error("bad input");
```

Объект `{$ne: null}` вместо строки совпал бы с любым паролем; проверяйте типы на входе (и никогда не храните пароли открыто).

</details>
