---
title: "Quiz: 04 · The session"
lang: en
track: sqlalchemy
kind: module
doc: quiz
slug: 04-session
part: 1
tags: [sqlalchemy, session, unit-of-work, identity-map, transactions]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Quiz: 04 · The session

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 An object after `add` but before `flush`:

- A) transient
- B) pending
- C) persistent
- D) detached

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 Do other connections see a `flush`?

<details>
<summary>Answer</summary>


No, not until `commit`. → [Basics](basics.en.md)


</details>

## 3. 🟢 `get` twice with one key in one session:

<details>
<summary>Answer</summary>


One object, the second time with no query. → [Basics](basics.en.md)


</details>

## 4. 🟢 What is needed after an `IntegrityError` at `flush`?

<details>
<summary>Answer</summary>


`rollback`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Why did reading an attribute after `commit` cause a `SELECT`?

<details>
<summary>Answer</summary>


The attributes are marked expired. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `merge` return?

<details>
<summary>Answer</summary>


An object of this session, not the passed one. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Why `begin_nested`?

<details>
<summary>Answer</summary>


To roll back a part of a transaction. → [Advanced](advanced.en.md)


</details>

## 8. 🟡 Why `DetachedInstanceError` after the session is closed?

<details>
<summary>Answer</summary>


The attribute is expired and there is nowhere to load it from. → [Advanced](advanced.en.md)


</details>

## 9. 🔴 What does `version_id_col` do?

<details>
<summary>Answer</summary>


Adds a version check to `UPDATE` and `DELETE`. → [Expert](expert.en.md)


</details>

## 10. 🔴 Does `delete()` with a condition run ORM cascades?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
