---
title: "Exercises: 07 · Status and events"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 07 · Status and events

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A closed shop

**Task:** with `replicas: 0` the `Ready` condition must be `False` with the `Closed` reason.

<details>
<summary>Hint</summary>


Add a branch to `readyCondition` before the replica check.


</details>

<details>
<summary>Solution</summary>


```go
case *dep.Spec.Replicas == 0:
	c.Reason, c.Message = "Closed", "replicas is 0"
```

The branch goes after the `err != nil` check: before it `dep` may be `nil`.


</details>

## 2. A missing Secret

**Task:** a shop needs a `Secret` with the database password. If it is absent, the operator reports `SecretNotFound` and continues once the `Secret` appears.

<details>
<summary>Hint</summary>


`apierrors.IsNotFound` and either a delayed retry or a watch on the `Secret`.


</details>

<details>
<summary>Solution</summary>


On `IsNotFound` write `Ready=False`, `reason: SecretNotFound`, a `message` with the name (not the content) and return `ctrl.Result{RequeueAfter: time.Minute}, nil`. A watch reacts faster: `Watches(&corev1.Secret{}, handler.EnqueueRequestsFromMapFunc(…))`, where the function finds the shops that refer to this `Secret`.


</details>

## 3. An endless loop

**Task:** `time.Now()` was added to the condition message, and the operator started to burn CPU. Why, and how to fix it?

<details>
<summary>Solution</summary>


The message is new every time, the status differs from the stored one, the write causes an event and a new pass. Remove the time from the message: `lastTransitionTime` already stores the moment of the transition.


</details>
