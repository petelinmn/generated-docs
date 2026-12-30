---
title: "Quiz: 02 · client-go"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Quiz: 02 · client-go

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. 🟢 basics · 🟡 advanced · 🔴 expert.

## 1. 🟢 How to recognise "object not found"?

- A) compare a string
- B) `apierrors.IsNotFound`
- C) `errors.Is(err, io.EOF)`
- D) check for a `nil` object

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 2. 🟢 What goes into a controller's queue?

<details>
<summary>Answer</summary>


The object's key. → [Basics](basics.en.md)


</details>

## 3. 🟢 The `Lister` reads from:

- A) the API server
- B) the local cache
- C) etcd
- D) a file

<details>
<summary>Answer</summary>


**B.** → [Basics](basics.en.md)


</details>

## 4. 🟢 One key is added three times before processing. How many tasks?

<details>
<summary>Answer</summary>


One. → [Basics](basics.en.md)


</details>

## 5. 🟡 Where to read the object with `RetryOnConflict`?

<details>
<summary>Answer</summary>


Inside the retried function. → [Advanced](advanced.en.md)


</details>

## 6. 🟡 What is `DeletedFinalStateUnknown` for?

<details>
<summary>Answer</summary>


A deletion was noticed after a disconnect, the exact last state is unknown. → [Advanced](advanced.en.md)


</details>

## 7. 🟡 What will the fake client not check?

<details>
<summary>Answer</summary>


The schema and admission. → [Advanced](advanced.en.md)


</details>

## 8. 🔴 The resync period:

- A) lists again on the server
- B) delivers objects from the cache again
- C) clears the queue
- D) restarts the watch

<details>
<summary>Answer</summary>


**B.** → [Expert](expert.en.md)


</details>

## 9. 🔴 Changing an object got from the `Lister`:

<details>
<summary>Answer</summary>


Corrupts the shared cache; a copy is needed. → [Expert](expert.en.md)


</details>

## 10. 🔴 Can two workers process one key at the same time?

<details>
<summary>Answer</summary>


No. → [Expert](expert.en.md)


</details>
