---
title: "Quiz: 05 · Relationships"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 05-relationships
part: 1
tags: [sqlalchemy, orm, relationship, many-to-many, cascade]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 05 · Relationships

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is the foreign key in "order — lines"?

<details>
<summary>Answer</summary>


In the lines table. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `back_populates` do?

<details>
<summary>Answer</summary>


Updates the other side in memory. → [Basics](basics.en.md)


</details>

## 3. 🟢 A line removed from `order.lines` with `delete-orphan`:

- A) stays with `order_id = NULL`
- B) is deleted
- C) the whole order is deleted
- D) nothing

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Are products deleted with the order in the example?

<details>
<summary>Answer</summary>


No: there is no cascade from a line to a product. → [Basics](basics.en.md)


</details>

## 5. 🟢 What does `secondary` set?

<details>
<summary>Answer</summary>


The junction table. → [Basics](basics.en.md)


</details>

## 6. 🟡 A delivery start date is needed. How to shape the link?

<details>
<summary>Answer</summary>


As a separate class. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `ondelete="CASCADE"` with `passive_deletes` give?

<details>
<summary>Answer</summary>


The database deletes child rows, the collection is not loaded. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `remote_side`?

<details>
<summary>Answer</summary>


To set the direction of a self-referencing relationship. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 Is `delete-orphan` part of `all`?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 `line.order_id` was assigned. Does `line.order` change at once?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
