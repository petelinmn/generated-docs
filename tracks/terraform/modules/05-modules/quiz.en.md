---
title: "Quiz: Modules"
lang: en
track: terraform
kind: module
doc: quiz
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Modules

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is a module?

<details><summary>Answer</summary>

A folder with `.tf`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 How to pass a parameter?

<details><summary>Answer</summary>

As an argument of the `module` block.

</details>

## 3. 🟢 How to read a result?

<details><summary>Answer</summary>

`module.name.output`.

</details>

## 4. 🟢 Which command after adding a module?

<details><summary>Answer</summary>

`init`.

</details>

## 5. 🟡 How many resources did two calls give?

<details><summary>Answer</summary>

Four.

</details>

## 6. 🟡 Where does `retention_days = 4` come from?

<details><summary>Answer</summary>

The default.

</details>

## 7. 🟡 What does `~> 5.0` mean?

<details><summary>Answer</summary>

Any 5.x.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a git source without `ref`

<details><summary>Answer</summary>

The version is unpinned.

</details>

## 9. 🔴 Does the lock file pin module versions?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to rename a resource in a shared module?

<details><summary>Answer</summary>

`moved` and a new version.

</details>
