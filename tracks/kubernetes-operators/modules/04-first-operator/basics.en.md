---
title: "04 · The first operator: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · The first operator: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-custom-resources/basics.en.md), [module 02](../02-client-go/basics.en.md) · **Time:** ~2 h

## What this module is about

A [CRD](../03-custom-resources/basics.en.md) stores a "shop" object but starts nothing by itself. The "Tea Stall" needs a working site to appear from a `TeaShop` object and to stay as described. A controller does that. By the end of the module the reader can:

- create a Kubebuilder project;
- describe a resource with Go types;
- write a `Reconcile` that creates a Deployment;
- run the operator and check it.

## Model: compare and fix

```mermaid
flowchart LR
  T[TeaShop: replicas 3] --> R[Reconcile]
  D[Deployment] --> R
  R -->|create or update| D
  R -->|readyReplicas| T
```

**Reconciliation** is comparing what is wanted with what exists and fixing the difference. The function is not told "what happened": only the object name. So it works the same after creation, an edit, outside interference and a restart.

## Setup

You need Go and `kubectl`; the cluster is [kind](../../../kubernetes/overview.en.md).

```bash
go install sigs.k8s.io/kubebuilder/v4@v4.16.0
mkdir teashop && cd teashop
kubebuilder init --domain example.com --repo example.com/teashop
kubebuilder create api --group shop --version v1 --kind TeaShop --resource --controller
```

> Kubebuilder officially supports Linux and macOS. On Windows 4.16 installed and created the project, but prints `host not supported: windows` while looking for external plugins, and `create api` without `make` ends with an error after creating the files; `--make=false` avoids it.

What appeared:

| Path | What is there |
|---|---|
| `api/v1/teashop_types.go` | resource types |
| `internal/controller/teashop_controller.go` | `Reconcile` |
| `cmd/main.go` | manager startup |
| `config/` | CRD, RBAC, the operator's own Deployment |

## Types

In `teashop_types.go` replace `Spec` and `Status` and add markers above `TeaShop`:

```go
// TeaShopSpec defines the desired state of TeaShop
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

// TeaShopStatus defines the observed state of TeaShop.
type TeaShopStatus struct {
	// +optional
	ReadyReplicas int32 `json:"readyReplicas"`
}

// +kubebuilder:object:root=true
// +kubebuilder:subresource:status
// +kubebuilder:resource:shortName=ts
// +kubebuilder:printcolumn:name="Ready",type=integer,JSONPath=`.status.readyReplicas`
// type TeaShop struct { ... }  stays as generated
```

A **marker** is a `// +kubebuilder:...` comment read by the `controller-gen` generator: schema checks, defaults and columns come from it.

## Reconcile

In `teashop_controller.go`:

