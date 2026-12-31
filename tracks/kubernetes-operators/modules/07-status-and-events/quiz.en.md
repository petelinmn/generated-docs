---
title: "Quiz: 07 · Status and events"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 07 · Status and events

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The `Ready` condition is still `False` but its reason changed. What about `lastTransitionTime`?

- A) it is updated
- B) it does not change
- C) it becomes empty
- D) it grows by the pass interval

<details>
<summary>Answer</summary>


**B.** The time is tied to a change of `status`, not `reason`. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 `metadata.generation` is 5 and `observedGeneration` is 4. What does it mean?

<details>
<summary>Answer</summary>


The operator has not processed the last change of `spec`; the status refers to the previous one. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 Why is the status written only when it changes?

<details>
<summary>Answer</summary>


A write causes an event and a new pass: an endless loop. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 Where to look for last week's failures?

<details>
<summary>Answer</summary>


Not in events: they are removed after about an hour. Use logs or metrics. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 How does a script wait for the shop to be ready?

<details>
<summary>Answer</summary>


`kubectl wait --for=condition=Ready teashop/main --timeout=…` and check the exit code. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 Two controllers write conditions through `Patch` with `MergeFrom`. What can go wrong?

<details>
<summary>Answer</summary>


The list is replaced as a whole, and one write erases the other's condition. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 What to return if `spec` has an unacceptable image?

<details>
<summary>Answer</summary>


`reconcile.TerminalError(err)`, with the cause written to a condition. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 Why set an `Unknown` condition on the first pass?

<details>
<summary>Answer</summary>


To tell "not known yet" from "the operator is not running". → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 The operator has no permission to create events. What happens to the pass?

<details>
<summary>Answer</summary>


It ends as usual: sending is asynchronous and the event is lost. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 Why can `reason` not be empty?

<details>
<summary>Answer</summary>


The schema requires at least one character, and the server rejects the status write. → [Expert theory](expert.en.md)


</details>
