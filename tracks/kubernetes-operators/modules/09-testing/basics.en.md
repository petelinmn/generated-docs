---
title: "09 · Testing operators: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [kubernetes, operator, testing, envtest, fake-client]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 09 · Testing operators: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 07](../07-status-and-events/basics.en.md), [testing in Go](../../../golang/modules/07-testing/basics.en.md) · **Time:** ~1.5 h

## What this module is about

So far the operator was checked by hand: create a shop, look at the output. That does not catch a bug that appears a month later when a neighbouring function is changed. By the end of the module you can:

- test the operator's decisions without a cluster;
- play an API server failure;
- run the operator against a real API server inside `go test`.

## The model: rehearsing the opening

The opening of a tea stall is rehearsed in parts. The recipe is tested in the kitchen. Service is tested in an empty room with stand-in guests. And once there is a real trial day.

```mermaid
flowchart TB
  E[kind: a whole cluster, minutes] --> N[envtest: a real API server, seconds]
  N --> F[fake client: objects in memory, milliseconds]
  F --> P[pure functions: no API at all]
```

| Level | What is real | What is missing |
|---|---|---|
| a function | your logic | the API |
| fake client | `Reconcile` | schema validation, defaults, watching |
| envtest | API server, etcd, CRD, watching | nodes, built-in controllers, running Pods |
| kind | everything | — |

Most tests live at the bottom: they are fast and point exactly at the mistake.

## Setup

The `teashop` project after [module 07](../07-status-and-events/basics.en.md). The `teashop_controller_test.go` test created by Kubebuilder expects an empty `spec` and the Ginkgo library; delete it and `suite_test.go`, the files below replace them. On Windows envtest needs controller-runtime 0.25.3 or later: `go get sigs.k8s.io/controller-runtime@v0.25.3`.

## A decision as a function

In module 07 the choice of a condition was moved to `readyCondition`. It needs no cluster. The file `internal/controller/condition_test.go`:

```go
package controller

import (
	"errors"
	"testing"

	appsv1 "k8s.io/api/apps/v1"

	shopv1 "example.com/teashop/api/v1"
)

func TestReadyCondition(t *testing.T) {
	deployment := func(want, ready int32) *appsv1.Deployment {
		dep := &appsv1.Deployment{}
		dep.Spec.Replicas = &want
		dep.Status.ReadyReplicas = ready
		return dep
	}
	tests := []struct {
		name   string
		dep    *appsv1.Deployment
		err    error
		status string
		reason string
	}{
		{"all ready", deployment(2, 2), nil, "True", "AllReplicasReady"},
		{"one missing", deployment(2, 1), nil, "False", "Progressing"},
		{"bad image", nil, errLatestTag, "False", "InvalidImage"},
		{"server error", nil, errors.New("timeout"), "False", "ApplyFailed"},
	}
	for _, tt := range tests {
		t.Run(tt.name, func(t *testing.T) {
			c := readyCondition(&shopv1.TeaShop{}, tt.dep, tt.err)
			if string(c.Status) != tt.status || c.Reason != tt.reason {
				t.Errorf("got %s %s, want %s %s", c.Status, c.Reason, tt.status, tt.reason)
			}
		})
	}
}
```

```bash
go test ./internal/controller -run TestReadyCondition -v
```

```text
--- PASS: TestReadyCondition
    --- PASS: TestReadyCondition/all_ready
    --- PASS: TestReadyCondition/one_missing
    --- PASS: TestReadyCondition/bad_image
    --- PASS: TestReadyCondition/server_error
PASS
ok  	example.com/teashop/internal/controller
```

A new cause of failure is a new table row. If testing a function takes creating ten objects, the decision should be separated from the API requests.

## Reconcile with the fake client

The **fake client** implements the same `client.Client` interface but keeps objects in memory. The file `internal/controller/fake_test.go`:

```go
package controller

import (
	"context"
	"errors"
	"strings"
	"testing"

	appsv1 "k8s.io/api/apps/v1"
	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/client/fake"
	"sigs.k8s.io/controller-runtime/pkg/client/interceptor"

	shopv1 "example.com/teashop/api/v1"
)

var key = client.ObjectKey{Namespace: "default", Name: "main"}

func newShop(image string, replicas int32) *shopv1.TeaShop {
	return &shopv1.TeaShop{
		ObjectMeta: metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name},
		Spec:       shopv1.TeaShopSpec{Image: image, Replicas: &replicas},
	}
}

func newScheme(t *testing.T) *runtime.Scheme {
	t.Helper()
	scheme := runtime.NewScheme()
	if err := errors.Join(clientgoscheme.AddToScheme(scheme), shopv1.AddToScheme(scheme)); err != nil {
		t.Fatal(err)
	}
	return scheme
}

func TestReconcileCreatesDeployment(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		Build()
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: events.NewFakeRecorder(10)}

	if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err != nil {
		t.Fatal(err)
	}

	var dep appsv1.Deployment
	if err := c.Get(ctx, key, &dep); err != nil {
		t.Fatal(err)
	}
	if *dep.Spec.Replicas != 3 || dep.Spec.Template.Spec.Containers[0].Image != "tea-shop:1.0" {
		t.Errorf("unexpected spec: %+v", dep.Spec)
	}
	if owner := metav1.GetControllerOf(&dep); owner == nil || owner.Name != "main" {
		t.Errorf("unexpected owner: %v", owner)
	}
}

func TestReconcileReportsFailure(t *testing.T) {
	ctx := context.Background()
	scheme := newScheme(t)
	c := fake.NewClientBuilder().
		WithScheme(scheme).
		WithObjects(newShop("tea-shop:1.0", 3)).
		WithStatusSubresource(&shopv1.TeaShop{}).
		WithInterceptorFuncs(interceptor.Funcs{
			Create: func(ctx context.Context, c client.WithWatch, obj client.Object, opts ...client.CreateOption) error {
				if _, ok := obj.(*appsv1.Deployment); ok {
					return errors.New("quota exceeded")
				}
				return c.Create(ctx, obj, opts...)
			},
		}).
		Build()
	recorder := events.NewFakeRecorder(10)
	r := &TeaShopReconciler{Client: c, Scheme: scheme, Recorder: recorder}

	if _, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key}); err == nil {
		t.Fatal("the error must reach the queue")
	}

	var shop shopv1.TeaShop
	if err := c.Get(ctx, key, &shop); err != nil {
		t.Fatal(err)
	}
	ready := meta.FindStatusCondition(shop.Status.Conditions, "Ready")
	if ready == nil || ready.Reason != "ApplyFailed" {
		t.Errorf("unexpected condition: %+v", ready)
	}
	if event := <-recorder.Events; !strings.Contains(event, "Warning ApplyFailed") {
		t.Errorf("unexpected event: %s", event)
	}
}
```

```bash
go test ./internal/controller -run TestReconcile -v
```

```text
--- PASS: TestReconcileCreatesDeployment
--- PASS: TestReconcileReportsFailure
PASS
ok  	example.com/teashop/internal/controller
```

What happened:

- `WithObjects` sets the initial state of the cluster, and the test compares the final one. The order of requests is not checked: you can change it without breaking tests.
- `WithStatusSubresource` is required: without it writing the status ends with a `not found` error.
- The second test replaces the creation of the Deployment through `interceptor.Funcs`. On a real server you would wait long for such a failure.
- Everything the user sees is checked: the error reached the queue, the cause is in the condition, the event was sent.

## What the fake client does not know

The same requests to the fake client and to the server:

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
	"sigs.k8s.io/controller-runtime/pkg/client/fake"

	shopv1 "example.com/teashop/api/v1"
)

func main() {
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	server, err := client.New(ctrl.GetConfigOrDie(), client.Options{Scheme: scheme})
	must(err)
	compare("fake", fake.NewClientBuilder().WithScheme(scheme).Build())
	compare("server", server)
}

