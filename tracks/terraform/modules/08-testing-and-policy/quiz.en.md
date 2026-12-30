---
title: "Quiz: Testing and policy"
lang: en
track: terraform
kind: module
doc: quiz
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Testing and policy

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `fmt -check` check?

<details><summary>Answer</summary>

Formatting.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does `validate` contact the cloud?

<details><summary>Answer</summary>

No.

</details>

## 3. 🟢 Where to write tests?

<details><summary>Answer</summary>

`*.tftest.hcl`.

</details>

## 4. 🟢 What is `assert`?

<details><summary>Answer</summary>

A run assertion.

</details>

## 5. 🟡 Why did the second run pass?

<details><summary>Answer</summary>

A condition failure was expected.

</details>

## 6. 🟡 Exit code of `fmt -check` in the example?

<details><summary>Answer</summary>

3.

</details>

## 7. 🟡 Why a `precondition`?

<details><summary>Answer</summary>

To stop a wrong plan.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: the message "Invalid"

<details><summary>Answer</summary>

It does not say what to fix.

</details>

## 9. 🔴 How to forbid database deletion for all teams?

<details><summary>Answer</summary>

A policy over the plan JSON.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design checks for a shared module

<details><summary>Answer</summary>

fmt, validate, validation, plan and apply tests in a sandbox, a scanner.

</details>
