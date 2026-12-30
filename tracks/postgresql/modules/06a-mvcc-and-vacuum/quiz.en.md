---
title: "Quiz: MVCC and VACUUM"
lang: en
track: postgresql
kind: module
doc: quiz
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# Quiz: MVCC and VACUUM

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does an `UPDATE` of one row do?

- A) rewrites it in place
- B) creates a new version
- C) evicts the table from cache
- D) blocks all readers

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a non-zero `xmax` mean?

<details><summary>Answer</summary>

The transaction with that number deleted, updated or locked the version.

</details>

## 3. 🟢 Why did the size not shrink after `VACUUM`?

<details><summary>Answer</summary>

The space is marked free inside the file and will be reused.

</details>

## 4. 🟢 How is `VACUUM FULL` different?

<details><summary>Answer</summary>

It rewrites the table and holds an exclusive lock.

</details>

## 5. 🟡 What does `VACUUM VERBOSE` show while an old snapshot is open?

<details><summary>Answer</summary>

`dead but not yet removable` — someone may still see the versions.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Select all correct: what prevents HOT?

- [ ] A) changing an indexed column
- [ ] B) no room on the page
- [ ] C) having a primary key
- [ ] D) `fillfactor` below 100

<details><summary>Answer</summary>

**A, B.**

</details>

## 7. 🟡 A 10 million row table. When does autovacuum fire by default?

<details><summary>Answer</summary>

After about 2,000,050 dead rows.

</details>

## 8. 🟡 What holds the horizon besides transactions?

<details><summary>Key points of a good answer</summary>

- replication slots;
- prepared transactions;
- `hot_standby_feedback`.

</details>

## 9. 🔴 What is `lp_flags = 2` for?

<details><summary>Answer</summary>

A redirect: the index points to the old slot, and it points to the live version.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What happens when transaction numbers run out?

<details><summary>Answer</summary>

The server stops assigning new numbers until freezing frees the reserve.

</details>
