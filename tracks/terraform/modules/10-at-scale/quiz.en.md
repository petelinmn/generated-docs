---
title: "Quiz: At scale"
lang: en
track: terraform
kind: module
doc: quiz
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: At scale

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What is blast radius?

<details><summary>Answer</summary>

What a mistake affects.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `-replace` do?

<details><summary>Answer</summary>

Recreates a resource.

</details>

## 3. 🟢 How to upgrade providers?

<details><summary>Answer</summary>

`init -upgrade`.

</details>

## 4. 🟢 What does parallelism limit?

<details><summary>Answer</summary>

Simultaneous operations.

</details>

## 5. 🟡 What gets into a plan with `-target=app`?

<details><summary>Answer</summary>

app and network.

</details>

## 6. 🟡 Why does Terraform warn about `-target`?

<details><summary>Answer</summary>

The plan is incomplete.

</details>

## 7. 🟡 What to separate first in the example?

<details><summary>Answer</summary>

reports.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `-lock=false` in CI

<details><summary>Answer</summary>

State may be corrupted.

</details>

## 9. 🔴 Does Terraform know the order between states?

<details><summary>Answer</summary>

No.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A plan takes 20 minutes. What to do?

<details><summary>Answer</summary>

Measure, drop extra data sources, split state.

</details>
