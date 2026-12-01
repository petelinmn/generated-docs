---
title: "Quiz: upsert"
lang: en
track: mssql
kind: recipe
doc: quiz
slug: upsert
part: 2
tags: [mssql,upsert,merge,race-condition,updlock]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: upsert

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is an upsert?

<details><summary>Answer</summary>

Update or insert. → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 What is error 2627?

<details><summary>Answer</summary>

A unique key violation. → [Minimal solution](basics.en.md)

</details>

## 3. 🟢 What does the second call do under `SERIALIZABLE`?

<details><summary>Answer</summary>

It waits. → [Minimal solution](basics.en.md)

</details>

## 4. 🟡 Which hint does `MERGE` need?

<details><summary>Answer</summary>

`HOLDLOCK`. → [Production](advanced.en.md)

</details>

## 5. 🟡 What is in `$action`?

<details><summary>Answer</summary>

`INSERT`, `UPDATE` or `DELETE`. → [Production](advanced.en.md)

</details>

## 6. 🟡 Find the bug: the `MERGE` source holds one key twice.

<details><summary>Answer</summary>

A key violation or merge error; aggregate. → [Production](advanced.en.md)

</details>

## 7. 🟡 What do you do after 1205?

<details><summary>Answer</summary>

Retry. → [Production](advanced.en.md)

</details>

## 8. 🔴 What is a hot row?

<details><summary>Answer</summary>

A key under constant contention. → [Scale](expert.en.md)

</details>

## 9. 🔴 Why is `NOT MATCHED BY SOURCE` risky?

<details><summary>Answer</summary>

It may change the whole table. → [Scale](expert.en.md)

</details>

## 10. 🔴 Open question: a view counter with thousands of updates per second on one page.

<details><summary>Key points of a good answer</summary>

Accumulate and write in batches, shard the row, store events, accept approximation.

→ [Scale](expert.en.md)

</details>
