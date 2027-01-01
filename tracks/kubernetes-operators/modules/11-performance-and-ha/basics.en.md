---
title: "11 · Performance and high availability: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Performance and high availability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-client-go/basics.en.md), [module 05](../05-reconcile-patterns/basics.en.md) · **Time:** ~1.5 h

## What this module is about

With ten shops the operator keeps up with everything. With a thousand questions appear: why a new shop waits for a minute, where the memory went, and what happens if the operator's Pod is deleted. By the end of the module you can:

- explain where the operator reads data from and how fresh it is;
- find objects by a field without going through all of them;
- run several passes at once;
- keep a standby instance.

## The model: the chain's dispatcher

A dispatcher does not phone every stall to learn the stock. There is a board in front, updated as news arrives. Looking at it is instant, but it lags by a few seconds. Several clerks take orders, yet one stall is handled by one clerk at a time. In the next room sits a relief dispatcher, who sees the same board but makes no calls while the first one is in place.

```mermaid
flowchart LR
  API[API server] -->|watch| C[cache in memory]
  C -->|events| Q[queue]
  Q --> W1[worker 1]
  Q --> W2[worker 2]
  W1 & W2 -->|read| C
  W1 & W2 -->|write| API
```

| In the office | In the operator |
|---|---|
| the board | the **cache** (the informer from [module 02](../02-client-go/basics.en.md)) |
| clerks on the phone | workers, `MaxConcurrentReconciles` |
| the relief dispatcher | a second replica waiting to become the **leader** |

## Setup

The `teashop` project after [module 07](../07-status-and-events/basics.en.md) and a development cluster. Save the programs to `demo/main.go` and run `go run ./demo`.

## Reading without requests

The program counts HTTP requests and reads one shop 200 times in two ways:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"net/http"
	"sync/atomic"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"

	shopv1 "example.com/teashop/api/v1"
)

var requests atomic.Int64

type counter struct{ next http.RoundTripper }

func (c counter) RoundTrip(r *http.Request) (*http.Response, error) {
	requests.Add(1)
	return c.next.RoundTrip(r)
}

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	scheme := runtime.NewScheme()
	must(errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)))

	cfg := ctrl.GetConfigOrDie()
	cfg.Wrap(func(next http.RoundTripper) http.RoundTripper { return counter{next} })
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)

	metadata := metav1.ObjectMeta{Namespace: "default", Name: "cached"}
	key := client.ObjectKey{Namespace: "default", Name: "cached"}
	_ = mgr.GetClient().Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(mgr.GetClient().Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))
	_, err = mgr.GetCache().GetInformer(ctx, &shopv1.TeaShop{}) // the controller does this in For()
	must(err)
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	measure := func(name string, reader client.Reader) {
		var shop shopv1.TeaShop
		before, start := requests.Load(), time.Now()
		for range 200 {
			must(reader.Get(ctx, key, &shop))
		}
		fmt.Printf("%s: %d requests, slower than 100 ms: %t\n",
			name, requests.Load()-before, time.Since(start) > 100*time.Millisecond)
	}
	measure("cache ", mgr.GetClient())
	measure("server", mgr.GetAPIReader())

	var shop shopv1.TeaShop
	must(mgr.GetClient().Get(ctx, key, &shop))
	shop.Spec.Image = "tea-shop:2.0"
	must(mgr.GetClient().Update(ctx, &shop))
	var stale, fresh shopv1.TeaShop
	must(mgr.GetClient().Get(ctx, key, &stale))
	time.Sleep(time.Second)
	must(mgr.GetClient().Get(ctx, key, &fresh))
	fmt.Println("right after the update:", stale.Spec.Image)
	fmt.Println("a second later:        ", fresh.Spec.Image)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
