---
title: "Quiz: pagination"
lang: en
track: postgresql
kind: recipe
doc: quiz
slug: pagination
part: 2
tags: [pagination,keyset-pagination,indexes]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Quiz: pagination

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 What is the keyset pagination cursor?

- A) The page number
- B) The sort key values of the last row
- C) `OFFSET`
- D) The session PID

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Why `id` in `ORDER BY created_at DESC, id DESC`?

- A) Looks
- B) A total order when `created_at` ties
- C) Speeds up `count`
- D) Not needed

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 `OFFSET 50000 LIMIT 20` reads from the index

- A) 20 rows
- B) 50020 rows
- C) 0
- D) 50000 pages

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 4. 🟡 Inserting a new row at the top during `OFFSET` pagination leads to

- A) A row repeating on the next page
- B) An error
- C) Nothing
- D) A deletion

<details><summary>Answer</summary>

**A.** → [Production](advanced.en.md)

</details>

## 5. 🟡 How do you know there is a next page?

- A) `count(*)` is required
- B) Ask for `limit + 1`
- C) `OFFSET 1`
- D) You cannot

<details><summary>Answer</summary>

**B.** → [Production](advanced.en.md)

</details>

## 6. 🔴 Find the problem: `WHERE a < x OR (a = x AND id < y)`

<details><summary>Answer</summary>

The result is right, but the condition is a filter rather than an index boundary. Use `(a, id) < (x, y)`. → [Scale](expert.en.md)

</details>

## 7. 🔴 What happens to rows whose sort key is `NULL`?

- A) Always first
- B) They drop out of the comparison
- C) An error
- D) They are duplicated

<details><summary>Answer</summary>

**B.** → [Scale](expert.en.md)

</details>
