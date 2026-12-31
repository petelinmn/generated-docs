---
title: "04 · The first operator: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · The first operator: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## The most used markers

| Marker | What it gives |
|---|---|
| `+kubebuilder:object:root=true` | the type is an API object |
| `+kubebuilder:subresource:status` | a separate `status` |
| `+kubebuilder:resource:shortName=ts` | a short name |
| `+kubebuilder:printcolumn` | a `kubectl get` column |
| `+kubebuilder:default` | a default value |
| `+kubebuilder:validation:Minimum`, `Enum`, `MinLength` | schema checks |
| `+kubebuilder:validation:XValidation` | a CEL rule |
| `+optional`, `+required` | whether a field is required |

## Gotchas

- Types changed without generating: the cluster has the old schema and the new field is pruned.
- `zz_generated.deepcopy.go` is not edited by hand.
- A Deployment's `Selector` is immutable: fill it only on creation.
- An optional number without a pointer cannot be told from zero (module 03): hence `Replicas *int32`.
- `make run` uses your kubeconfig and its rights, not the operator's `ServiceAccount`.
- On Windows `controller-gen` with `paths=./...` failed with `no Go files`; with package paths it worked.

## Interview questions

<details>
<summary>What is an operator?</summary>


A CRD with a controller implementing operational knowledge.


</details>

<details>
<summary>What does `Reconcile` receive?</summary>


Only the `namespace` and name.


</details>

<details>
<summary>Why must it be idempotent?</summary>


It is called repeatedly and after merged events.


</details>

<details>
<summary>Why `Owns`?</summary>


So changes to child objects run reconciliation of the owner.


</details>

<details>
<summary>Where does the CRD come from?</summary>


From Go types and markers.


</details>

<details>
<summary>Why can a read be stale?</summary>


It comes from a cache.


</details>

<details>
<summary>What to do if the object is not found?</summary>


Return success.


</details>

<details>
<summary>How to update status?</summary>


`r.Status().Update` or `Patch`.


</details>

<details>
<summary>What does `CreateOrUpdate` do?</summary>


Reads the object, applies changes and creates or updates it if needed.


</details>

<details>
<summary>How to run several copies of an operator?</summary>


With leader election.


</details>

## Code review checklist

- `Reconcile` does not depend on the kind of event.
- Only own fields of child objects are changed.
- The owner reference is set.
- RBAC markers match the calls.
- Generated files are up to date.

## Related materials

- [Custom resources](../03-custom-resources/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Go](../../../golang/overview.en.md)

## Sources

- [CRD validation markers](https://book.kubebuilder.io/reference/markers/crd-validation.html)
- [Good practices](https://book.kubebuilder.io/reference/good-practices.html)
- [reconcile](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/reconcile)
