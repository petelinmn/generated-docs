---
title: "Exercises: 09 · Testing operators"
lang: en
track: kubernetes-operators
kind: module
doc: exercises
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# Exercises: 09 · Testing operators

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. A repeated pass

**Task:** write a fake client test: the second `Reconcile` does not change the Deployment.

<details>
<summary>Hint</summary>


Compare `ResourceVersion` before and after.


</details>

<details>
<summary>Solution</summary>


```go
package controller

import (
	"context"
	"testing"

	appsv1 "k8s.io/api/apps/v1"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client/fake"

	shopv1 "example.com/teashop/api/v1"
)

func TestSecondPassChangesNothing(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		Build()
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}

	var versions [2]string
	for i := range versions {
		if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err != nil {
			t.Fatal(err)
		}
		var dep appsv1.Deployment
		if err := c.Get(ctx, key, &dep); err != nil {
			t.Fatal(err)
		}
		versions[i] = dep.ResourceVersion
	}
	if versions[0] != versions[1] {
		t.Errorf("the deployment was rewritten: %v", versions)
	}
}
```

```bash
go test ./internal/controller -run TestSecondPass -v
```

```text
--- PASS: TestSecondPassChangesNothing
PASS
ok  	example.com/teashop/internal/controller
```


</details>

## 2. A failed status write

**Task:** writing the status fails once. What must be the result after the second pass, and how to check it?

<details>
<summary>Hint</summary>


`interceptor.Funcs` has a `SubResourcePatch` function.


</details>

<details>
<summary>Solution</summary>


The first pass returns an error, the second writes the condition. Keep a counter in the interceptor: return an error on the first `SubResourcePatch` call, later call `c.SubResource(subResourceName).Patch(…)`. Check that the first `Reconcile` returned an error, the second did not, and the status has `Ready`.


</details>

## 3. The level of a test

**Task:** choose a level: a) the `InvalidImage` reason for the `latest` tag; b) the operator notices a deleted Deployment and creates it again; c) the image does not run as root.

<details>
<summary>Solution</summary>


a) a function test or the fake client; b) envtest: what matters is that `Owns` noticed the deletion; c) a kind cluster with the `restricted` profile: the node checks the container's user.


</details>
