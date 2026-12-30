---
title: "02 · client-go: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-api-and-controllers/basics.en.md), [context](../../../golang/modules/10-synchronization-and-context/basics.en.md) · **Time:** ~2 h

## What this module is about

The "Tea Stall" operator has to read cluster objects and learn about their changes. Polling the API in a loop is expensive and slow. By the end of the module the reader can:

- work with objects through the typed client;
- receive changes through a watch;
- use an informer and a work queue.

## Model: a subscription and a to-do list

```mermaid
flowchart LR
  API["API server"] -->|"list + watch"| I["informer"]
  I --> C["local cache"]
  I -->|"event: key"| Q["work queue"]
  Q --> R["reconcile(key)"]
  R -->|"read"| C
  R -->|"write"| API
```

An **informer** gets the full list, then a stream of changes, and keeps a copy of the objects in memory. The **queue** holds the keys of objects to be processed.

## Setup

Go 1.27 and an API server are needed: envtest from [module 01](../01-api-and-controllers/basics.en.md) or a kind cluster. The `KUBECONFIG` variable points to it.

```bash
go mod init learn && go get k8s.io/client-go@v0.38 k8s.io/api@v0.38 k8s.io/apimachinery@v0.38
```

client-go `0.38` corresponds to Kubernetes 1.38.

## The client

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx := context.Background()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client, err := kubernetes.NewForConfig(config)
	if err != nil {
		log.Fatal(err)
	}
	maps := client.CoreV1().ConfigMaps("default")
	maps.DeleteCollection(ctx, metav1.DeleteOptions{}, metav1.ListOptions{LabelSelector: "app=tea-basic"})

	for _, name := range []string{"tea-green", "tea-black"} {
		_, err := maps.Create(ctx, &corev1.ConfigMap{
			ObjectMeta: metav1.ObjectMeta{Name: name, Labels: map[string]string{"app": "tea-basic"}},
			Data:       map[string]string{"stock": "10"},
		}, metav1.CreateOptions{})
		if err != nil {
			log.Fatal(err)
		}
	}

	list, err := maps.List(ctx, metav1.ListOptions{LabelSelector: "app=tea-basic"})
	if err != nil {
		log.Fatal(err)
	}
	for _, item := range list.Items {
		fmt.Println(item.Name, item.Data["stock"], item.ResourceVersion != "")
	}

	_, err = maps.Get(ctx, "tea-puer", metav1.GetOptions{})
	fmt.Println(apierrors.IsNotFound(err), err)
	_, err = maps.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "tea-green"}}, metav1.CreateOptions{})
	fmt.Println(apierrors.IsAlreadyExists(err))
}
```

```text
tea-black 10 true
tea-green 10 true
true configmaps "tea-puer" not found
true
```

Walkthrough:

- `clientcmd.BuildConfigFromFlags` reads the kubeconfig.
- `CoreV1().ConfigMaps("default")` is group, version, resource, namespace.
- All calls take a `context`.
- `IsNotFound` and `IsAlreadyExists` are normal situations for a controller.

## Watch

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"time"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	maps := kubernetes.NewForConfigOrDie(config).CoreV1().ConfigMaps("default")
	maps.Delete(ctx, "watched", metav1.DeleteOptions{})

	watcher, err := maps.Watch(ctx, metav1.ListOptions{FieldSelector: "metadata.name=watched"})
	if err != nil {
		log.Fatal(err)
	}
	defer watcher.Stop()

	cm, _ := maps.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: "watched"},
		Data: map[string]string{"v": "1"}}, metav1.CreateOptions{})
	cm.Data["v"] = "2"
	maps.Update(ctx, cm, metav1.UpdateOptions{})
	maps.Delete(ctx, "watched", metav1.DeleteOptions{})

	for range 3 {
		event := <-watcher.ResultChan()
		object := event.Object.(*corev1.ConfigMap)
		fmt.Println(event.Type, object.Name, object.Data["v"])
	}
}
```

```text
ADDED watched 1
MODIFIED watched 2
DELETED watched 2
```

The server sent three events in order. A watch connection can drop at any moment, and resuming it from the right version by hand is a chore — the informer does it.

## Informer

