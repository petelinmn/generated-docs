---
title: "05 · Reconcile patterns: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Reconcile patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## Server-side apply

**Server-side apply** (SSA): the client sends only the fields it is responsible for, and the server records their owner in `managedFields`.

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	appsac "k8s.io/client-go/applyconfigurations/apps/v1"
	coreac "k8s.io/client-go/applyconfigurations/core/v1"
	metaac "k8s.io/client-go/applyconfigurations/meta/v1"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
)

func desired(image string) *appsac.DeploymentApplyConfiguration {
	labels := map[string]string{"app": "ssa"}
	return appsac.Deployment("ssa", "default").WithSpec(appsac.DeploymentSpec().
		WithSelector(metaac.LabelSelector().WithMatchLabels(labels)).
		WithTemplate(coreac.PodTemplateSpec().WithLabels(labels).WithSpec(coreac.PodSpec().
			WithContainers(coreac.Container().WithName("web").WithImage(image)))))
}

func main() {
	ctx := context.Background()
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{})
	must(err)
	key := client.ObjectKey{Namespace: "default", Name: "ssa"}
	_ = c.Delete(ctx, &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}})

	must(c.Apply(ctx, desired("tea-shop:1.0"), client.FieldOwner("teashop"), client.ForceOwnership))

	var dep appsv1.Deployment
	must(c.Get(ctx, key, &dep))
	before := dep.DeepCopy()
	five := int32(5)
	dep.Spec.Replicas = &five
	must(c.Patch(ctx, &dep, client.MergeFrom(before), client.FieldOwner("autoscaler")))

	must(c.Apply(ctx, desired("tea-shop:2.0"), client.FieldOwner("teashop"), client.ForceOwnership))
	must(c.Get(ctx, key, &dep))
	fmt.Println("replicas:", *dep.Spec.Replicas, "image:", dep.Spec.Template.Spec.Containers[0].Image)
	for _, f := range dep.ManagedFields {
		fmt.Println(f.Manager, f.Operation)
	}
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
replicas: 5 image: tea-shop:2.0
teashop Apply
autoscaler Update
```

The operator did not mention `replicas`, so the number set by the "autoscaler" survived the image update. `ForceOwnership` takes conflicting fields over. Put into an apply only what you really manage.

## Predicates

A **predicate** decides whether an event is queued:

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

`generation` grows when `spec` changes, not `status` ([module 03](../03-custom-resources/basics.en.md)). It is attached as `For(&shopv1.TeaShop{}, builder.WithPredicates(predicate.GenerationChangedPredicate{}))`. Such a predicate must not be put on child objects whose `status` you need.

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)

## Sources

- [Server-Side Apply](https://kubernetes.io/docs/reference/using-api/server-side-apply/)
- [predicate](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/predicate)