```go
func (r *TeaShopReconciler) Reconcile(ctx context.Context, req ctrl.Request) (ctrl.Result, error) {
	log := logf.FromContext(ctx)

	var shop shopv1.TeaShop
	if err := r.Get(ctx, req.NamespacedName, &shop); err != nil {
		return ctrl.Result{}, client.IgnoreNotFound(err)
	}

	dep := appsv1.Deployment{ObjectMeta: metav1.ObjectMeta{Name: shop.Name, Namespace: shop.Namespace}}
	op, err := controllerutil.CreateOrUpdate(ctx, r.Client, &dep, func() error {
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
		return controllerutil.SetControllerReference(&shop, &dep, r.Scheme)
	})
	if err != nil {
		return ctrl.Result{}, err
	}
	if op != controllerutil.OperationResultNone {
		log.Info("deployment "+string(op), "name", dep.Name)
	}

	if shop.Status.ReadyReplicas != dep.Status.ReadyReplicas {
		shop.Status.ReadyReplicas = dep.Status.ReadyReplicas
		if err := r.Status().Update(ctx, &shop); err != nil {
			return ctrl.Result{}, err
		}
	}
	return ctrl.Result{}, nil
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

The needed imports: `appsv1 "k8s.io/api/apps/v1"`, `corev1 "k8s.io/api/core/v1"`, `metav1 "k8s.io/apimachinery/pkg/apis/meta/v1"`, `"sigs.k8s.io/controller-runtime/pkg/controller/controllerutil"`.

Walkthrough:

- No object (it was deleted): `IgnoreNotFound` turns that into success.
- `CreateOrUpdate` reads the Deployment, calls the function and writes only if something changed.
- The function changes only the needed fields: the rest, filled in by the server, stay.
- `SetControllerReference` records that the Deployment belongs to this `TeaShop`.
- `Owns`: changes to such a Deployment also run `Reconcile` for the owner.

## Generating and running

```bash
make generate manifests   # deepcopy, CRD, RBAC
make install              # apply CRD to the current cluster
make run                  # run the operator on your machine
```

> ⚠️ Проверить: the `make` targets were not run (no `make` on the checking machine); the equivalent commands below were.

Without `make` these commands do the same:

```bash
go run sigs.k8s.io/controller-tools/cmd/controller-gen@v0.22.0 object:headerFile=hack/boilerplate.go.txt paths=./api/v1
go run sigs.k8s.io/controller-tools/cmd/controller-gen@v0.22.0 rbac:roleName=manager-role crd paths=./api/v1 paths=./internal/controller output:crd:artifacts:config=config/crd/bases
kubectl apply -f config/crd/bases
go run ./cmd
```

`shop.yaml`:

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: main
spec:
  image: tea-shop:1.0
```

In another terminal:

```bash
kubectl apply -f shop.yaml
kubectl get deploy main -o jsonpath='replicas={.spec.replicas} image={.spec.template.spec.containers[0].image} owner={.metadata.ownerReferences[0].kind}{"\n"}'
kubectl patch ts main --type=merge -p '{"spec":{"replicas":3}}'
kubectl scale deploy main --replicas=9
kubectl get deploy main -o jsonpath='replicas={.spec.replicas}{"\n"}'
```

```text
teashop.shop.example.com/main created
replicas=2 image=tea-shop:1.0 owner=TeaShop
teashop.shop.example.com/main patched
deployment.apps/main scaled
replicas=3
```

Scaling to 9 by hand was undone: the source of truth is `TeaShop`. The check was run on a temporary envtest API server; it has no pods or built-in controllers, so `readyReplicas` was set by hand:

```bash
kubectl patch deploy main --subresource=status --type=merge -p '{"status":{"replicas":3,"readyReplicas":3}}'
kubectl get ts main
```

```text
NAME   READY
main   3
```

## When to use

| Criterion | Operator | Helm |
|---|---|---|
| fixes outside edits | constantly | no, until the next `upgrade` |
| own logic (backups, switchovers) | yes | no |
| what you maintain | a program | templates |

## Try it yourself

<details>
<summary>Delete the `main` Deployment. What happens?</summary>


The operator gets an event for the child object and creates the Deployment again.


</details>

<details>
<summary>What changes if `.Owns(...)` is removed?</summary>


Edits and deletion of the Deployment no longer run `Reconcile`: the drift is fixed only when the `TeaShop` itself changes or on a cache resync.


</details>

## Beginner mistakes

- ❌ Overwriting `dep.Spec` as a whole → ✅ change the needed fields, otherwise there is a "change" every time.
- ❌ Assuming `Reconcile` is called once per event → ✅ write it idempotently.
- ❌ Forgetting an RBAC marker → ✅ the cluster answers `forbidden`, while `make run` with admin rights hides it.

## Summary

- Operator = CRD + controller.
- `Reconcile` compares and fixes.
- Types and markers generate the CRD and permissions.
- `Owns` watches child objects.

**Next:** what to do with repeats, conflicts and other people's fields: [module 05](../05-reconcile-patterns/overview.en.md).

## Related materials

- [Custom resources](../03-custom-resources/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Go](../../../golang/overview.en.md)

## Sources

- [Kubebuilder: quick start](https://book.kubebuilder.io/quick-start.html)
- [Markers](https://book.kubebuilder.io/reference/markers.html)
- [controllerutil](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/controller/controllerutil)
