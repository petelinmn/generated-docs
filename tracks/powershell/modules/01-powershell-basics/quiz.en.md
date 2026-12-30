---
title: "Quiz: PowerShell basics"
lang: en
track: powershell
kind: module
doc: quiz
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: PowerShell basics

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How are cmdlets named?

<details><summary>Answer</summary>

Verb-Noun.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is `ls`?

<details><summary>Answer</summary>

An alias of `Get-ChildItem`.

</details>

## 3. 🟢 Where are environment variables?

<details><summary>Answer</summary>

The `Env:` drive.

</details>

## 4. 🟢 How to see command examples?

<details><summary>Answer</summary>

`Get-Help … -Examples`.

</details>

## 5. 🟡 What does `$PSVersionTable.PSEdition` give in 7?

<details><summary>Answer</summary>

`Core`.

</details>

## 6. 🟡 How did `Set-Content` differ in 5.1?

<details><summary>Answer</summary>

It wrote ANSI.

</details>

## 7. 🟡 Does 5.1 have `??`?

<details><summary>Answer</summary>

No.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a CI script without `-NoProfile`

<details><summary>Answer</summary>

It depends on the machine profile.

</details>

## 9. 🔴 What runs with a function and a cmdlet of one name?

<details><summary>Answer</summary>

The function.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to make a script portable between 5.1 and 7?

<details><summary>Answer</summary>

Explicit encoding, no new operators, test in both.

</details>
