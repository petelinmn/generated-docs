---
title: "Упражнения: шардирование"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
status: draft
updated: 2026-12-16
---

# Упражнения: шардирование

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Ключ для заказов

Выберите ключ для заказов, которые читают по покупателю.

<details><summary>Подсказка</summary>

Кардинальность и запросы.

</details>

<details><summary>Решение</summary>

`{ customerId: "hashed" }` или `{ customerId: 1, _id: 1 }` — запросы адресные, вставки разных покупателей расходятся.

</details>

## 2. Проверка

Как убедиться, что запрос адресный?

<details><summary>Подсказка</summary>

explain.

</details>

<details><summary>Решение</summary>

```javascript
db.orders.find({ customerId: 7 }).explain().queryPlanner.winningPlan.stage  // SINGLE_SHARD
```

</details>

## 3. Горячий шард

Ключ `{createdAt:1}`. Что изменить?

<details><summary>Подсказка</summary>

Монотонность.

</details>

<details><summary>Решение</summary>

Составной ключ с распределяющим префиксом, например `{ customerId: 1, createdAt: 1 }`, или hashed.

</details>
