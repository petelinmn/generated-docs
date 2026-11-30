---
title: "Quiz: psql"
lang: en
track: postgresql
kind: library
doc: quiz
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# Quiz: psql

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Describe table `t`?

- A) `\d t`
- B) `describe t`
- C) `\q t`
- D) `show t`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Expanded output is turned on by

- A) `\x`
- B) `\v`
- C) `\h`
- D) `-A`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 3. 🟡 A script with an error, no `ON_ERROR_STOP`. Exit code of `psql -f`?

- A) 0
- B) 1
- C) 3
- D) 2

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 4. 🟡 Safe string substitution

- A) `:v`
- B) `:'v'`
- C) `':v'`
- D) `$v`

<details><summary>Answer</summary>

**B.** C gives the literal text. → [Advanced](advanced.en.md)

</details>

## 5. 🟡 `\copy` reads the file

- A) On the server
- B) On the client
- C) From the database
- D) From a replica

<details><summary>Answer</summary>

**B.** → [Advanced](advanced.en.md)

</details>

## 6. 🔴 What does `\gexec` do?

- A) Runs result values as commands
- B) Exports CSV
- C) Quits
- D) Edits the query

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>