cache : 0 requests, slower than 100 ms: false
server: 200 requests, slower than 100 ms: true
right after the update: tea-shop:1.0
a second later:         tea-shop:2.0
```

What happened:

- `mgr.GetClient()` reads from memory: not a single request. `mgr.GetAPIReader()` goes to the server every time.
- Writes always go to the server. Right after one the cache still has the old value: the news of the change has not arrived.
- So you cannot write an object and read it at once with the same client expecting the new value. Take the result from the write itself: `Update` and `Patch` fill the passed object with the server's answer.

The lag is harmless if the pass is idempotent ([module 05](../05-reconcile-patterns/basics.en.md)): when the news arrives, the pass runs again.

## Searching by a field

All price lists of a supplier can be found by going through everything, but with thousands of objects that is expensive. An **index** is a prepared table "value → objects" that the cache maintains itself:

```go
package main

import (
	"context"
	"fmt"

	"github.com/go-logr/logr"
	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func main() {
	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	for i := range 6 {
		cm := &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: fmt.Sprintf("price-%d", i)},
			Data:       map[string]string{"supplier": []string{"assam", "darjeeling", "uji"}[i%3]},
		}
		_ = mgr.GetClient().Create(ctx, cm)
	}

	must(mgr.GetFieldIndexer().IndexField(ctx, &corev1.ConfigMap{}, "supplier", func(o client.Object) []string {
		if supplier := o.(*corev1.ConfigMap).Data["supplier"]; supplier != "" {
			return []string{supplier}
		}
		return nil
	}))
	go func() { must(mgr.Start(ctx)) }()
	mgr.GetCache().WaitForCacheSync(ctx)

	var found corev1.ConfigMapList
	must(mgr.GetClient().List(ctx, &found, client.InNamespace("default"), client.MatchingFields{"supplier": "uji"}))
	for _, cm := range found.Items {
		fmt.Println(cm.Name)
	}
	err = mgr.GetAPIReader().List(ctx, &found, client.MatchingFields{"supplier": "uji"})
	fmt.Println("server:", err)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
price-2
price-5
server: "supplier" is not a known field selector: only "metadata.name", "metadata.namespace"
```

What happened:

- The function returns the values by which the object will be looked up; there may be several.
- `MatchingFields` finds objects by the index. The order of the result is undefined.
- Only the cache knows the name `supplier`. The server does not and rejects the same request.

Indexes are added before the manager starts.

## Several passes at once

By default a controller processes objects one at a time. If a pass waits for an external service, the queue stands still. Here each pass waits 100 ms and there are twenty objects:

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

Ten workers were ten times faster because the passes mostly waited. There are no races within one shop: the queue does not hand a key to a second worker until the first is done. But the workers share the fields of `TeaShopReconciler` itself: a common map without a lock will break.

In the operator the setting goes to `SetupWithManager`:

```go
return ctrl.NewControllerManagedBy(mgr).
	For(&shopv1.TeaShop{}).
	Owns(&appsv1.Deployment{}).
	WithOptions(controller.Options{MaxConcurrentReconciles: 5}).
	Complete(r)
```

## A standby instance

Two running operators would fight over the same objects. **Leader election** keeps one active: it holds a `Lease` object and renews it regularly. The others wait.

```go
package main

import (
	"context"
	"fmt"
	"time"

	"github.com/go-logr/logr"
	coordinationv1 "k8s.io/api/coordination/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/manager"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

func start(ctx context.Context, name string) (elected <-chan struct{}, stopped chan struct{}) {
	retry := 500 * time.Millisecond
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
		LeaderElection:                true,
		LeaderElectionID:              "teashop.example.com",
		LeaderElectionNamespace:       "default",
		LeaderElectionReleaseOnCancel: true,
		RetryPeriod:                   &retry,
	})
	must(err)
	must(mgr.Add(manager.RunnableFunc(func(ctx context.Context) error { // starts only on the leader
		fmt.Println(name, "works")
		<-ctx.Done()
		return nil
	})))
	stopped = make(chan struct{})
	go func() {
		defer close(stopped)
		must(mgr.Start(ctx))
	}()
	return mgr.Elected(), stopped
}

