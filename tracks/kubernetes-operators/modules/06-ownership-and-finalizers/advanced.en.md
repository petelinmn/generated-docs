---
title: "06 · Ownership and finalizers: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 06-ownership-and-finalizers
part: 2
tags: [kubernetes, operator, owner-references, finalizers, garbage-collection]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 06 · Ownership and finalizers: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~30 min

## A stuck object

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

The `deleted` line in the output only means the request was accepted: with a finalizer the object still exists. A new finalizer cannot be added to an object being deleted, but one can be removed. Removing all finalizers by hand skips cleanup: first find out whose finalizer it is and why its controller is not running.

## Cascading deletion

| `--cascade` mode | Behaviour |
|---|---|
| `background` (default) | the owner is deleted at once, dependents later |
| `foreground` | the owner waits until dependents with `blockOwnerDeletion` are gone |
| `orphan` | dependents stay without an owner |

## Adoption

An operator can take over an ownerless object with a matching name by calling `SetControllerReference` on update. Do it deliberately: an adopted object is deleted together with its owner.

## Related materials

- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [The first operator](../04-first-operator/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)

## Sources

- [Garbage collection](https://kubernetes.io/docs/concepts/architecture/garbage-collection/)
- [Use cascading deletion](https://kubernetes.io/docs/tasks/administer-cluster/use-cascading-deletion/)
