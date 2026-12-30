---
title: "Quiz: Modules and testing"
lang: en
track: powershell
kind: module
doc: quiz
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Quiz: Modules and testing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 The module file extension?

<details><summary>Answer</summary>

`.psm1`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does a manifest declare?

<details><summary>Answer</summary>

Version and exports.

</details>

## 3. 🟢 How to run tests?

<details><summary>Answer</summary>

`Invoke-Pester`.

</details>

## 4. 🟢 Where to load a module in a test?

<details><summary>Answer</summary>

In `BeforeAll`.

</details>

## 5. 🟡 How many tests did `-ForEach` give?

<details><summary>Answer</summary>

Two.

</details>

## 6. 🟡 What did the analyzer find on line 1?

<details><summary>Answer</summary>

A plain-text password.

</details>

## 7. 🟡 Why did tests fail with `0.9`?

<details><summary>Answer</summary>

`double` instead of `decimal`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a test without `Should`

<details><summary>Answer</summary>

Asserts nothing.

</details>

## 9. 🔴 Which Pester ships with Windows?

<details><summary>Answer</summary>

The old 3.4.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a module pipeline

<details><summary>Answer</summary>

Analyzer, tests, version, publishing.

</details>
