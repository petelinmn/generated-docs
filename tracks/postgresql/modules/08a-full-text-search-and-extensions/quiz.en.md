---
title: "Quiz: Full-text search and extensions"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 08a-full-text-search-and-extensions
part: 2
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Quiz: Full-text search and extensions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `to_tsvector('english', ...)` do with the word "The"?

<details><summary>Answer</summary>

Drops it as a stop word.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Which function for user input?

- A) `to_tsquery`
- B) `websearch_to_tsquery`
- C) `to_tsvector`
- D) `ts_rank`

<details><summary>Answer</summary>

**B.**

</details>

## 3. 🟢 The match operator?

<details><summary>Answer</summary>

`@@`.

</details>

## 4. 🟢 Why `setweight`?

<details><summary>Answer</summary>

So that matches in different fields weigh differently.

</details>

## 5. 🟡 Will full-text search find `teapto`?

<details><summary>Answer</summary>

No: trigrams are needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct statements

- [ ] A) `pg_trgm` can speed up `ILIKE '%abc%'`.
- [ ] B) `CREATE EXTENSION` applies to the whole cluster.
- [ ] C) The default `%` threshold is 0.3.
- [ ] D) `citext` changes the stored case.

<details><summary>Answer</summary>

**A, C.**

</details>

## 7. 🟡 What does `EXCLUDE USING gist (room WITH =, during WITH &&)` forbid?

<details><summary>Answer</summary>

Two bookings of one room with overlapping time.

</details>

## 8. 🟡 Find the bug: `WHERE to_tsvector(name) @@ ...` with an index on `to_tsvector('english', name)`.

<details><summary>Answer</summary>

The expression does not match the indexed one, so the index is not used.

</details>

## 9. 🔴 What does `websearch_to_tsquery('english','a & (b')` return?

<details><summary>Answer</summary>

`'b'`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Which index orders by trigram distance?

<details><summary>Answer</summary>

GiST with `gist_trgm_ops`.

</details>
