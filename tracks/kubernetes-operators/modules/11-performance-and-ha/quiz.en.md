---
title: "Quiz: 11 · Performance and high availability"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 11 · Performance and high availability

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 How many API server requests do 200 `Get` calls of the manager's client make for an already cached type?

- A) 200
- B) 1
- C) 0
- D) depends on the number of workers

<details>
<summary>Answer</summary>


**C.** Reads come from memory. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 The code updated a shop and read the old value at once. Is it a server bug?

<details>
<summary>Answer</summary>


No: the cache has not received the change event yet. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 There are 10 workers. Can two of them process the shop `main` at the same time?

<details>
<summary>Answer</summary>


No: the queue does not hand out a key while it is being processed. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 Three replicas were started and the speed did not change. Why?

<details>
<summary>Answer</summary>


Only the one holding the lease is active; the others wait. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 Why does `MatchingFields` work with the manager's client but not with `APIReader`?

<details>
<summary>Answer</summary>


The index exists only in the cache; the server does not know such a selector field. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 After one `r.Get` for a `Secret` memory grew tenfold. Why?

<details>
<summary>Answer</summary>


The cache loaded every `Secret` it could reach. Restrict it or disable caching of the type. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 The cache is restricted by a label. `Get` says `NotFound` and `Create` says `AlreadyExists`. What happened?

<details>
<summary>Answer</summary>


The object exists without the label: the cache does not see it. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 Which metrics tell a long queue from a long pass?

<details>
<summary>Answer</summary>


`workqueue_depth` and the waiting time versus `controller_runtime_reconcile_time_seconds`. → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 Why does leader election not replace the `resourceVersion` check?

<details>
<summary>Answer</summary>


A frozen leader may send a request after the change; only the version check rejects it. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 What does `SyncPeriod` do?

<details>
<summary>Answer</summary>


It queues the objects from the cache again; the server is not read anew. → [Expert theory](expert.en.md)


</details>
