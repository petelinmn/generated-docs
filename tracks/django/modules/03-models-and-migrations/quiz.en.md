---
title: "Quiz: 03 · Models and migrations"
lang: en
track: django
kind: module
doc: quiz
slug: 03-models-and-migrations
part: 1
tags: [django, orm, models, migrations, database]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 03 · Models and migrations

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does `makemigrations` do?

- A) changes tables in the database
- B) creates files with operations from model changes
- C) deletes data
- D) starts the server

<details>
<summary>Answer</summary>


**B.** `migrate` changes the database. → [Basics](basics.en.md)


</details>

## 2. 🟢 Which field type for a price?

- A) `FloatField`
- B) `DecimalField`
- C) `CharField`
- D) `IntegerField` with units and cents separated by a dot

<details>
<summary>Answer</summary>


**B.** `float` loses precision. → [Basics](basics.en.md)


</details>

## 3. 🟢 `on_delete=models.PROTECT` when deleting a category with products:

- A) deletes the products
- B) raises `ProtectedError`
- C) writes `NULL`
- D) does nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 `product.price` was changed. When does the value reach the database?

- A) at once
- B) after `product.save()`
- C) after `migrate`
- D) on the next read

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟡 `Customer.objects.create(email="x")` for an `EmailField`:

- A) `ValidationError`
- B) the object is saved
- C) `IntegrityError`
- D) `TypeError`

<details>
<summary>Answer</summary>


**B.** `save` does not run field validation. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What guarantees uniqueness under concurrent requests?

- A) an `if not exists()` check before creating
- B) `full_clean()`
- C) a unique constraint in the database
- D) `choices`

<details>
<summary>Answer</summary>


**C.** The rest is subject to a race. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to get a model inside `RunPython`?

- A) `from shop.models import Category`
- B) `apps.get_model("shop", "Category")`
- C) `Category = schema_editor.model`
- D) through `settings`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Two objects for one row: the first changed `stock` and saved, the second changed `name` and called `save()`. What about `stock`?

<details>
<summary>Answer</summary>


The old value returns: `save()` without `update_fields` writes every column. → [Expert](expert.en.md)


</details>

## 9. 🔴 What does not run on `QuerySet.update()`? (several answers)

- A) an overridden `save()`
- B) `post_save`
- C) `auto_now`
- D) database constraints

<details>
<summary>Answer</summary>


**A, B, C.** Database constraints always apply. → [Expert](expert.en.md)


</details>

## 10. 🔴 Which inheritance creates no table for the base class?

- A) abstract
- B) multi-table
- C) a proxy model, for the parent
- D) any

<details>
<summary>Answer</summary>


**A.** The fields are copied into the children's tables. → [Expert](expert.en.md)


</details>
