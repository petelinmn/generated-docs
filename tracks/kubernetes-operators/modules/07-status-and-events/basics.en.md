---
title: "07 · Status and events: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Status and events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-first-operator/basics.en.md), [module 05](../05-reconcile-patterns/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The operator from [module 04](../04-first-operator/basics.en.md) writes a single number to the status: `readyReplicas`. If the shop did not open, `0` does not say why: it is still starting, the image is wrong, or the operator lacks permissions. By the end of the module you can:

- describe an object's state with conditions;
- show the cause of a failure in `kubectl get`;
- write events without flooding the cluster.

## The model: a door sign and a shift log

Picture a tea stall. A sign on the door says "Closed, waiting for a delivery". There is always one sign, and it shows how things are now. Inside lies a shift log: "9:00 the seller arrived", "9:20 the tea was delivered". The sign is the status, the log is the events.

```mermaid
flowchart LR
  S[spec: what is wanted] --> R[Reconcile]
  R --> C[status.conditions: state now]
  R --> E[events: what happened]
  C --> K[kubectl get, kubectl wait]
  E --> D[kubectl describe]
```

A **condition** is a status entry about one side of the state. In Kubernetes it has a common shape:

| Field | Example | Purpose |
|---|---|---|
| `type` | `Ready` | what it is about; one type, one entry |
| `status` | `True`, `False`, `Unknown` | the answer to "is it fulfilled" |
| `reason` | `InvalidImage` | the cause in one word, for programs |
| `message` | `tag latest is not allowed…` | an explanation for a human |
| `lastTransitionTime` | a time | when `status` last changed |
| `observedGeneration` | `2` | which version of `spec` the entry refers to |

`Ready` is the conventional name of the main condition: it tells whether the object is ready for use.

## Setup

The `teashop` project from [module 04](../04-first-operator/basics.en.md) and an accessible development cluster. Stop the operator started with `make run`. Save the module's programs to `demo/main.go` inside the project and run `go run ./demo`.

## How a condition changes

Conditions are stored as a list, but you do not edit the list by hand: `meta.SetStatusCondition` does it.

```go
package main

import (
	"fmt"
	"time"

	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
)

func main() {
	var conditions []metav1.Condition
	set := func(status metav1.ConditionStatus, reason string) {
		changed := meta.SetStatusCondition(&conditions, metav1.Condition{
			Type: "Ready", Status: status, Reason: reason,
		})
		c := meta.FindStatusCondition(conditions, "Ready")
		age := time.Since(c.LastTransitionTime.Time).Round(100 * time.Millisecond)
		fmt.Println(c.Status, c.Reason, "changed:", changed, "in this status for:", age)
		time.Sleep(200 * time.Millisecond)
	}
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "Progressing")
	set(metav1.ConditionFalse, "ApplyFailed")
	set(metav1.ConditionTrue, "AllReplicasReady")
	fmt.Println(len(conditions), meta.IsStatusConditionTrue(conditions, "Ready"))
}
```

```text
False Progressing changed: true in this status for: 0s
False Progressing changed: false in this status for: 200ms
False ApplyFailed changed: true in this status for: 400ms
True AllReplicasReady changed: true in this status for: 0s
1 true
```

What happened:

- Second line: the values are the same and `changed` is `false`. There is nothing to write to the cluster.
- Third: the reason changed, but the status is still `False`. The clock keeps running, so it shows how long the shop has not been ready.
- Fourth: the status became `True` and the clock started again.
- The list has one entry: the function found it by `type` and updated it.

## The shop's status

Replace `api/v1/teashop_types.go`:

```go
package v1

import (
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
)

type TeaShopSpec struct {
	// +required
	// +kubebuilder:validation:MinLength=1
	Image string `json:"image"`

	// +optional
	// +kubebuilder:default=2
	// +kubebuilder:validation:Minimum=0
	// +kubebuilder:validation:Maximum=10
	Replicas *int32 `json:"replicas,omitempty"`
}

type TeaShopStatus struct {
	// +optional
	ReadyReplicas int32 `json:"readyReplicas"`

	// +optional
	ObservedGeneration int64 `json:"observedGeneration,omitempty"`

	// +optional
	// +listType=map
	// +listMapKey=type
	Conditions []metav1.Condition `json:"conditions,omitempty"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts
