---
title: "Quiz: Files, text and data"
lang: en
track: powershell
kind: module
doc: quiz
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Quiz: Files, text and data

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to read CSV?

<details><summary>Answer</summary>

`Import-Csv`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The type of `Qty` after reading?

<details><summary>Answer</summary>

String.

</details>

## 3. 🟢 `"2" + "1"`?

<details><summary>Answer</summary>

`21`.

</details>

## 4. 🟢 What became of the nested object at `-Depth 2`?

<details><summary>Answer</summary>

Turned into a type name.

</details>

## 5. 🟡 How to get the `id` group?

<details><summary>Answer</summary>

`$Matches.id`.

</details>

## 6. 🟡 How many bytes is "чай" in UTF-8?

<details><summary>Answer</summary>

6.

</details>

## 7. 🟡 What did REST return into `$reply`?

<details><summary>Answer</summary>

An array of two.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: JSON by string gluing

<details><summary>Answer</summary>

No escaping.

</details>

## 9. 🔴 How to read `a[1].txt`?

<details><summary>Answer</summary>

`-LiteralPath`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design uploading a report to an API

<details><summary>Answer</summary>

Types, `-Depth`, header, timeout, retries.

</details>
