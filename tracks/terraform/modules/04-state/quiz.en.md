---
title: "Quiz: State"
lang: en
track: terraform
kind: module
doc: quiz
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Quiz: State

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does state keep?

<details><summary>Answer</summary>

Addresses, identifiers, attributes.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Does `sensitive` hide a value in the file?

<details><summary>Answer</summary>

No.

</details>

## 3. 🟢 What does a plan without state offer?

<details><summary>Answer</summary>

To create everything anew.

</details>

## 4. 🟢 What is a backend?

<details><summary>Answer</summary>

State storage.

</details>

## 5. 🟡 What does `state rm` do?

<details><summary>Answer</summary>

Forgets an object.

</details>

## 6. 🟡 Why version the storage?

<details><summary>Answer</summary>

To restore state.

</details>

## 7. 🟡 What to do after changing a backend?

<details><summary>Answer</summary>

`init -migrate-state`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Find the mistake: state on a network share without locking

<details><summary>Answer</summary>

Two runs corrupt it.

</details>

## 9. 🔴 What does a saved plan contain?

<details><summary>Answer</summary>

Values, secrets included.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 State is deleted, resources alive. Plan?

<details><summary>Answer</summary>

Restore a version; otherwise import.

</details>
