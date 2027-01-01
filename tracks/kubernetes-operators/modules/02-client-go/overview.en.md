---
title: "02 · client-go"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 02-client-go
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go

🌐 [Русский](overview.ru.md) · **English**

> client-go is the official Go library for the Kubernetes API. A controller is assembled from a client, an informer with a local cache and a queue of keys.

## In short

The module covers the typed client, watch, informer, the work queue and assembles a small controller from them.

## Key ideas

- API errors are recognised with `apierrors` functions.
- An informer keeps a local cache and sends events.
- The queue holds an object's key, not the object.
- The queue merges repeats and delays failures.
- Objects from the cache must not be changed without a copy.

## Minimal example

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

## When to use it and when not

| Task | Tool |
|---|---|
| A script or utility | a client-go client |
| Learning how controllers work | client-go: informer and queue |
| A new operator | controller-runtime and Kubebuilder ([module 04](../04-first-operator/overview.en.md)) |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | clients, watch, informer, work queue |
| [2. Advanced](advanced.en.md) | a controller from parts, conflicts, `dynamic`, the fake client |
| [3. Expert](expert.en.md) | informer internals, resync, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 02-client-go level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 02-client-go level 6` |

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [11 · Performance and high availability (Kubernetes operators)](../11-performance-and-ha/overview.en.md)