```go
package main

import (
	"context"
	"fmt"
	"log"
	"os"
	"time"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/labels"
	"k8s.io/client-go/informers"
	"k8s.io/client-go/kubernetes"
	"k8s.io/client-go/tools/cache"
	"k8s.io/client-go/tools/clientcmd"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 30*time.Second)
	defer cancel()
	config, err := clientcmd.BuildConfigFromFlags("", os.Getenv("KUBECONFIG"))
	if err != nil {
		log.Fatal(err)
	}
	client := kubernetes.NewForConfigOrDie(config)
	api := client.CoreV1().ConfigMaps("default")
	selector := metav1.ListOptions{LabelSelector: "app=tea-informer"}
	api.DeleteCollection(ctx, metav1.DeleteOptions{}, selector)
	create := func(name string) {
		api.Create(ctx, &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Name: name,
			Labels: map[string]string{"app": "tea-informer"}}}, metav1.CreateOptions{})
	}
	create("before")

	factory := informers.NewSharedInformerFactoryWithOptions(client, 0,
		informers.WithNamespace("default"),
		informers.WithTweakListOptions(func(o *metav1.ListOptions) { o.LabelSelector = selector.LabelSelector }))
	informer := factory.Core().V1().ConfigMaps()

	seen := make(chan string, 10)
	informer.Informer().AddEventHandler(cache.ResourceEventHandlerFuncs{
		AddFunc:    func(obj any) { seen <- "add " + obj.(*corev1.ConfigMap).Name },
		DeleteFunc: func(obj any) { seen <- "delete " + obj.(*corev1.ConfigMap).Name },
	})
	factory.Start(ctx.Done())
	factory.WaitForCacheSync(ctx.Done())
	fmt.Println(<-seen)

	create("after")
	fmt.Println(<-seen)

	// reads go to the local cache, not to the API server
	cached, _ := informer.Lister().ConfigMaps("default").List(labels.Everything())
	fmt.Println("in cache:", len(cached))

	api.Delete(ctx, "before", metav1.DeleteOptions{})
	fmt.Println(<-seen)
}
```

```text
add before
add after
in cache: 2
delete before
```

Walkthrough:

- The first `add` came for an object that already existed: an informer starts with a list.
- `WaitForCacheSync` waits until the cache is filled.
- The `Lister` reads from memory and does not load the server.
- The cache may lag slightly behind the server.

## The work queue

```go
package main

import (
	"errors"
	"fmt"

	"k8s.io/client-go/util/workqueue"
)

func main() {
	queue := workqueue.NewTypedRateLimitingQueue(workqueue.DefaultTypedControllerRateLimiter[string]())
	queue.Add("default/shop")
	queue.Add("default/shop")
	queue.Add("default/shop")
	queue.Add("default/other")
	fmt.Println("queued:", queue.Len())

	attempts := 0
	reconcile := func(key string) error {
		if key == "default/shop" {
			attempts++
			if attempts < 3 {
				return errors.New("not ready")
			}
		}
		return nil
	}

	for done := 0; done < 2; {
		key, shutdown := queue.Get()
		if shutdown {
			return
		}
		if err := reconcile(key); err != nil {
			fmt.Println("retry", key, "after", err)
			queue.AddRateLimited(key) // exponential delay
		} else {
			fmt.Println("done", key, "requeues:", queue.NumRequeues(key))
			queue.Forget(key)
			done++
		}
		queue.Done(key)
	}
	queue.ShutDown()
}
```

```text
queued: 2
retry default/shop after not ready
done default/other requeues: 0
retry default/shop after not ready
done default/shop requeues: 2
```

Walkthrough:

- Three additions of one key became one task.
- `AddRateLimited` returns the key with a growing delay.
- `Forget` resets the counter after success.
- `Done` is mandatory after every `Get`.

## When to use

**An informer is needed** by a long-living process that reacts to changes.

**Not needed** by a one-off utility: `List` is enough.

| Way | Load on the server | Misses |
|---|---|---|
| polling `List` | high | intermediate states possible |
| `Watch` by hand | low | drops handled yourself |
| informer | low, shared cache | reconnection built in |

## Try it yourself

<details>
<summary>Remove the final `maps.Delete` in the watch example. How many events arrive?</summary>


Two: `ADDED` and `MODIFIED`; the three-iteration loop hangs waiting for the third.


</details>

<details>
<summary>What happens if `queue.Done` is not called?</summary>


The key stays in processing: adding it again is postponed and it is not handed out again.


</details>

## Beginner mistakes

- ❌ Changing an object from the cache → ✅ `DeepCopy`.
- ❌ Reading the cache before `WaitForCacheSync` → ✅ wait.
- ❌ Doing work in an event handler → ✅ put the key into the queue.
- ❌ Treating `AlreadyExists` as a failure → ✅ it is normal.

## Summary

- The client is API calls, the informer is a cache and events.
- The queue separates events from processing.
- A key instead of an object forces reading the current state.

**Next:** so far the operator works with built-in objects only. Its own `Shop` type is described in a CRD — [module 03](../03-custom-resources/overview.en.md).

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [client-go](https://pkg.go.dev/k8s.io/client-go)
- [Informers](https://pkg.go.dev/k8s.io/client-go/informers)
- [workqueue](https://pkg.go.dev/k8s.io/client-go/util/workqueue)