// +kubebuilder:printcolumn:name="Ready",type=string,JSONPath=`.status.conditions[?(@.type=="Ready")].status`
// +kubebuilder:printcolumn:name="Reason",type=string,JSONPath=`.status.conditions[?(@.type=="Ready")].reason`
// +kubebuilder:printcolumn:name="Replicas",type=integer,JSONPath=`.status.readyReplicas`

// TeaShop is one shop of the chain.
type TeaShop struct {
	metav1.TypeMeta `json:",inline"`

	// +optional
	metav1.ObjectMeta `json:"metadata,omitzero"`

	// +required
	Spec TeaShopSpec `json:"spec"`

	// +optional
	Status TeaShopStatus `json:"status,omitzero"`
}

// +kubebuilder:object:root=true

// TeaShopList contains a list of TeaShop.
type TeaShopList struct {
	metav1.TypeMeta `json:",inline"`
	metav1.ListMeta `json:"metadata,omitzero"`
	Items           []TeaShop `json:"items"`
}

func init() {
	SchemeBuilder.Register(func(s *runtime.Scheme) error {
		s.AddKnownTypes(SchemeGroupVersion, &TeaShop{}, &TeaShopList{})
		return nil
	})
}
```

The `listType=map` and `listMapKey=type` markers tell the server that the list is a set of entries keyed by `type`: there cannot be two `Ready` conditions. The three `printcolumn` markers define the `kubectl get` columns.

## An operator that explains

The file `internal/controller/teashop_controller.go`:

```go
package controller

import (
	"context"
	"errors"
	"fmt"
	"strings"

	appsv1 "k8s.io/api/apps/v1"
	corev1 "k8s.io/api/core/v1"
	"k8s.io/apimachinery/pkg/api/equality"
	"k8s.io/apimachinery/pkg/api/meta"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"
	"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"
	"sigs.k8s.io/controller-runtime/pkg/reconcile"

	shopv1 "example.com/teashop/api/v1"
)

// TeaShopReconciler keeps a Deployment for every TeaShop.
type TeaShopReconciler struct {
	client.Client
	Scheme   *runtime.Scheme
	Recorder events.EventRecorder
}

// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
// +kubebuilder:rbac:groups=events.k8s.io,resources=events,verbs=create;patch

func (r *TeaShopReconciler) Reconcile(ctx context.Context, req ctrl.Request) (ctrl.Result, error) {
	var shop shopv1.TeaShop
	if err := r.Get(ctx, req.NamespacedName, &shop); err != nil {
		return ctrl.Result{}, client.IgnoreNotFound(err)
	}
	before := shop.DeepCopy()

	dep, applyErr := r.applyDeployment(ctx, &shop)
	ready := readyCondition(&shop, dep, applyErr)
	changed := meta.SetStatusCondition(&shop.Status.Conditions, ready)
	shop.Status.ObservedGeneration = shop.Generation
	if dep != nil {
		shop.Status.ReadyReplicas = dep.Status.ReadyReplicas
	}

	if !equality.Semantic.DeepEqual(before.Status, shop.Status) {
		if err := r.Status().Patch(ctx, &shop, client.MergeFrom(before)); err != nil {
			return ctrl.Result{}, errors.Join(applyErr, err)
		}
	}
	if changed {
		kind := corev1.EventTypeNormal
		if applyErr != nil {
			kind = corev1.EventTypeWarning
		}
		r.Recorder.Eventf(&shop, nil, kind, ready.Reason, "Reconcile", "%s", ready.Message)
	}
	return ctrl.Result{}, applyErr
}

var errLatestTag = errors.New("tag latest is not allowed, use an exact version")

