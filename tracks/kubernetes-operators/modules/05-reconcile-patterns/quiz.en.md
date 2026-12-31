---
title: "Quiz: 05 · Reconcile patterns"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 05 · Reconcile patterns

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does "idempotent pass" mean?

<details>
<summary>Answer</summary>


Running again gives the same result. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `Update` of a stale copy return?

<details>
<summary>Answer</summary>


A conflict error. → [Basics](basics.en.md)


</details>

## 3. 🟢 Where to read the object with `RetryOnConflict`?

<details>
<summary>Answer</summary>


Inside the retried function. → [Basics](basics.en.md)


</details>

## 4. 🟢 How to repeat a pass in a minute?

- A) `time.Sleep`
- B) `RequeueAfter`
- C) return `nil`
- D) restart the operator

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 5. 🟢 How does the delay change with repeating errors?

<details>
<summary>Answer</summary>


It doubles. → [Basics](basics.en.md)


</details>

## 6. 🟡 Which fields does apply send?

<details>
<summary>Answer</summary>


Only those the client is responsible for. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What does `GenerationChangedPredicate` cut off?

<details>
<summary>Answer</summary>


Changes without a `generation` increase. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Does `MergeFrom` protect against losing someone's edit?

<details>
<summary>Answer</summary>


No, without the optimistic lock. → [Expert](expert.en.md)


</details>

## 9. 🔴 What if both `RequeueAfter` and an error are returned?

<details>
<summary>Answer</summary>


Error retry applies. → [Expert](expert.en.md)


</details>

## 10. 🔴 What does a timestamp in a child object annotation cause?

<details>
<summary>Answer</summary>


A write on every pass and a loop. → [Expert](expert.en.md)


</details>
