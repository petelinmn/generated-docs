---
title: "Quiz: Terraform in CI/CD"
lang: en
track: terraform
kind: module
doc: quiz
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Terraform in CI/CD

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `-out` save?

<details><summary>Answer</summary>

The plan.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The code with changes?

<details><summary>Answer</summary>

2.

</details>

## 3. 🟢 What does OIDC give?

<details><summary>Answer</summary>

Temporary credentials.

</details>

## 4. 🟢 What happens on a pull request?

<details><summary>Answer</summary>

A plan and checks.

</details>

## 5. 🟡 Why was the old plan rejected?

<details><summary>Answer</summary>

State changed.

</details>

## 6. 🟡 What to do then?

<details><summary>Answer</summary>

Build a new one and review it.

</details>

## 7. 🟡 Does planning need write rights?

<details><summary>Answer</summary>

Usually not.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: an admin key in `pull_request_target`

<details><summary>Answer</summary>

Foreign code gets the secret.

</details>

## 9. 🔴 Why is a plan file secret?

<details><summary>Answer</summary>

It holds values.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Design a pipeline

<details><summary>Answer</summary>

Checks, a plan artifact, approval, apply, drift, OIDC.

</details>
