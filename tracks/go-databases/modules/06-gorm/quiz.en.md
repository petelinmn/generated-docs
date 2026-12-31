---
title: "Quiz: 06 · GORM"
lang: en
track: go-databases
kind: module
doc: quiz
slug: 06-gorm
part: 2
tags: [golang, gorm, orm, hooks, n-plus-one]
versions: "Go 1.27, GORM 1.31, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · GORM

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What is the table of the `Product` type called?

<details>
<summary>Answer</summary>


`products`. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `First` return with no rows?

<details>
<summary>Answer</summary>


`ErrRecordNotFound`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `Updates(Product{Stock: 0})`:

- A) writes 0
- B) skips the field
- C) returns an error
- D) deletes the row

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 What does `DryRun` do?

<details>
<summary>Answer</summary>


Builds SQL without executing. → [Basics](basics.en.md)


</details>

## 5. 🟡 How many queries does `Preload` of one association make?

<details>
<summary>Answer</summary>


Two. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What to use inside `db.Transaction`?

<details>
<summary>Answer</summary>


`tx`. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 How to get `FOR UPDATE`?

<details>
<summary>Answer</summary>


`clause.Locking`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Does `UpdateColumn` call the `BeforeSave` hook?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 9. 🔴 Is a unique name freed after a soft delete?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does `Raw` filter deleted rows?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
