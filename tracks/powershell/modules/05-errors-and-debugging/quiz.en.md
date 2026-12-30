---
title: "Quiz: Errors and debugging"
lang: en
track: powershell
kind: module
doc: quiz
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Errors and debugging

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `catch` catch?

<details><summary>Answer</summary>

Terminating errors.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to make an error terminating?

<details><summary>Answer</summary>

`-ErrorAction Stop`.

</details>

## 3. 🟢 When does `finally` run?

<details><summary>Answer</summary>

Always.

</details>

## 4. 🟢 What did the first case print?

<details><summary>Answer</summary>

The error and "continued".

</details>

## 5. 🟡 The `$LASTEXITCODE` value?

<details><summary>Answer</summary>

3.

</details>

## 6. 🟡 Was there an exception from the external program?

<details><summary>Answer</summary>

No.

</details>

## 7. 🟡 How many errors were collected?

<details><summary>Answer</summary>

2.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: an empty `catch`

<details><summary>Answer</summary>

The failure is hidden.

</details>

## 9. 🔴 Does a module inherit the script preference?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a safe backup

<details><summary>Answer</summary>

Stop, copy, verify, then delete, an exit code.

</details>
