---
title: "06 · Ownership and finalizers: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Ownership and finalizers: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Reference rules

| Rule | Consequence |
|---|---|
| a namespaced owner only from the same namespace | across namespaces a finalizer is needed |
| a cluster-scoped object cannot be owned by a namespaced one | same |
| there is one controller owner | the others are plain owners (`SetOwnerReference`) |
| an object with several owners lives while at least one does | — |

## Gotchas

- `Owns` reacts to objects with a controller owner; a plain `SetOwnerReference` does not run a pass by default.
- Namespace deletion hangs if there is nobody to remove finalizers inside.
- Deletion cannot be handled from an event without a finalizer: the event may be missed and the object is gone.
- `deletionTimestamp` cannot be set or cleared by you: the server sets it.
- `kubectl delete` waits by default for the object to disappear and looks hung.

## Interview questions

<details>
<summary>What is an ownerReference?</summary>


A record of the owner in a child object's metadata.


</details>

<details>
<summary>Why does it contain `uid`?</summary>


To tell the object from a new one with the same name.


</details>

<details>
<summary>What does a finalizer do?</summary>


Delays deletion until it is explicitly removed.


</details>

<details>
<summary>What is `deletionTimestamp`?</summary>


The sign that deletion was requested.


</details>

<details>
<summary>When is a finalizer needed?</summary>


When something must be removed that the garbage collector cannot.


</details>

<details>
<summary>Why is an object "not deleted"?</summary>


A finalizer is left.


</details>

<details>
<summary>What happens with `--cascade=orphan`?</summary>


Dependents stay.


</details>

<details>
<summary>Can the owner be in another namespace?</summary>


No.


</details>

<details>
<summary>How does `SetControllerReference` differ from `SetOwnerReference`?</summary>


The first marks the managing owner, of which there is one.


</details>

<details>
<summary>How to remove an operator safely?</summary>


Delete its resources and wait for cleanup, then the operator and the CRD.


</details>

## Code review checklist

- The finalizer is added before the external resource is created.
- Cleanup is idempotent and returns an error on failure.
- Child objects have an owner.
- No cross-namespace references.
- The order of removing the operator is documented.

## Related materials

- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [The first operator](../04-first-operator/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Owners and dependents](https://kubernetes.io/docs/concepts/overview/working-with-objects/owners-dependents/)
- [controllerutil](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/controller/controllerutil)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
