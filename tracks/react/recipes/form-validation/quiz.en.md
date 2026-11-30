---
title: "Quiz: form validation"
lang: en
track: react
kind: recipe
doc: quiz
slug: form-validation
part: 2
tags: [forms,validation,zod,accessibility,react]
versions: "React 19.3, Zod 4.6"
status: verified
updated: 2026-11-30
---

# Quiz: form validation

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [production](advanced.en.md) · 🔴 [scale](expert.en.md).

## 1. 🟢 What does `safeParse` do with bad data?

- A) Throws
- B) Returns `success: false`
- C) Fixes the data
- D) Returns nothing

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 2. 🟢 What does `z.coerce.number()` turn `''` into?

- A) `NaN`
- B) `0`
- C) `undefined`
- D) `null`

<details><summary>Answer</summary>

**B.** → [Minimal solution](basics.en.md)

</details>

## 3. 🟡 Where is validation mandatory?

<details><summary>Answer</summary>

On the server. → [Production](advanced.en.md)

</details>

## 4. 🔴 Is an async email uniqueness check in the form enough?

<details><summary>Answer</summary>

No: the database must enforce uniqueness. → [Scale](expert.en.md)

</details>