func main() {
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	lease := &coordinationv1.Lease{ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: "teashop.example.com"}}
	_ = c.Delete(context.Background(), lease)

	first, stopFirst := context.WithCancel(context.Background())
	second, stopSecond := context.WithCancel(context.Background())
	defer stopSecond()

	electedFirst, firstStopped := start(first, "first")
	<-electedFirst
	electedSecond, _ := start(second, "second")
	time.Sleep(2 * time.Second)
	fmt.Println("two seconds later the second still waits")

	stopFirst()
	<-firstStopped
	released := time.Now()
	<-electedSecond
	time.Sleep(100 * time.Millisecond)
	fmt.Println("took over within 2 s:", time.Since(released) < 2*time.Second)

	must(c.Get(context.Background(), client.ObjectKeyFromObject(lease), lease))
	fmt.Println("lease:", *lease.Spec.LeaseDurationSeconds, "s, transitions:", *lease.Spec.LeaseTransitions)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
first works
two seconds later the second still waits
second works
took over within 2 s: true
lease: 15 s, transitions: 1
```

What happened:

- The second instance is running, but its work did not start while the first held the `Lease`.
- The first was stopped properly and released the `Lease` thanks to `LeaderElectionReleaseOnCancel`. The second took over almost at once.
- On a sudden crash nobody releases anything, and the replacement waits for the lease duration, 15 seconds.

In a Kubebuilder project the `--leader-elect` flag enables this, and `config/manager/manager.yaml` already has it; `LeaderElectionReleaseOnCancel` is commented out there. It is safe only if the program exits right after the manager stops.

## When to use it

| Technique | Fits | Does not fit |
|---|---|---|
| the cache | ordinary reads in `Reconcile` | a decision where a stale value leads to a loss |
| `APIReader` | a rare exact check, one `Secret` | every pass |
| an index | a frequent search by a field | a one-off selection: labels are enough |
| more workers | passes wait for the network | passes compete for one shared object |
| two replicas | a replacement during a node update | speed: only one works anyway |
| [GOMEMLIMIT and profiling](../../../golang/modules/17-performance-and-profiling/overview.en.md) | memory has been measured | guesses |

## Try it yourself

1. Set `MaxConcurrentReconciles: 100` for twenty objects. How long will the work take?

<details>
<summary>Answer</summary>


The same 0.1 s per pass, about 0.1 s in total: there is nothing for more than twenty workers to do. In practice the external service or the API server sets the limit earlier.


</details>

2. Remove `LeaderElectionReleaseOnCancel`. What changes?

<details>
<summary>Answer</summary>


The second instance waits for the lease to expire: up to 15 seconds instead of a fraction of a second.


</details>

3. Replace the one-second pause in the first example with a loop that waits for `tea-shop:2.0`. Should `Reconcile` do that?

<details>
<summary>Answer</summary>


No. The pass would occupy a worker by waiting. When the cache is updated, the event starts a new pass by itself.


</details>

## Beginner mistakes

- ❌ Change an object obtained from a `List` with copying disabled → ✅ `DeepCopy`: otherwise the cache itself changes.
- ❌ `time.Sleep` in `Reconcile` → ✅ `RequeueAfter`: the worker is freed.
- ❌ Three replicas for speed → ✅ more workers; only one replica is active anyway.
- ❌ Keep a map without a lock in the controller's struct → ✅ state in the cluster or a `sync.Mutex`.

## Summary

- Reads come from the cache, writes go to the server; the cache lags a little.
- An index turns going through everything into a lookup.
- Workers speed up waiting; one object is always in one worker.
- There is one leader; a proper stop hands the role over at once, a crash after the lease duration.

## Next

The operator is tested, secured and ready for load. What remains is to deliver it to a cluster and to upgrade it without breaking running shops, see [module 12](../12-delivery/overview.en.md).

## Related materials

- [client-go](../02-client-go/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Status and events](../07-status-and-events/overview.en.md)
- [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md)

## Sources

- [pkg/cache](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/cache)
- [controller.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/controller#Options)
- [Leases](https://kubernetes.io/docs/concepts/architecture/leases/)
