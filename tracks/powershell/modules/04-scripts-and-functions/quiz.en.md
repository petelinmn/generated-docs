---
title: "Quiz: Scripts and functions"
lang: en
track: powershell
kind: module
doc: quiz
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Scripts and functions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are parameters declared?

<details><summary>Answer</summary>

In `param`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `ValidateRange` check?

<details><summary>Answer</summary>

A range.

</details>

## 3. 🟢 How to enable verbose output?

<details><summary>Answer</summary>

`-Verbose`.

</details>

## 4. 🟢 Where did `Qty` and `Price` come from?

<details><summary>Answer</summary>

From pipeline object properties.

</details>

## 5. 🟡 What did `Get-Leak` return?

<details><summary>Answer</summary>

`result` and `0`.

</details>

## 6. 🟡 The value of `$count` after `Set-Count`?

<details><summary>Answer</summary>

1.

</details>

## 7. 🟡 How to suppress unwanted output?

<details><summary>Answer</summary>

`$null =`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: no `process` in a pipeline function

<details><summary>Answer</summary>

Only the last object.

</details>

## 9. 🔴 Is a default checked by an attribute?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a report removal function

<details><summary>Answer</summary>

`SupportsShouldProcess`, validation, pipeline, object output.

</details>
