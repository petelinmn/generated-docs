---
title: "Quiz: Infrastructure as code"
lang: en
track: terraform
kind: module
doc: quiz
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Infrastructure as code

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a Terraform configuration describe?

<details><summary>Answer</summary>

The wanted state.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `plan` do?

<details><summary>Answer</summary>

Shows future changes.

</details>

## 3. 🟢 What is a provider?

<details><summary>Answer</summary>

A plugin for a platform.

</details>

## 4. 🟢 What does `+` mean?

<details><summary>Answer</summary>

Creation.

</details>

## 5. 🟡 A repeated `apply` without changes?

<details><summary>Answer</summary>

Does nothing.

</details>

## 6. 🟡 A file was edited by hand. What will the plan offer?

<details><summary>Answer</summary>

To restore the described content.

</details>

## 7. 🟡 What to commit: the lock file or state?

<details><summary>Answer</summary>

The lock file.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The `-detailed-exitcode` code with changes?

<details><summary>Answer</summary>

2.

</details>

## 9. 🔴 `apply` failed midway. What is in state?

<details><summary>Answer</summary>

The resources already created.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 How to move a hand-made server to IaC?

<details><summary>Answer</summary>

Describe, import, reach an empty plan.

</details>
