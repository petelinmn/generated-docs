---
title: "05 · Reconcile patterns"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 05-reconcile-patterns
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Reconcile patterns

🌐 [Русский](overview.ru.md) · **English**

> `Reconcile` is called repeatedly, with stale data and alongside other people's edits. The patterns of this module make it withstand that.

## In short

The module covers idempotency, version conflicts, retries with delays, server-side apply and event filtering.

## Key ideas

- A repeated pass with no changes writes nothing.
- Updating a stale copy is rejected with a conflict.
- An error returns the key to the queue with a growing delay.
- Server-side apply writes only your own fields.
- Predicates cut off unneeded events.

## Minimal example

```go
package main

import (
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/event"
	"sigs.k8s.io/controller-runtime/pkg/predicate"
)

func main() {
	object := func(generation int64, version string) client.Object {
		return &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Generation: generation, ResourceVersion: version}}
	}
	p := predicate.GenerationChangedPredicate{}
	old := object(1, "100")
	fmt.Println("status only:", p.Update(event.UpdateEvent{ObjectOld: old, ObjectNew: object(1, "101")}))
	fmt.Println("spec change:", p.Update(event.UpdateEvent{ObjectOld: old, ObjectNew: object(2, "102")}))
}
```

```text
status only: false
spec change: true
```

## When to use it and when not

| Task | Technique |
|---|---|
| change an object others change too | server-side apply or patch |
| read, compute and write | `Update` with a retry on conflict |
| check an external system later | `RequeueAfter` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | idempotency, version conflicts, retries |
| [2. Advanced](advanced.en.md) | server-side apply, predicates, `RequeueAfter` |
| [3. Expert](expert.en.md) | queue delays, gotchas, questions, checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 05-reconcile-patterns level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 05-reconcile-patterns level 6` |

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [07 · Status and events (Kubernetes operators)](../07-status-and-events/overview.en.md)
- [11 · Performance and high availability (Kubernetes operators)](../11-performance-and-ha/overview.en.md)
