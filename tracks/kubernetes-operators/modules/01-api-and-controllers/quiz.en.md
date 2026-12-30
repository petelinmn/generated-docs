---
title: "Quiz: 01 · The API and the reconciliation loop"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Quiz: 01 · The API and the reconciliation loop

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 Where is the desired state described?

- A) `status`
- B) `spec`
- C) `metadata`
- D) in the controller

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 A Deployment is created on a server without controllers. What about pods?

<details>
<summary>Answer</summary>


There are none: the object is only stored. → [Basics](basics.en.md)


</details>

## 3. 🟢 Idempotent reconciliation means:

- A) it runs once
- B) a repeated run with the same state changes nothing
- C) it does not read state
- D) it works on events only

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 Why is the level-based model more reliable than the event-based one?

<details>
<summary>Answer</summary>


A missed event loses no information: state is compared. → [Basics](basics.en.md)


</details>

## 5. 🟡 What increases `generation`?

- A) a new label
- B) a change of `spec`
- C) a read
- D) a change of `status`

<details>
<summary>Answer</summary>


**B.** → [Advanced](advanced.en.md)


</details>

## 6. 🟡 `replace` with an old `resourceVersion`:

<details>
<summary>Answer</summary>


A conflict. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 An object with a finalizer after `delete`:

<details>
<summary>Answer</summary>


Stays with a `deletionTimestamp`. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 What does `--dry-run=server` do?

<details>
<summary>Answer</summary>


Goes through checks and admission without writing to etcd. → [Expert](expert.en.md)


</details>

## 9. 🔴 A `410 Gone` answer to a watch:

<details>
<summary>Answer</summary>


The version is stale; list again. → [Expert](expert.en.md)


</details>

## 10. 🔴 Same name, the object was re-created. What surely differs?

<details>
<summary>Answer</summary>


The `uid`. → [Expert](expert.en.md)


</details>
