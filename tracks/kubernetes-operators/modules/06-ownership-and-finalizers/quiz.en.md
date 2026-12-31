---
title: "Quiz: 06 · Ownership and finalizers"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 06 · Ownership and finalizers

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Who deletes objects that have an owner?

<details>
<summary>Answer</summary>


The cluster's garbage collector. → [Basics](basics.en.md)


</details>

## 2. 🟢 What happens on deleting an object with a finalizer?

- A) it is deleted at once
- B) `deletionTimestamp` is set
- C) the request is rejected
- D) the finalizer is deleted

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 When to add a finalizer?

<details>
<summary>Answer</summary>


Before creating the external resource. → [Basics](basics.en.md)


</details>

## 4. 🟢 How many controller owners can there be?

<details>
<summary>Answer</summary>


One. → [Basics](basics.en.md)


</details>

## 5. 🟢 What if the external record is already deleted?

<details>
<summary>Answer</summary>


Treat the cleanup as successful. → [Basics](basics.en.md)


</details>

## 6. 🟡 What does `--cascade=orphan` do?

<details>
<summary>Answer</summary>


Leaves dependents. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 Can a finalizer be added to an object being deleted?

<details>
<summary>Answer</summary>


No. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 An owner in another namespace?

<details>
<summary>Answer</summary>


Not allowed. → [Expert](expert.en.md)


</details>

## 9. 🔴 With `Owns`, does an object with a plain (non-controller) reference run a pass?

<details>
<summary>Answer</summary>


Not by default. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why can namespace deletion hang?

<details>
<summary>Answer</summary>


Nobody removes the finalizers inside. → [Expert](expert.en.md)


</details>
