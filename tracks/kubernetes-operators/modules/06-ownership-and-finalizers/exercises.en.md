---
title: "Exercises: 06 · Ownership and finalizers"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 06 · Ownership and finalizers

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. An object in another namespace

**Task:** the operator creates a ConfigMap in the `monitoring` namespace. How to remove it when the shop is deleted?

<details>
<summary>Solution</summary>


An owner reference is impossible. Add a finalizer and delete the object explicitly: `client.IgnoreNotFound(c.Delete(ctx, cm))`, then remove the finalizer. Link the objects with labels holding the owner's namespace and name.


</details>

## 2. Cleanup with waiting

**Task:** the external system deletes a resource asynchronously.

<details>
<summary>Hint</summary>


Do not wait inside the pass.


</details>

<details>
<summary>Solution</summary>


Request deletion and return `ctrl.Result{RequeueAfter: 10 * time.Second}` while the resource exists; remove the finalizer when a check shows it is gone.


</details>

## 3. Diagnosis

**Task:** `kubectl delete teashop main` does not finish. What to check?

<details>
<summary>Solution</summary>


`kubectl get teashop main -o yaml`: `deletionTimestamp` and `finalizers`; whether the operator is running; its log. Removing the finalizer by hand is the last resort, with manual cleanup of external resources.


</details>
