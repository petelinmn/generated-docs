---
title: "Упражнения: cRUD"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
status: draft
updated: 2026-12-16
---

# Упражнения: cRUD

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Теги

Добавьте тег без повторов и удалите другой.

<details><summary>Подсказка</summary>

`$addToSet`, `$pull`.

</details>

<details><summary>Решение</summary>

```javascript
db.users.updateOne({ _id: 1 }, { $addToSet: { tags: "vip" } })
db.users.updateOne({ _id: 1 }, { $pull: { tags: "admin" } })
```

</details>

## 2. Счётчик

Считайте просмотры страницы, создавая документ при первом обращении.

<details><summary>Подсказка</summary>

upsert и `$inc`.

</details>

<details><summary>Решение</summary>

```javascript
db.views.updateOne({ _id: "/home" }, { $inc: { n: 1 } }, { upsert: true })
```

</details>

## 3. Перевод денег

Почему два `updateOne` для перевода не гарантируют «всё или ничего»?

<details><summary>Подсказка</summary>

Атомарность по документу.

</details>

<details><summary>Решение</summary>

Сбой между операциями оставит списание без зачисления. Нужна транзакция или один документ с обоими балансами.

</details>
