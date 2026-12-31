---
title: "11 · Performance and high availability"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 11-performance-and-ha
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Performance and high availability

🌐 [Русский](overview.ru.md) · **English**

> An operator reads from memory, writes to the server and runs in one active instance. Its speed, memory use and behaviour on failures follow from these three facts.

## In short

The module covers the cache and its price, indexes, parallel passes, leader election and metrics.

## Key ideas

- Reading through the manager's client makes no requests to the server, but the data may lag.
- Searching by a field needs an index.
- By default passes run one at a time; `MaxConcurrentReconciles` runs several.
- One object is never processed by two passes at once.
- A second instance gives a quick replacement, not twice the speed.

## Minimal example

```go
package main

import (
	"context"
	"fmt"
	"sync/atomic"
	"time"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
	"sigs.k8s.io/controller-runtime/pkg/predicate"
	"sigs.k8s.io/controller-runtime/pkg/reconcile"
)

const shops = 20

func run(workers int) {
	ctx, cancel := context.WithCancel(context.Background())
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	for i := range shops {
		_ = mgr.GetClient().Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{
			Namespace: "default", Name: fmt.Sprintf("load-%02d", i), Labels: map[string]string{"load": "yes"},
		}})
	}

	var done, active, peak atomic.Int64
	var start, finish time.Time
	must(ctrl.NewControllerManagedBy(mgr).
		Named(fmt.Sprintf("load-%d", workers)).
		For(&corev1.ConfigMap{}).
		WithEventFilter(predicate.NewPredicateFuncs(func(o client.Object) bool { return o.GetLabels()["load"] == "yes" })).
		WithOptions(controller.Options{MaxConcurrentReconciles: workers}).
		Complete(reconcile.Func(func(context.Context, reconcile.Request) (reconcile.Result, error) {
			if done.Load() == 0 && active.Load() == 0 {
				start = time.Now()
			}
			peak.Store(max(peak.Load(), active.Add(1)))
			time.Sleep(100 * time.Millisecond) // a call to an external service
			active.Add(-1)
			if done.Add(1) == shops {
				finish = time.Now()
				cancel()
			}
			return reconcile.Result{}, nil
		})))
	must(mgr.Start(ctx))
	fmt.Printf("workers: %d, at the same time: %d, total: %.1f s\n", workers, peak.Load(), finish.Sub(start).Seconds())
}

func main() {
	run(1)
	run(10)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
workers: 1, at the same time: 1, total: 2.0 s
workers: 10, at the same time: 10, total: 0.2 s
```

## When to use it and when not

| Sign | What to change |
|---|---|
| the queue grows, passes wait for an external service | `MaxConcurrentReconciles` |
| memory grows with the cluster | select and trim the cache |
| `List` goes through thousands of objects | an index |
| the operator's node is being updated | a second replica and leader election |
| dozens of shops, everything keeps up | nothing |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | the cache, an index, workers, leader election |
| [2. Advanced](advanced.en.md) | cache memory, a long queue, reliability |
| [3. Expert](expert.en.md) | parameters, metrics, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 11-performance-and-ha level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 11-performance-and-ha level 6` |

## Related materials

- [client-go](../02-client-go/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Status and events](../07-status-and-events/overview.en.md)
- [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md)
