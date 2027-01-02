---
title: "04 · The first operator"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 04-first-operator
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 04 · The first operator

🌐 [Русский](overview.ru.md) · **English**

> An **operator** is a CRD plus a controller that brings the cluster to the state described in the resource. Kubebuilder creates the project skeleton, the developer describes types and writes `Reconcile`.

## In short

From a `TeaShop` resource the operator makes a Deployment, restores it after outside edits and copies the number of ready pods into `status`.

## Key ideas

- Go types are the source of the CRD: the schema is generated from fields and markers.
- `Reconcile` gets only an object name and reads the state itself.
- `CreateOrUpdate` creates or adjusts a child object.
- `Owns` wakes the controller when child objects change.
- Controller permissions are described with markers.

## Minimal example

```bash
kubebuilder init --domain example.com --repo example.com/teashop
kubebuilder create api --group shop --version v1 --kind TeaShop --resource --controller
```

## When to use it and when not

| Task | Tool |
|---|---|
| an application with its own operating logic | an operator |
| a set of manifests with parameters | Helm or Kustomize |
| a one-off action | a Job |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | a Kubebuilder project, types, `Reconcile`, running |
| [2. Advanced](advanced.en.md) | what the manager and controller do, `Owns`, RBAC permissions |
| [3. Expert](expert.en.md) | markers, gotchas, questions, checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 04-first-operator level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 04-first-operator level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Custom resources](../03-custom-resources/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Go](../../../golang/overview.en.md)
- [07 · Status and events (Kubernetes operators)](../07-status-and-events/overview.en.md)
- [09 · Testing operators (Kubernetes operators)](../09-testing/overview.en.md)
- [12 · Delivery and upgrades (Kubernetes operators)](../12-delivery/overview.en.md)
