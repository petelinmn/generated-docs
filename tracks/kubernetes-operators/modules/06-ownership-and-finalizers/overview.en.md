---
title: "06 · Ownership and finalizers"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 06-ownership-and-finalizers
part: 2
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 06 · Ownership and finalizers

🌐 [Русский](overview.ru.md) · **English**

> An owner reference delegates deletion of child objects to the cluster's garbage collector. A finalizer holds deletion until the operator removes what the cluster does not know about.

## In short

The module covers `ownerReferences`, finalizers, deleting external resources and stuck objects.

## Key ideas

- An object with an owner is deleted after it.
- An object can have only one controller owner.
- An object with a finalizer does not disappear but gets a `deletionTimestamp`.
- Cleanup must survive repeats.
- An operator that is not running will not remove its finalizer.

## Minimal example

```bash
kubectl delete configmap stuck --ignore-not-found > /dev/null
kubectl create configmap stuck
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":["shop.example.com/dns"]}}'
kubectl delete configmap stuck --wait=false
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":["shop.example.com/dns","shop.example.com/more"]}}' 2>&1 | grep -o 'Forbidden.*'
kubectl patch configmap stuck --type=merge -p '{"metadata":{"finalizers":null}}'
kubectl get configmap stuck 2>&1 | grep -o 'configmaps .*'
```

```text
configmap/stuck created
configmap/stuck patched
configmap "stuck" deleted from default namespace
Forbidden: no new finalizers can be added if the object is being deleted, found new finalizers []string{"shop.example.com/more"}
configmap/stuck patched
configmaps "stuck" not found
```

## When to use it and when not

| What to delete | Means |
|---|---|
| objects in the same namespace | an owner reference |
| a resource outside the cluster, an object in another namespace | a finalizer |
| nothing external | no finalizer needed |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | owner references, a finalizer, an external resource |
| [2. Advanced](advanced.en.md) | cascading deletion, stuck objects, adoption |
| [3. Expert](expert.en.md) | reference rules, gotchas, questions, checklist |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 06-ownership-and-finalizers level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 06-ownership-and-finalizers level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [The first operator](../04-first-operator/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [08 · RBAC and security (Kubernetes operators)](../08-rbac-and-security/overview.en.md)
