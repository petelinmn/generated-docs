---
title: "Quiz: Refactoring and import"
lang: en
track: terraform
kind: module
doc: quiz
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: Refactoring and import

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does renaming a block without `moved` do?

<details><summary>Answer</summary>

Destroys and creates.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `moved` change?

<details><summary>Answer</summary>

The address in state.

</details>

## 3. 🟢 What does `removed` with `destroy = false` do?

<details><summary>Answer</summary>

Forgets the object.

</details>

## 4. 🟢 What does `import` do?

<details><summary>Answer</summary>

Takes an object under management.

</details>

## 5. 🟡 What does `forces replacement` mean?

<details><summary>Answer</summary>

The attribute cannot be changed in place.

</details>

## 6. 🟡 Why did the import propose replacement?

<details><summary>Answer</summary>

`special` in code did not match.

</details>

## 7. 🟡 How to get a code draft?

<details><summary>Answer</summary>

`-generate-config-out`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: an object imported into two configurations

<details><summary>Answer</summary>

They will pull it apart.

</details>

## 9. 🔴 Why is `moved` better than `state mv`?

<details><summary>Answer</summary>

Review and repeatability.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Move a database to another state

<details><summary>Answer</summary>

Back up state, `removed`, `import`, empty plans on both sides.

</details>
