---
title: "Quiz: 08 · RBAC and security"
lang: en
track: kubernetes-operators
kind: module
doc: quiz
slug: 08-rbac-and-security
part: 2
tags: [kubernetes, operator, rbac, security, pod-security]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Quiz: 08 · RBAC and security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The code calls `r.Get` through the manager's cache. Which verbs are needed?

- A) `get`
- B) `get`, `list`
- C) `get`, `list`, `watch`
- D) `*`

<details>
<summary>Answer</summary>


**C.** The cache is built from a list and a watch. → [Basic theory](basics.en.md)


</details>

## 2. 🟢 The operator works with `make run` but fails with `forbidden` in the cluster. Why?

<details>
<summary>Answer</summary>


On the machine it used the developer's permissions, in the cluster those of its own account. → [Basic theory](basics.en.md)


</details>

## 3. 🟢 Where to fix a role created by Kubebuilder?

<details>
<summary>Answer</summary>


In the `+kubebuilder:rbac` marker, then `make manifests`: the role file is overwritten. → [Basic theory](basics.en.md)


</details>

## 4. 🟢 Why is the shop operator not given `delete` on Deployments?

<details>
<summary>Answer</summary>


The garbage collector removes the Deployment by its owner reference. → [Basic theory](basics.en.md)


</details>

## 5. 🟢 What does `kubectl auth can-i --as=…` do?

<details>
<summary>Answer</summary>


It asks the server whether the action is allowed for that account; the action itself is not performed. → [Basic theory](basics.en.md)


</details>

## 6. 🟡 An operator was given a `Role` in one namespace and logs `cannot list … at the cluster scope`. What was forgotten?

<details>
<summary>Answer</summary>


Restricting the cache with `DefaultNamespaces`. → [Advanced theory](advanced.en.md)


</details>

## 7. 🟡 A user asks for a `serviceAccountName` field in the shop's `spec`. What is the risk?

<details>
<summary>Answer</summary>


Anyone who creates shops can run a container under another account. → [Advanced theory](advanced.en.md)


</details>

## 8. 🟡 Why did the server reject a role the operator creates?

<details>
<summary>Answer</summary>


It contains permissions the operator itself does not have. → [Advanced theory](advanced.en.md)


</details>

## 9. 🔴 What happens without the permission on `teashops/finalizers`?

<details>
<summary>Answer</summary>


In clusters with the `OwnerReferencesPermissionEnforcement` check an object with `blockOwnerDeletion: true` cannot be created. → [Expert theory](expert.en.md)


</details>

## 10. 🔴 A Deployment was created with a Pod Security warning, but there are no Pods. Why?

<details>
<summary>Answer</summary>


The `enforce` mode applies to Pods: the Deployment is accepted, its Pods are rejected. → [Expert theory](expert.en.md)


</details>
