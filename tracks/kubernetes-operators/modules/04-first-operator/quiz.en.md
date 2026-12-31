---
title: "Quiz: 04 · The first operator"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 04 · The first operator

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 What does an operator consist of?

<details>
<summary>Answer</summary>


A CRD and a controller. → [Basics](basics.en.md)


</details>

## 2. 🟢 What does `Reconcile` receive?

- A) an event with the changes
- B) the object name
- C) the old and new object
- D) a manifest

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 3. 🟢 What does `IgnoreNotFound` do?

<details>
<summary>Answer</summary>


Treats a missing object as not an error. → [Basics](basics.en.md)


</details>

## 4. 🟢 What happens after `kubectl scale` on the child Deployment?

<details>
<summary>Answer</summary>


The controller restores the replica count from `TeaShop`. → [Basics](basics.en.md)


</details>

## 5. 🟢 Where does the default of `replicas` come from?

<details>
<summary>Answer</summary>


From the `+kubebuilder:default` marker in the CRD schema. → [Basics](basics.en.md)


</details>

## 6. 🟡 Where does the manager's client read from?

<details>
<summary>Answer</summary>


From the cache. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What happens after a `Reconcile` error?

<details>
<summary>Answer</summary>


The key returns to the queue with a delay. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 Why is `Selector` filled only on creation?

<details>
<summary>Answer</summary>


It is immutable. → [Expert](expert.en.md)


</details>

## 9. 🔴 With which rights does `make run` work?

<details>
<summary>Answer</summary>


With the rights of your kubeconfig. → [Expert](expert.en.md)


</details>

## 10. 🔴 Why is `Replicas` a pointer?

<details>
<summary>Answer</summary>


To tell "not set" from zero. → [Expert](expert.en.md)


</details>
