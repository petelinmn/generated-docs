---
title: "Quiz: Pipeline and objects"
lang: en
track: powershell
kind: module
doc: quiz
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Pipeline and objects

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What flows in the pipeline?

<details><summary>Answer</summary>

Objects.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to pick orders?

<details><summary>Answer</summary>

`Where-Object`.

</details>

## 3. 🟢 How to add a total column?

<details><summary>Answer</summary>

A calculated property.

</details>

## 4. 🟢 What does `Group-Object` return?

<details><summary>Answer</summary>

Groups with `Count` and `Group`.

</details>

## 5. 🟡 How many Sencha items in the example?

<details><summary>Answer</summary>

7.

</details>

## 6. 🟡 What did `Format-Table` pass on?

<details><summary>Answer</summary>

Formatting objects.

</details>

## 7. 🟡 In what order do produce/consume lines come?

<details><summary>Answer</summary>

Alternating.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `Format-List | Where-Object Name -eq x`

<details><summary>Answer</summary>

Properties are lost.

</details>

## 9. 🔴 Why did the direct `Invoke-RestMethod` pipeline give 1?

<details><summary>Answer</summary>

The array is passed whole.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to speed up a pipeline over a big folder?

<details><summary>Answer</summary>

Source filter, fewer stages, `foreach`.

</details>
