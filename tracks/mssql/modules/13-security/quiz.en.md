---
title: "Quiz: security"
lang: en
track: mssql
kind: module
doc: quiz
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Quiz: security

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a login?

<details><summary>Answer</summary>

A server-level principal. → [Basics](basics.en.md)

</details>

## 2. 🟢 Who should get permissions?

<details><summary>Answer</summary>

Roles. → [Basics](basics.en.md)

</details>

## 3. 🟢 How do you check a user's rights from your session?

<details><summary>Answer</summary>

`EXECUTE AS USER` and `REVERT`. → [Basics](basics.en.md)

</details>

## 4. 🟢 What does error 229 mean?

<details><summary>Answer</summary>

No permission on the object. → [Basics](basics.en.md)

</details>

## 5. 🟡 A role grants `SELECT`, the user has `DENY`. Result?

<details><summary>Answer</summary>

Forbidden. → [Advanced](advanced.en.md)

</details>

## 6. 🟡 Is `DELETE` on the table needed to call a procedure of the same owner?

<details><summary>Answer</summary>

No. → [Advanced](advanced.en.md)

</details>

## 7. 🟡 RLS is on and no context is set. What does `sa` see?

<details><summary>Answer</summary>

Nothing, unless the predicate makes an exception. → [Advanced](advanced.en.md)

</details>

## 8. 🔴 Select what is true of masking

- [ ] A) hides values in results
- [ ] B) encrypts data on disk
- [ ] C) lets values be tested in `WHERE`
- [ ] D) protects against guessing

<details><summary>Answer</summary>

**A, C.** It is neither encryption nor protection against guessing. → [Expert](expert.en.md)

</details>

## 9. 🔴 What does TDE protect against?

<details><summary>Answer</summary>

Reading stolen files and backups. → [Expert](expert.en.md)

</details>

## 10. 🔴 Open question: a multi-tenant application. How do you isolate data?

<details><summary>Key points of a good answer</summary>

Separate databases or schemas versus a shared set with RLS; who sets the context; isolation tests; permissions.

→ [Expert](expert.en.md)

</details>