func (r *TeaShopReconciler) applyDeployment(ctx context.Context, shop *shopv1.TeaShop) (*appsv1.Deployment, error) {
	if strings.HasSuffix(shop.Spec.Image, ":latest") {
		return nil, reconcile.TerminalError(errLatestTag) // a retry cannot help
	}
	dep := &appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
	_, err := controllerutil.CreateOrUpdate(ctx, r.Client, dep, func() error {
		labels := map[string]string{"app": shop.Name}
		if dep.CreationTimestamp.IsZero() {
			dep.Spec.Selector = &metav1.LabelSelector{MatchLabels: labels}
		}
		dep.Spec.Replicas = shop.Spec.Replicas
		dep.Spec.Template.Labels = labels
		if len(dep.Spec.Template.Spec.Containers) == 0 {
			dep.Spec.Template.Spec.Containers = []corev1.Container{{Name: "web"}}
		}
		dep.Spec.Template.Spec.Containers[0].Image = shop.Spec.Image
		return controllerutil.SetControllerReference(shop, dep, r.Scheme)
	})
	return dep, err
}

func readyCondition(shop *shopv1.TeaShop, dep *appsv1.Deployment, err error) metav1.Condition {
	c := metav1.Condition{
		Type:               "Ready",
		Status:             metav1.ConditionFalse,
		ObservedGeneration: shop.Generation,
	}
	switch {
	case errors.Is(err, errLatestTag):
		c.Reason, c.Message = "InvalidImage", errLatestTag.Error()
	case err != nil:
		c.Reason, c.Message = "ApplyFailed", err.Error()
	case dep.Status.ObservedGeneration < dep.Generation || dep.Status.ReadyReplicas < *dep.Spec.Replicas:
		c.Reason = "Progressing"
		c.Message = fmt.Sprintf("%d of %d replicas are ready", dep.Status.ReadyReplicas, *dep.Spec.Replicas)
	default:
		c.Status, c.Reason, c.Message = metav1.ConditionTrue, "AllReplicasReady", "the shop is open"
	}
	return c
}

