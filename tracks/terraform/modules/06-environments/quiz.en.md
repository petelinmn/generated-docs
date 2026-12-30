---
title: "Quiz: Environments"
lang: en
track: terraform
kind: module
doc: quiz
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Environments

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What do workspaces separate?

<details><summary>Answer</summary>

State.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 The creation command?

<details><summary>Answer</summary>

`workspace new`.

</details>

## 3. 🟢 What does a plan in a new workspace show?

<details><summary>Answer</summary>

Creating everything.

</details>

## 4. 🟢 The first workspace name?

<details><summary>Answer</summary>

`default`.

</details>

## 5. 🟡 What for prod with separate rights?

<details><summary>Answer</summary>

A separate directory and backend.

</details>

## 6. 🟡 How to pass environment values?

<details><summary>Answer</summary>

`-var-file`.

</details>

## 7. 🟡 Why the environment in a resource name?

<details><summary>Answer</summary>

Against clashes.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: one state for dev and prod

<details><summary>Answer</summary>

A dev change risks prod.

</details>

## 9. 🔴 Where is the chosen workspace kept?

<details><summary>Answer</summary>

`.terraform/environment`.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Organise three environments

<details><summary>Answer</summary>

A shared module, three roots, own backends and rights, version promotion.

</details>
