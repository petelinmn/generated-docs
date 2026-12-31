---
title: "06 · Ownership and finalizers: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Ownership and finalizers: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 05](../05-reconcile-patterns/basics.en.md) · **Time:** ~1.5 h

## What this module is about

A shop is deleted. The Deployment and other objects must go with it, and so must a DNS record at an external provider. The cluster can take care of the former; it knows nothing about the record. By the end of the module the reader can:

- assign an owner to a child object;
- hold deletion with a finalizer;
- clean up an external resource and deal with a stuck object.

## Model: two ways to clean up

```mermaid
flowchart TD
  X[kubectl delete teashop] --> F{finalizers?}
  F -->|yes| M[deletionTimestamp set, object stays]
  M --> C[operator cleans up and removes finalizer]
  C --> G
  F -->|no| G[object removed]
  G --> GC[garbage collector removes owned objects]
```

## Setup

The same project and API server as in module 05. Programs run the same way: `go run ./demo`.

## Owner reference

An **owner reference** is a record in a child object's metadata saying whom it belongs to. The owner here is a ConfigMap, so the example does not depend on the CRD:

```go
package main

import (
	"context"
	"errors"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
)

func configMap(namespace, name string) *corev1.ConfigMap {
	return &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Namespace: namespace, Name: name}}
}

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	for _, name := range []string{"shop", "other", "menu"} {
		_ = c.Delete(ctx, configMap("default", name))
	}

	shop := configMap("default", "shop")
	other := configMap("default", "other")
	must(c.Create(ctx, shop))
	must(c.Create(ctx, other))

	menu := configMap("default", "menu")
	must(controllerutil.SetControllerReference(shop, menu, scheme.Scheme))
	must(c.Create(ctx, menu))
	ref := menu.OwnerReferences[0]
	fmt.Println("owner:", ref.Kind, ref.Name, "uid matches:", ref.UID == shop.UID)
	fmt.Println("controller:", *ref.Controller, "blockOwnerDeletion:", *ref.BlockOwnerDeletion)

	err = controllerutil.SetControllerReference(other, menu, scheme.Scheme)
	var owned *controllerutil.AlreadyOwnedError
	fmt.Println("second controller rejected:", errors.As(err, &owned))

	foreign := configMap("kube-system", "menu")
	fmt.Println(controllerutil.SetControllerReference(shop, foreign, scheme.Scheme))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
owner: ConfigMap shop uid matches: true
controller: true blockOwnerDeletion: true
second controller rejected: true
cross-namespace owner references are disallowed, owner's namespace default, obj's namespace kube-system
```

Walkthrough:

- The reference stores not only the name but the `uid`: a new object with the same name does not inherit someone else's children.
- `controller: true`: this owner manages the object; a second such one cannot be set.
- An owner from another namespace is forbidden.

The cluster's **garbage collector** removes objects whose owner is gone. It is a separate controller: the temporary envtest API server does not have it, which is why in module 04 the Deployment stayed after `TeaShop` was deleted.

> ⚠️ Проверить: cascading deletion on a real cluster (kind) was not run here; the behaviour is described from the documentation.

## Finalizer

A **finalizer** is a string in `metadata.finalizers`. While the list is not empty, deletion does not complete: the server only sets `deletionTimestamp`.

```go
package main

import (
	"context"
	"errors"
	"fmt"

	corev1 "k8s.io/api/core/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
)

const finalizer = "shop.example.com/dns"

// dns stands for a system outside the cluster.
type dns struct {
	records map[string]bool
	down    bool
}

func (d *dns) delete(name string) error {
	if d.down {
		return errors.New("dns is unavailable")
	}
	delete(d.records, name) // deleting a missing record is not an error
	return nil
}

func reconcile(ctx context.Context, c client.Client, d *dns, key client.ObjectKey) error {
	var shop corev1.ConfigMap
	if err := c.Get(ctx, key, &shop); err != nil {
		return client.IgnoreNotFound(err)
	}
	if !shop.DeletionTimestamp.IsZero() {
		if !controllerutil.ContainsFinalizer(&shop, finalizer) {
			return nil
		}
		if err := d.delete(shop.Name); err != nil {
			return err
		}
		controllerutil.RemoveFinalizer(&shop, finalizer)
		return c.Update(ctx, &shop)
	}
	if controllerutil.AddFinalizer(&shop, finalizer) {
		if err := c.Update(ctx, &shop); err != nil {
			return err
		}
	}
	d.records[shop.Name] = true
	return nil
}

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	key := client.ObjectKey{Namespace: "default", Name: "tea"}
	shop := &corev1.ConfigMap{ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}}

	var old corev1.ConfigMap
	if c.Get(ctx, key, &old) == nil { // leftovers of a previous run
		old.Finalizers = nil
		must(c.Update(ctx, &old))
		_ = c.Delete(ctx, &old)
	}
	must(c.Create(ctx, shop))

	d := &dns{records: map[string]bool{}}
	must(reconcile(ctx, c, d, key))
	fmt.Println("records:", d.records)

	must(c.Delete(ctx, shop))
	var current corev1.ConfigMap
	must(c.Get(ctx, key, &current))
	fmt.Println("still there, deleting:", !current.DeletionTimestamp.IsZero())

	d.down = true
	fmt.Println("reconcile:", reconcile(ctx, c, d, key))

	d.down = false
	must(reconcile(ctx, c, d, key))
	err = c.Get(ctx, key, &current)
	fmt.Println("records:", d.records, "object gone:", apierrors.IsNotFound(err))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
records: map[tea:true]
still there, deleting: true
reconcile: dns is unavailable
records: map[] object gone: true
```

Walkthrough:

- The finalizer is added **before** the external record is created: otherwise the object may be deleted in between and the record stays forever.
- After `Delete` the object can still be read: that is the signal to start cleaning.
- While DNS is unavailable the pass returns an error, the finalizer stays, the queue retries.
- Deleting a missing record is not an error: the pass can be repeated.
- As soon as the finalizer is removed, the object disappears.

In a real operator this is the same logic inside `Reconcile`, and the finalizer name includes your domain.

## When to use

| Criterion | Owner reference | Finalizer |
|---|---|---|
| who deletes | the cluster | your code |
| works without the operator | yes | no, deletion hangs |
| external resources | no | yes |

## Try it yourself

<details>
<summary>Remove `AddFinalizer` from the second program. What will "still there" print?</summary>


`Get` after `Delete` returns `NotFound` and `must` panics: the object vanished at once and the DNS record stayed.


</details>

<details>
<summary>Swap creating the record and adding the finalizer. When is that dangerous?</summary>


If the operator crashes between the steps and the object is deleted, nobody will clean up.


</details>

## Beginner mistakes

- ❌ Removing the finalizer before cleanup → ✅ after a successful cleanup.
- ❌ Treating "not found" during cleanup as an error → ✅ it is success.
- ❌ A finalizer where an owner reference is enough → ✅ less code, fewer hangs.
- ❌ Deleting the operator before its resources → ✅ resources first.

## Summary

- An owner reference is for cluster objects.
- A finalizer is for everything else.
- Cleanup is idempotent.
- A hanging deletion means a finalizer that was not removed.

**Next:** how to tell the user what is happening with their object: [module 07](../07-status-and-events/overview.en.md).

## Related materials

- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [The first operator](../04-first-operator/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Owners and dependents](https://kubernetes.io/docs/concepts/overview/working-with-objects/owners-dependents/)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
- [Kubebuilder: using finalizers](https://book.kubebuilder.io/reference/using-finalizers.html)
