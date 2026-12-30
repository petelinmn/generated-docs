---
title: "Quiz: Variables and expressions"
lang: en
track: terraform
kind: module
doc: quiz
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Variables and expressions

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 How to set a value on the command line?

<details><summary>Answer</summary>

`-var`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is an output?

<details><summary>Answer</summary>

An exposed value.

</details>

## 3. 🟢 The address of a `for_each` instance?

<details><summary>Answer</summary>

`name["key"]`.

</details>

## 4. 🟢 What is a `local` for?

<details><summary>Answer</summary>

To remove repetition.

</details>

## 5. 🟡 The middle element was removed from a `count` list. What happens?

<details><summary>Answer</summary>

One changes, the last is destroyed.

</details>

## 6. 🟡 And with `for_each`?

<details><summary>Answer</summary>

Only it is destroyed.

</details>

## 7. 🟡 Which wins: `terraform.tfvars` or `-var`?

<details><summary>Answer</summary>

`-var`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: a password in `default`

<details><summary>Answer</summary>

A secret in git.

</details>

## 9. 🔴 Is a `sensitive` value in state?

<details><summary>Answer</summary>

Yes, in plain text.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to move from `count` to `for_each` without recreation?

<details><summary>Answer</summary>

`moved` blocks.

</details>
