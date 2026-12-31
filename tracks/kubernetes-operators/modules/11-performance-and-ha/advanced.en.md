---
title: "11 · Performance and high availability: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Performance and high availability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~40 min

## Memory of the cache

The cache keeps all objects of every type that was read through the manager's client at least once. A single `Get` for a `Secret` or a Pod loads all of them into memory. Three settings measured on one set of `ConfigMap` objects:

```go
package main

import (
	"context"
	"encoding/json"
	"fmt"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	"k8s.io/apimachinery/pkg/labels"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/cache"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func measure(name string, options cache.Options) {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"}, Cache: options,
	})
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)
	var list corev1.ConfigMapList
	must(mgr.GetClient().List(ctx, &list, client.InNamespace("default")))
	data, err := json.Marshal(list.Items)
	must(err)
	fmt.Printf("%s: %d objects, %d KB\n", name, len(list.Items), (len(data)+512)/1024)
}

func main() {
	measure("everything", cache.Options{})
	measure("no managedFields", cache.Options{DefaultTransform: cache.TransformStripManagedFields()})
	measure("labelled only", cache.Options{
		DefaultTransform: cache.TransformStripManagedFields(),
		ByObject: map[client.Object]cache.ByObject{
			&corev1.ConfigMap{}: {Label: labels.SelectorFromSet(labels.Set{"load": "yes"})},
		},
	})
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
everything: 27 objects, 11 KB
no managedFields: 27 objects, 6 KB
labelled only: 20 objects, 4 KB
```

The absolute numbers depend on the cluster; the difference is what matters. `managedFields` is a service record of field owners; in small objects it takes almost half. Selecting by a label does not load the rest at all.

| Technique | When |
|---|---|
| `DefaultTransform: cache.TransformStripManagedFields()` | almost always: the operator does not need this field |
| `ByObject` with a label | child objects are labelled by the operator itself |
| `DefaultNamespaces` | an operator of one namespace |
| your own `Transform` | only the status and labels of Pods are needed |
| `PartialObjectMetadata` | only metadata is needed |
| `client.CacheOptions.DisableFor` | the type is read rarely and has many objects |

An object outside the selection does not exist for the client: `Get` returns `NotFound`, while `Create` returns `AlreadyExists`.

## What to do about a long queue

1. Look at `workqueue_depth` and `controller_runtime_reconcile_time_seconds`: is it the queue or the pass itself that grows.
2. The pass is long because of the network: add workers and a `ReconciliationTimeout`.
3. Many passes with nothing to change: filter events with a predicate ([module 05](../05-reconcile-patterns/advanced.en.md)).
4. After a restart all objects are processed at once: the priority queue, enabled by default, lets real changes ahead of the initial list.

## Requests to the server

By default controller-runtime disables client-side rate limiting (`QPS = -1`) and relies on the API server's own ordering (API Priority and Fairness). An overloaded server answers `429`, and the pass is retried with a pause. An external service has no such mechanism: limit requests to it yourself, for example with `golang.org/x/time/rate`.

## Reliability

- Two replicas on different nodes: `topologySpreadConstraints` and a `PodDisruptionBudget`.
- Work without a leader: a webhook answers on all replicas and need not wait.
- After losing the lease the manager ends the process, which protects from two leaders. A restart is normal in this case, but frequent restarts point at a slow API server or a lack of CPU.

## Related materials

- [client-go](../02-client-go/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Status and events](../07-status-and-events/overview.en.md)
- [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md)

## Sources

- [cache.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache#Options)
- [API priority and fairness](https://kubernetes.io/docs/concepts/cluster-administration/flow-control/)
- [Metrics reference](https://book.kubebuilder.io/reference/metrics-reference.html)