func compare(name string, c client.Client) {
	ctx := context.Background()
	metadata := metav1.ObjectMeta{Namespace: "default", Name: "limits"}
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})

	shop := &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}
	must(c.Create(ctx, shop))
	fmt.Println(name, "default replicas set:", shop.Spec.Replicas != nil, "uid set:", shop.UID != "")

	empty := &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Namespace: "default", Name: "empty"}}
	fmt.Println(name, "accepts an empty Deployment:", c.Create(ctx, empty) == nil)
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
fake default replicas set: false uid set: false
fake accepts an empty Deployment: true
server default replicas set: true uid set: true
server accepts an empty Deployment: false
```

The fake client did not read `default` and `minLength` from the CRD and accepted a Deployment without containers. An operator that passed such tests can still fail in a cluster. Hence the next level.

## A real API server: envtest

**envtest** is a controller-runtime package that runs two processes on your machine: `etcd` and `kube-apiserver`. `setup-envtest` downloads the programs:

```bash
go install sigs.k8s.io/controller-runtime/tools/setup-envtest@release-0.25
export KUBEBUILDER_ASSETS="$(setup-envtest use 1.38 -p path)"
```

The file `internal/controller/envtest_test.go`:

```go
package controller

import (
	"context"
	"os"
	"path/filepath"
	"testing"
	"time"

	"github.com/go-logr/logr"
	appsv1 "k8s.io/api/apps/v1"
	apierrors "k8s.io/apimachinery/pkg/api/errors"
	"k8s.io/apimachinery/pkg/api/meta"
	"k8s.io/apimachinery/pkg/util/wait"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/envtest"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"
)

// startOperator runs a real API server and the operator until the test ends.
func startOperator(t *testing.T) client.Client {
	t.Helper()
	if os.Getenv("KUBEBUILDER_ASSETS") == "" {
		t.Skip("KUBEBUILDER_ASSETS is not set")
	}
	env := &envtest.Environment{
		CRDDirectoryPaths:     []string{filepath.Join("..", "..", "config", "crd", "bases")},
		ErrorIfCRDPathMissing: true,
	}
	cfg, err := env.Start()
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { _ = env.Stop() })

	scheme := newScheme(t)
	mgr, err := ctrl.NewManager(cfg, ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	if err != nil {
		t.Fatal(err)
	}
	r := &TeaShopReconciler{Client: mgr.GetClient(), Scheme: scheme, Recorder: mgr.GetEventRecorder("teashop")}
	if err := r.SetupWithManager(mgr); err != nil {
		t.Fatal(err)
	}
	ctx, cancel := context.WithCancel(context.Background())
	stopped := make(chan struct{})
	go func() {
		defer close(stopped)
		if err := mgr.Start(ctx); err != nil {
			t.Error(err)
		}
	}()
	t.Cleanup(func() { cancel(); <-stopped }) // before env.Stop: cleanups run in reverse order

	c, err := client.New(cfg, client.Options{Scheme: scheme}) // reads past the cache
	if err != nil {
		t.Fatal(err)
	}
	return c
}

func eventually(t *testing.T, what string, check func(ctx context.Context) (bool, error)) {
	t.Helper()
	err := wait.PollUntilContextTimeout(context.Background(), 100*time.Millisecond, 10*time.Second, true, check)
	if err != nil {
		t.Fatalf("%s: %v", what, err)
	}
}

