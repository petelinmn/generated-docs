---
title: "Quiz: Data lake and lakehouse"
lang: en
track: data-engineering
kind: module
doc: quiz
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Quiz: Data lake and lakehouse

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a table format add?

- A) compression
- B) a log and transactions over files
- C) a new SQL
- D) a server

<details><summary>Answer</summary>

**B.**
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Can Parquet be changed in place?

<details><summary>Answer</summary>

No.

</details>

## 3. 🟢 What is time travel?

<details><summary>Answer</summary>

Reading a past version.

</details>

## 4. 🟢 Why compaction?

<details><summary>Answer</summary>

To merge small files.

</details>

## 5. 🟡 After compaction 1 current file, 5 on disk. Why?

<details><summary>Answer</summary>

Old ones serve past versions.

</details>

## 6. 🟡 What happens with an extra column?

<details><summary>Answer</summary>

A schema error.

</details>

## 7. 🟡 What does `MERGE` do?

<details><summary>Answer</summary>

An upsert by a condition.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: reading all `*.parquet` from a table directory

<details><summary>Answer</summary>

Obsolete files get in.

</details>

## 9. 🔴 How do two writers not spoil a table?

<details><summary>Answer</summary>

Atomic creation of the next version and a retry on conflict.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A user's data must be deleted. Steps?

<details><summary>Key points of a good answer</summary>

- `DELETE` in all tables;
- `vacuum` after retention;
- the raw layer and copies;
- a record of completion.

</details>
