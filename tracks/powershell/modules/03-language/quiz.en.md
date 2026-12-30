---
title: "Quiz: The language"
lang: en
track: powershell
kind: module
doc: quiz
slug: 03-language
part: 1
tags: [powershell, variables, types, collections, strings, operators]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: The language

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `'Item: $name'` print?

<details><summary>Answer</summary>

Literally `Item: $name`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 `1 + '5'`?

<details><summary>Answer</summary>

6.

</details>

## 3. 🟢 The type of `@()`?

<details><summary>Answer</summary>

`Object[]`.

</details>

## 4. 🟢 `'abc' -ceq 'ABC'`?

<details><summary>Answer</summary>

`False`.

</details>

## 5. 🟡 `(1,2,3,4) -gt 2`?

<details><summary>Answer</summary>

3 and 4.

</details>

## 6. 🟡 What did a one-item pipeline return?

<details><summary>Answer</summary>

A string.

</details>

## 7. 🟡 What does `switch -Wildcard` do with two matches?

<details><summary>Answer</summary>

Runs both.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `if ($a > 5)`

<details><summary>Answer</summary>

Redirection.

</details>

## 9. 🔴 `if ('False')`?

<details><summary>Answer</summary>

True.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why is a sum of fractions not 0.3?

<details><summary>Answer</summary>

`double`.

</details>
