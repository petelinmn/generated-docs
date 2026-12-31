---
title: "Quiz: 09 · Testing operators"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 09 · Testing operators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 What tests that the CRD rejects 99 replicas?

- A) a test of the `readyCondition` function
- B) the fake client
- C) envtest
- D) an interceptor

<details>
<summary>Answer</summary>


**C.** The API server validates the schema; the fake client does not read it. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 Why does a Deployment never become ready by itself in envtest?

<details>
<summary>Answer</summary>


There is no Deployment controller and no nodes; the test writes the status. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 How to play a server refusal when creating a Deployment?

<details>
<summary>Answer</summary>


`WithInterceptorFuncs` with a `Create` function that returns an error. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 What is wrong with `time.Sleep` in an operator test?

<details>
<summary>Answer</summary>


Too short a pause gives random failures, a long one slows every run. Poll with a timeout. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 A fake client test gets `not found` when writing the status. Why?

<details>
<summary>Answer</summary>


`WithStatusSubresource` was not called for the type. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 The second test in a package fails with `controller with name teashop already exists`. What to do?

<details>
<summary>Answer</summary>


Enable `SkipNameValidation` or use one manager per package. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 Why does a forgotten RBAC marker not break envtest?

<details>
<summary>Answer</summary>


The default client is an administrator; a separate user with the operator's role is needed. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 Why not delete the namespace after a test in envtest?

<details>
<summary>Answer</summary>


It gets stuck in `Terminating`: the controller that empties it is missing. → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 A poll function returned `false, NotFound`. What does the poll do?

<details>
<summary>Answer</summary>


It stops with this error; to keep waiting return `false, nil`. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 Why is `UseExistingCluster` dangerous?

<details>
<summary>Answer</summary>


Tests create and change objects in the current cluster, which may be a production one. → [Expert theory](expert.en.md)


</details>