func TestOperator(t *testing.T) {
	ctx := context.Background()
	c := startOperator(t)

	t.Run("schema rejects 99 replicas", func(t *testing.T) {
		if err := c.Create(ctx, newShop("tea-shop:1.0", 99)); !apierrors.IsInvalid(err) {
			t.Fatalf("got %v, want Invalid", err)
		}
	})

	t.Run("deployment follows the shop", func(t *testing.T) {
		shop := newShop("tea-shop:1.0", 2)
		if err := c.Create(ctx, shop); err != nil {
			t.Fatal(err)
		}
		var dep appsv1.Deployment
		eventually(t, "deployment", func(ctx context.Context) (bool, error) {
			err := c.Get(ctx, key, &dep)
			return err == nil, client.IgnoreNotFound(err)
		})

		dep.Status.ObservedGeneration = dep.Generation // no Deployment controller here
		dep.Status.Replicas, dep.Status.ReadyReplicas = 2, 2
		if err := c.Status().Update(ctx, &dep); err != nil {
			t.Fatal(err)
		}
		eventually(t, "Ready=True", func(ctx context.Context) (bool, error) {
			err := c.Get(ctx, key, shop)
			return meta.IsStatusConditionTrue(shop.Status.Conditions, "Ready"), err
		})
	})
}
```

```bash
go test ./internal/controller -run TestOperator -v
```

```text
--- PASS: TestOperator
    --- PASS: TestOperator/schema_rejects_99_replicas
    --- PASS: TestOperator/deployment_follows_the_shop
PASS
ok  	example.com/teashop/internal/controller
```

What happened:

- One server is started for the whole test: the start takes several seconds.
- The first check proves that the `Maximum=10` limit really is in the CRD.
- In the second one nobody calls `Reconcile`: the manager runs it on an event, as in a cluster.
- The manager works in parallel with the test, so the result is awaited by polling (`eventually`), not with `time.Sleep`.
- envtest has no Deployment controller. The test plays its part and writes the status itself.

## A check in kind

The built image, the permissions and the start of the Pod are tested only by a cluster. Kubebuilder creates the `test/e2e` folder and a command for that:

```bash
make test-e2e   # creates a kind cluster, builds the image, deploys the operator, deletes the cluster
```

A few scenarios are enough: the operator started, a shop became `Ready`, an upgrade went through.

> ⚠️ Verify: `make test-e2e` was not run, it needs Docker and a kind cluster.

## When to use it

| Tool | Fits | Does not fit |
|---|---|---|
| a function test | calculations and choices | interaction with the API |
| fake client | branches, failures | checking the CRD, permissions, watching |
| envtest | the schema, the flow of events, webhooks | behaviour of Pods, garbage collection |
| kind | acceptance before a release | every file save |
| a shared development cluster | a manual demonstration | automated tests: other people's objects interfere |

## Try it yourself

1. Remove `WithStatusSubresource`. What does the test show?

<details>
<summary>Answer</summary>


`Reconcile` returns `teashops.shop.example.com "main" not found` when writing the status: the client does not know that the type has the subresource.


</details>

2. Delete the `Maximum=10` marker and run `make manifests test`. Which level notices?

<details>
<summary>Answer</summary>


Only envtest: the shop with 99 replicas is created and the subtest `schema rejects 99 replicas` fails.


</details>

3. Run the tests without `KUBEBUILDER_ASSETS`. What happens?

<details>
<summary>Answer</summary>


`TestOperator` is skipped, the rest pass. In CI such a skip is dangerous: check that the variable is set.


</details>

## Beginner mistakes

- ❌ `time.Sleep(5 * time.Second)` before a check → ✅ polling with a timeout: faster and more reliable.
- ❌ Waiting for ready Pods in envtest → ✅ write the Deployment's status yourself.
- ❌ Checking that `Update` was called → ✅ check the final state of the objects.
- ❌ Reading the test shop with the manager's client → ✅ a separate client: the manager's cache lags behind.

## Summary

- A pure function is tested with a table of cases.
- The fake client is good for branches and failures but does not know the schema.
- envtest tests the CRD and the flow of events on a real API server.
- envtest has no built-in controllers or nodes.
- A kind cluster is for a few acceptance scenarios.

## Next

The CRD schema filters out wrong numbers but cannot check a rule that needs code, and it does not translate an old object version into a new one. Webhooks do that, see [module 10](../10-webhooks/overview.en.md).

## Related materials

- [Status and events](../07-status-and-events/overview.en.md)
- [RBAC and security](../08-rbac-and-security/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)

## Sources

- [Writing controller tests](https://book.kubebuilder.io/cronjob-tutorial/writing-tests.html)
- [fake client](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/client/fake)
- [Configuring envtest](https://book.kubebuilder.io/reference/envtest.html)
