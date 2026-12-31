---
title: "Quiz: 11 · ORM performance"
lang: en
track: django
kind: module
doc: quiz
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · ORM performance

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many queries does a loop over 20 orders with `FETCH_PEERS` make when reading the customer?

- A) 1
- B) 2
- C) 20
- D) 21

<details>
<summary>Answer</summary>


**B.** The orders and all customers at once; 21 is without the mode. → [Basics](basics.en.md)


</details>

## 2. 🟢 Why is a sum computed in the database?

<details>
<summary>Answer</summary>


No rows need to be carried and no objects created. → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `FETCH_RAISE` do?

<details>
<summary>Answer</summary>


Raises an exception instead of a hidden query. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to check whether there is at least one row?

<details>
<summary>Answer</summary>


`exists()`. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `values_list("name", flat=True)` return?

<details>
<summary>Answer</summary>


Names without creating model objects. → [Basics](basics.en.md)


</details>

## 6. 🟡 What is a partial index for new orders good for?

<details>
<summary>Answer</summary>


It is small and already sorted: the database takes the first rows without sorting. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why is a far page with `OFFSET` slow?

<details>
<summary>Answer</summary>


The database reads and discards all previous rows. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Two threads read 1000 and added 100 each through `save()`. The result?

<details>
<summary>Answer</summary>


1100: one change is lost. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 How does `iterator()` differ from `all()`?

<details>
<summary>Answer</summary>


It does not keep objects in the cache of the QuerySet and reads in portions. → [Expert](expert.en.md)


</details>

## 10. 🔴 What is dangerous about calling a payment service inside `atomic`?

<details>
<summary>Answer</summary>


The locks are held while the network answers. → [Expert](expert.en.md)


</details>
