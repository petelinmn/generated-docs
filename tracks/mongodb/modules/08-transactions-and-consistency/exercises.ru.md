---
title: "Упражнения: транзакции и согласованность"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
status: draft
updated: 2026-12-16
---

# Упражнения: транзакции и согласованность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Проверка остатка

Переведите 200, только если хватает денег.

<details><summary>Подсказка</summary>

Условие в фильтре и проверка результата.

</details>

<details><summary>Решение</summary>

```javascript
const r = accounts.updateOne({ _id: "a", balance: { $gte: 200 } }, { $inc: { balance: -200 } });
if (r.modifiedCount !== 1) { session.abortTransaction(); }
```

</details>

## 2. Один документ

Как избежать транзакции для перевода внутри одного клиента?

<details><summary>Подсказка</summary>

Модель.

</details>

<details><summary>Решение</summary>

Хранить оба счёта в документе клиента: `{ $inc: { "main": -30, "savings": 30 } }` атомарно.

</details>

## 3. Надёжная запись

Какие параметры выставить для платежа?

<details><summary>Подсказка</summary>

Подтверждение и журнал.

</details>

<details><summary>Решение</summary>

`writeConcern: { w: "majority", j: true }` плюс идемпотентный ключ (уникальный индекс).

</details>
