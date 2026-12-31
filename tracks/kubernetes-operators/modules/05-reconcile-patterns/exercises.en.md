---
title: "Exercises: 05 · Reconcile patterns"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 05 · Reconcile patterns

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. Adding a label safely

**Task:** add a label to an object without overwriting other changes.

<details>
<summary>Solution</summary>


```go
before := dep.DeepCopy()
if dep.Labels == nil {
	dep.Labels = map[string]string{}
}
dep.Labels["team"] = "tea"
err := c.Patch(ctx, dep, client.MergeFrom(before))
```


</details>

## 2. A bad spec

**Task:** an image without a tag must not cause retries.

<details>
<summary>Solution</summary>


```go
if !strings.Contains(shop.Spec.Image, ":") {
	return ctrl.Result{}, reconcile.TerminalError(errors.New("image must have a tag"))
}
```

The pass runs again when the user fixes the object. Better still to forbid such a value with a rule in the CRD.


</details>

## 3. A periodic check

**Task:** check an external site every 30 seconds.

<details>
<summary>Solution</summary>


```go
return ctrl.Result{RequeueAfter: 30 * time.Second}, nil
```

Events for the object still run a pass immediately.


</details>
