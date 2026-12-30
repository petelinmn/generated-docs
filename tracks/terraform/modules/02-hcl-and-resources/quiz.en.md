---
title: "Quiz: HCL and resources"
lang: en
track: terraform
kind: module
doc: quiz
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: HCL and resources

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does a configuration consist of?

<details><summary>Answer</summary>

Blocks.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What creates a dependency?

<details><summary>Answer</summary>

A reference to an attribute.

</details>

## 3. 🟢 Does block order matter?

<details><summary>Answer</summary>

No.

</details>

## 4. 🟢 What does `data` do?

<details><summary>Answer</summary>

Reads.

</details>

## 5. 🟡 Which resources are created first in the example?

<details><summary>Answer</summary>

`network` and `logs`.

</details>

## 6. 🟡 Why `output`?

<details><summary>Answer</summary>

To expose a value.

</details>

## 7. 🟡 What does `prevent_destroy` do?

<details><summary>Answer</summary>

Stops a plan that destroys the resource.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: `ignore_changes = all`

<details><summary>Answer</summary>

Drift is no longer noticed.

</details>

## 9. 🔴 Why can `count` not depend on an unknown value?

<details><summary>Answer</summary>

The number of instances is needed at planning.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A database is being replaced over an attribute change. What to do?

<details><summary>Answer</summary>

Read `forces replacement`, protect, back up, plan a migration.

</details>