// SetupWithManager sets up the controller with the Manager.
func (r *TeaShopReconciler) SetupWithManager(mgr ctrl.Manager) error {
	return ctrl.NewControllerManagedBy(mgr).
		For(&shopv1.TeaShop{}).
		Owns(&appsv1.Deployment{}).
		Named("teashop").
		Complete(r)
}
```

The order inside `Reconcile` matters:

1. The work is moved to `applyDeployment`; its error does not end the pass at once.
2. `readyCondition` turns the outcome into a condition. An error becomes a condition too, otherwise the user never learns about it.
3. The status is written only if it changed. Otherwise the write would cause an event, the event a new pass, and so on forever.
4. An event is sent when the condition has changed.
5. The original error is returned at the end: the queue uses it to decide whether to retry ([module 05](../05-reconcile-patterns/basics.en.md)).

The `latest` tag is forbidden here by a rule of the shop chain. A retry cannot fix such an error, so it is wrapped in `reconcile.TerminalError`: the pass is repeated only after the object changes.

`Recorder` sends events. The manager creates it; add a line to `cmd/main.go`:

```go
if err := (&controller.TeaShopReconciler{
	Client:   mgr.GetClient(),
	Scheme:   mgr.GetScheme(),
	Recorder: mgr.GetEventRecorder("teashop"),
}).SetupWithManager(mgr); err != nil {
```

Update the generated code and the CRD (or run `make generate manifests install`):

```bash
controller-gen object crd rbac:roleName=manager-role paths=./api/v1 paths=./internal/controller output:crd:artifacts:config=config/crd/bases
kubectl apply -f config/crd/bases
kubectl wait --for=condition=Established crd/teashops.shop.example.com
```

```text
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com configured
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com condition met
```

## The life of one shop

The program calls `Reconcile` directly and prints the condition after each step. Events go to `FakeRecorder`, a stand-in sender for tests. The program itself plays the readiness of Pods: it writes the Deployment's status.

```go
package main

import (
	"context"
	"fmt"

	appsv1 "k8s.io/api/apps/v1"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	"k8s.io/client-go/tools/events"
	ctrl "sigs.k8s.io/controller-runtime"
	"sigs.k8s.io/controller-runtime/pkg/client"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx := context.Background()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	c, err := client.New(ctrl.GetConfigOrDie(), client.Options{Scheme: scheme})
	must(err)

	key := client.ObjectKey{Namespace: "default", Name: "status"}
	metadata := metav1.ObjectMeta{Namespace: key.Namespace, Name: key.Name}
	_ = c.Delete(ctx, &appsv1.Deployment{ObjectMeta: metadata})
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:1.0"}}))

	recorder := events.NewFakeRecorder(10)
	r := &controller.TeaShopReconciler{Client: c, Scheme: scheme, Recorder: recorder}
	var shop shopv1.TeaShop
	pass := func(title string) {
		_, err := r.Reconcile(ctx, ctrl.Request{NamespacedName: key})
		must(c.Get(ctx, key, &shop))
		ready := shop.Status.Conditions[0]
		fmt.Printf("%s: Ready=%s %s (%s)\n", title, ready.Status, ready.Reason, ready.Message)
		fmt.Printf("  generation %d, observed %d, error: %v\n",
			shop.Generation, shop.Status.ObservedGeneration, err)
		select {
		case event := <-recorder.Events:
			fmt.Println("  event:", event)
		default:
			fmt.Println("  no event")
		}
	}

	pass("created")
	pass("repeated")

	var dep appsv1.Deployment // play the part of the Deployment controller
	must(c.Get(ctx, key, &dep))
	dep.Status.ObservedGeneration = dep.Generation
	dep.Status.Replicas, dep.Status.ReadyReplicas = 2, 2
	must(c.Status().Update(ctx, &dep))
	pass("pods are up")

	shop.Spec.Image = "tea-shop:latest"
	must(c.Update(ctx, &shop))
	pass("bad image")
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```text
created: Ready=False Progressing (0 of 2 replicas are ready)
  generation 1, observed 1, error: <nil>
  event: Normal Progressing 0 of 2 replicas are ready
repeated: Ready=False Progressing (0 of 2 replicas are ready)
  generation 1, observed 1, error: <nil>
  no event
pods are up: Ready=True AllReplicasReady (the shop is open)
  generation 1, observed 1, error: <nil>
  event: Normal AllReplicasReady the shop is open
bad image: Ready=False InvalidImage (tag latest is not allowed, use an exact version)
  generation 2, observed 2, error: terminal error: tag latest is not allowed, use an exact version
  event: Warning InvalidImage tag latest is not allowed, use an exact version
```

What happened:

- Right after creation the shop is not ready, and the message says how many replicas are missing.
- The repeated pass did not change the condition, so there is no event.
- Once the replicas are ready, `Ready` becomes `True`.
- With the `latest` tag the object's generation became `2`, and so did `observedGeneration`: the status refers to the new `spec`. The previous Deployment keeps running.

If `observedGeneration` is less than `metadata.generation`, the operator has not seen the last change yet, and it is too early to trust the status.

## What the user sees

```bash
kubectl get teashop status
kubectl wait --for=condition=Ready teashop/status --timeout=2s || echo "exit code $?"
kubectl get teashop status -o jsonpath='{.status.conditions[0].message}{"\n"}'
```

```text
NAME     READY   REASON         REPLICAS
status   False   InvalidImage   2
error: timed out waiting for the condition on teashops/status
exit code 1
tag latest is not allowed, use an exact version
```

The cause is visible right in `kubectl get`. `kubectl wait` waits for a condition and suits deployment scripts: a non-zero code stops the script.

## Events

An event is a separate Kubernetes object with a type (`Normal` or `Warning`), a reason and a text. This program runs a real manager for five seconds:

```go
package main

import (
	"context"
	"time"

	"github.com/go-logr/logr"
	metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"
	"k8s.io/apimachinery/pkg/runtime"
	clientgoscheme "k8s.io/client-go/kubernetes/scheme"
	ctrl "sigs.k8s.io/controller-runtime"
	metricsserver "sigs.k8s.io/controller-runtime/pkg/metrics/server"

	shopv1 "example.com/teashop/api/v1"
	"example.com/teashop/internal/controller"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 5*time.Second)
	defer cancel()
	scheme := runtime.NewScheme()
	must(clientgoscheme.AddToScheme(scheme))
	must(shopv1.AddToScheme(scheme))
	mgr, err := ctrl.NewManager(ctrl.GetConfigOrDie(), ctrl.Options{
		Scheme: scheme, Logger: logr.Discard(), Metrics: metricsserver.Options{BindAddress: "0"},
	})
	must(err)
	must((&controller.TeaShopReconciler{
		Client: mgr.GetClient(), Scheme: scheme, Recorder: mgr.GetEventRecorder("teashop"),
	}).SetupWithManager(mgr))

	c := mgr.GetClient()
	metadata := metav1.ObjectMeta{Namespace: "default", Name: "events"}
	_ = c.Delete(ctx, &shopv1.TeaShop{ObjectMeta: metadata})
	must(c.Create(ctx, &shopv1.TeaShop{ObjectMeta: metadata, Spec: shopv1.TeaShopSpec{Image: "tea-shop:latest"}}))
	must(mgr.Start(ctx))
}

func must(err error) {
	if err != nil {
		panic(err)
	}
}
```

```bash
kubectl get events --field-selector involvedObject.name=events -o custom-columns=TYPE:.type,REASON:.reason,MESSAGE:.message,FROM:.reportingComponent | uniq
```

```text
TYPE      REASON         MESSAGE                                           FROM
Warning   InvalidImage   tag latest is not allowed, use an exact version   teashop
```

`kubectl describe teashop events` shows the same lines in its `Events` section. Events do not live long: by default the server removes them after an hour. So no logic may depend on them; that is what the status is for.

## When to use it

| Way | Fits | Does not fit |
|---|---|---|
| condition | a state somebody waits for | a history of changes |
| event | a notable step or failure | every pass, long storage |
| log | debugging the operator itself | messages to the resource's user |
| metric | charts and alerts ([observability in Kubernetes](../../../kubernetes/modules/16-observability/overview.en.md)) | the cause of one object's failure |
| `phase` field | old APIs | new APIs: one word cannot describe several sides at once |

## Try it yourself

1. Send the event without checking `changed` and call `Reconcile` three times. What changes?

<details>
<summary>Answer</summary>


Every pass writes an event. In a cluster equal events are merged into a series, but the list is still noisy and the requests load the server.


</details>

2. The `spec` has `replicas: 0`. What is the condition once the Deployment has been processed?

<details>
<summary>Answer</summary>


`Ready=True`: there are `0` ready replicas and `0` are wanted, so `ReadyReplicas < Replicas` is false. If a closed shop must not count as ready, add a separate reason.


</details>

3. Remove the `err != nil` branch from `readyCondition`. What happens when creating the Deployment fails?

<details>
<summary>Answer</summary>


The function reads fields of an object the server did not accept: the condition reports `Progressing`, and the real cause stays only in the log.


</details>

## Beginner mistakes

- ❌ Return an error without writing it to the status → ✅ the condition first, then `return err`.
- ❌ A `Message` with a time or a random identifier → ✅ the same situation gives the same text, otherwise the status changes on every pass.
- ❌ The reason `Error: cannot pull image` → ✅ `reason` is one word such as `ImagePullFailed`; the explanation goes to `message`.
- ❌ Put a secret into a message → ✅ many people read statuses and events; write the name of the `Secret`, not its content.

## Summary

- A condition describes the state now, an event describes an occurrence.
- `SetStatusCondition` keeps track of the transition time.
- `observedGeneration` ties the status to a version of `spec`.
- The status is written only when it changes.
- A user's mistake is visible in `kubectl get`.

## Next

The operator creates a Deployment, changes the status and writes events. All of this needs permissions, and excess permissions are dangerous. How to grant exactly what is needed is covered in [module 08](../08-rbac-and-security/overview.en.md).

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Observability in Kubernetes](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [API conventions: typical status properties](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api-conventions.md#typical-status-properties)
- [meta.SetStatusCondition](https://pkg.go.dev/k8s.io/apimachinery/pkg/api/meta#SetStatusCondition)
- [Event v1](https://kubernetes.io/docs/reference/kubernetes-api/cluster-resources/event-v1/)
