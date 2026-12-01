---
title: "Quiz: pagination"
lang: en
track: mssql
kind: recipe
doc: quiz
slug: pagination
part: 2
tags: [mssql,pagination,keyset-pagination,offset-fetch]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: pagination

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Is `ORDER BY` needed for `OFFSET`?

<details><summary>Answer</summary>

Yes. → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 Why `id` in the sort?

<details><summary>Answer</summary>

Unambiguity. → [Minimal solution](basics.en.md)

</details>

## 3. 🟢 What does `FETCH NEXT 3 ROWS ONLY` do?

<details><summary>Answer</summary>

Takes three rows after skipping. → [Minimal solution](basics.en.md)

</details>

## 4. 🟡 Why is page 30000 slower than the first?

<details><summary>Answer</summary>

Skipped rows are read. → [Production](advanced.en.md)

</details>

## 5. 🟡 What does the client pass with keyset?

<details><summary>Answer</summary>

The last row's key. → [Production](advanced.en.md)

</details>

## 6. 🟡 Find the bug: `WHERE created < @c` with repeating `created`.

<details><summary>Answer</summary>

Rows with the same `created` are lost; a second key is needed. → [Production](advanced.en.md)

</details>

## 7. 🟡 Which index?

<details><summary>Answer</summary>

`(created DESC, id DESC)` with the needed columns. → [Production](advanced.en.md)

</details>

## 8. 🔴 What does keyset lose?

<details><summary>Answer</summary>

Jumping to an arbitrary page. → [Scale](expert.en.md)

</details>

## 9. 🔴 How do you avoid `COUNT(*)`?

<details><summary>Answer</summary>

Ask for one extra row. → [Scale](expert.en.md)

</details>

## 10. 🔴 Open question: a user picks any of five sorts over a 100-million-row table.

<details><summary>Key points of a good answer</summary>

Restrict combinations and filters, index the popular ones, keyset, a search engine for the rest.

→ [Scale](expert.en.md)

</details>
