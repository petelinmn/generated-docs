---
title: "Quiz: 04 · QuerySets and queries"
lang: en
track: django
kind: module
doc: quiz
slug: 04-querysets
part: 1
tags: [django, orm, queryset, n-plus-one, sql]
versions: "Django 6.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 04 · QuerySets and queries

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many queries does `qs = Product.objects.filter(stock=0)` run?

<details>
<summary>Answer</summary>


None: a `QuerySet` is lazy. → [Basics](basics.en.md)


</details>

## 2. 🟢 How to write "price below 500"?

- A) `price<500`
- B) `price__lt=500`
- C) `price_lt=500`
- D) `lt(price, 500)`

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 `get` found two rows:

<details>
<summary>Answer</summary>


`MultipleObjectsReturned`. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to express "or"?

<details>
<summary>Answer</summary>


`Q(a) | Q(b)`. → [Basics](basics.en.md)


</details>

## 5. 🟡 What to choose for `product.category` in a loop?

- A) `prefetch_related`
- B) `select_related`
- C) `only`
- D) `distinct`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 Does `bulk_create` call `save()`?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What happens to changes inside `atomic` on an exception?

<details>
<summary>Answer</summary>


They are rolled back. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 `if queryset:` on an unevaluated set:

<details>
<summary>Answer</summary>


Loads all matching rows. → [Expert](expert.en.md)


</details>

## 9. 🔴 `filter(products__price__lt=500, products__stock=0)` and two separate `filter` calls:

<details>
<summary>Answer</summary>


In the first case both conditions apply to one product, in the second they may apply to different ones. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is a category repeated in the result?

<details>
<summary>Answer</summary>


A join over a reverse relation gives a row for every match. → [Expert](expert.en.md)


</details>
