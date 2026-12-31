---
title: "05 · Reconcile patterns: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Reconcile patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-first-operator/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The operator from [module 04](../04-first-operator/basics.en.md) works while everything happens in order. In reality `Reconcile` runs several times, the operator is restarted midway, and objects are changed meanwhile by people and other controllers. By the end of the module the reader can:

- check that a repeated pass is harmless;
- handle a version conflict;
- understand when and after how long a pass repeats.

## Model: a pass that can be repeated

**Idempotency** means repeating an action gives the same result as doing it once. A pass "create a Deployment" is not idempotent, "let the Deployment be like this" is.

```mermaid
flowchart TD
  Q[queue: default/idem] --> R[read current state]
  R --> D{differs?}
  D -->|no| E[done]
  D -->|yes| W[write]
  W -->|conflict or error| Q
```

## Setup

The `teashop` project from module 04 with the CRD applied. Save each program of the module into `demo/main.go` inside the project and run `go run ./demo`; the operator should be stopped so it does not interfere. If Go reports `updates to go.mod needed`, run `go mod tidy`.

## A repeated pass

`Reconcile` is an ordinary method and can be called directly:

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx := context.Background()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{Scheme: scheme})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "idem"}
	meta := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = c.Delete(ctx, &appsv1.Deployment{ObjectMeta: meta})
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: meta})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: meta, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	r := &controller.TeaShopReconciler{Client: c, Scheme: scheme}
	var dep appsv1.Deployment
	previous := ""
	for pass := 1; pass <= 3; pass++ {
		_, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
		must(err)
		must(c.Get(ctx, key, &dep))
		fmt.Println("pass", pass, "changed:", dep.ResourceVersion != previous)
		previous = dep.ResourceVersion
	}

	missing := ctrl.Request{NamespacedName: client.ObjectKey{Namespace: "default", Name: "nobody"}}
	res, err := r.Reconcile(ctx, missing)
	fmt.Println("missing object:", res.IsZero(), err)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
pass 1 changed: true
pass 2 changed: false
pass 3 changed: false
missing object: true <nil>
```

Walkthrough:

- The first pass created the Deployment: the object version changed.
- The second and third wrote nothing: `CreateOrUpdate` saw there were no changes.
- For a deleted object the pass ends in success — there is nothing to repeat.

If it said `changed: true` every time, the operator would wake itself: a write produces an event, an event a new pass.

## Version conflict

Every object has a `resourceVersion`. The server accepts `Update` only for a fresh version — this is **optimistic concurrency**:

```go
package main

import (
	"context"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/util/retry"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
)

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "counter"}
	cm := &corev1.ConfigMap{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Data:       map[string]string{},
	}
	_ = c.Delete(ctx, cm.DeepCopy())
	must(c.Create(ctx, cm))

	var first, second corev1.ConfigMap
	must(c.Get(ctx, key, &first))
	must(c.Get(ctx, key, &second))

	first.Data = map[string]string{"sencha": "5"}
	must(c.Update(ctx, &first))
	second.Data = map[string]string{"assam": "2"}
	err = c.Update(ctx, &second)
	fmt.Println("stale update, conflict:", apierrors.IsConflict(err))

	must(retry.RetryOnConflict(retry.DefaultRetry, func() error {
		var fresh corev1.ConfigMap
		if err := c.Get(ctx, key, &fresh); err != nil {
			return err
		}
		fresh.Data["assam"] = "2"
		return c.Update(ctx, &fresh)
	}))
	var result corev1.ConfigMap
	must(c.Get(ctx, key, &result))
	fmt.Println(result.Data)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
stale update, conflict: true
map[assam:2 sencha:5]
```

The second copy became stale after the first was written. `RetryOnConflict` repeats the function, and it matters that the object is read **inside** it: retrying with the old copy conflicts again.

In a controller it is often enough to return the error: the queue runs the pass again and it reads fresh data.

## Retries with delays

The queue increases the delay for a key that keeps failing:

```go
package main

import (
	"fmt"

	"k8s.io/client-go/util/workqueue"
)

func main() {
	limiter := workqueue.DefaultTypedControllerRateLimiter[string]()
	for i := 0; i < 6; i++ {
		fmt.Print(limiter.When("default/main"), " ")
	}
	limiter.Forget("default/main")
	fmt.Println()
	fmt.Println("after Forget:", limiter.When("default/main"))
}
```

```text
5ms 10ms 20ms 40ms 80ms 160ms 
after Forget: 5ms
```

The delay doubles; after success the counter is reset.

## What to return

| Situation | What to return |
|---|---|
| everything done | `ctrl.Result{}, nil` |
| a failure, retry needed | `ctrl.Result{}, err` |
| waiting for an external thing without notifications | `ctrl.Result{RequeueAfter: time.Minute}, nil` |
| retrying is pointless (bad `spec`) | `reconcile.TerminalError(err)` |

## Try it yourself

<details>
<summary>In the first program remove the `if dep.CreationTimestamp.IsZero()` check in the controller. Does the output change?</summary>


No: the selector is computed the same every time. The check protects the case when the label rule changes while an existing object's selector cannot be changed.


</details>

<details>
<summary>In the second program read the object outside the `RetryOnConflict` function and only modify and write inside. What happens?</summary>


If the copy is fresh, it passes. If stale, all attempts conflict and an error is returned.


</details>

## Beginner mistakes

- ❌ `Create` without checking existence → ✅ `CreateOrUpdate` or apply.
- ❌ A random child object name → ✅ a name computed from the parent.
- ❌ `time.Sleep` in `Reconcile` → ✅ `RequeueAfter`.
- ❌ Counters in the operator's memory → ✅ read everything needed from the cluster.

## Summary

- A pass must be repeatable.
- A conflict is a normal outcome.
- The queue computes retry delays.
- Nothing important in memory.

**Next:** what happens to child objects and external resources on deletion: [module 06](../06-ownership-and-finalizers/overview.en.md).

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)

## Sources

- [Kubebuilder: good practices](https://book.kubebuilder.io/reference/good-practices.html)
- [Kubernetes: resource versions](https://kubernetes.io/docs/reference/using-api/api-concepts/#resource-versions)
- [retry](https://pkg.go.dev/k8s.io/client-go/util/retry)
