---
title: "01 · The API and the reconciliation loop: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · The API and the reconciliation loop: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## A version conflict

Every change of an object changes `resourceVersion`. An update with an old version is rejected.

```bash
kubectl delete configmap settings --ignore-not-found > /dev/null
kubectl create configmap settings --from-literal=theme=light
kubectl get configmap settings -o yaml > old.yaml
kubectl patch configmap settings -p '{"data":{"theme":"dark"}}'
sed -i 's/theme: light/theme: blue/' old.yaml
kubectl replace -f old.yaml
```

```text
configmap/settings created
configmap/settings patched
Error from server (Conflict): error when replacing "old.yaml": Operation cannot be fulfilled on configmaps "settings": the object has been modified; please apply your changes to the latest version and try again
```

This is **optimistic locking**: on a conflict the object is read again, the change repeated and tried once more. A controller usually just ends reconciliation with an error and gets the object into the queue again.

## generation and observedGeneration

```bash
kubectl get deployment shop -o jsonpath='generation={.metadata.generation}{"\n"}'
kubectl label deployment shop tier=front
kubectl get deployment shop -o jsonpath='after label: {.metadata.generation}{"\n"}'
kubectl scale deployment shop --replicas=4
kubectl get deployment shop -o jsonpath='after scale: {.metadata.generation}{"\n"}'
kubectl patch deployment shop --subresource=status --type=merge -p '{"status":{"replicas":4,"observedGeneration":2}}'
kubectl get deployment shop -o jsonpath='observed={.status.observedGeneration} generation={.metadata.generation}{"\n"}'
```

```text
generation=1
deployment.apps/shop labeled
after label: 1
deployment.apps/shop scaled
after scale: 2
deployment.apps/shop patched
observed=2 generation=2
```

- `generation` grows when `spec` changes, not labels.
- `status` is updated through a separate subresource: an ordinary update does not touch it.
- A controller writes into `status.observedGeneration` the version it processed; if it is less than `generation`, the status is stale. Here the value was written by hand in place of a controller.

## Server-side apply

The server remembers which actor (field manager) set each field.

```bash
kubectl delete configmap owned --ignore-not-found > /dev/null
kubectl create configmap owned --dry-run=client -o yaml --from-literal=color=green > a.yaml
kubectl apply --server-side --field-manager=team-a -f a.yaml
kubectl create configmap owned --dry-run=client -o yaml --from-literal=size=large > b.yaml
kubectl apply --server-side --field-manager=team-b -f b.yaml
kubectl get configmap owned -o jsonpath='{.data}{"\n"}'
kubectl create configmap owned --dry-run=client -o yaml --from-literal=color=red > c.yaml
kubectl apply --server-side --field-manager=team-b -f c.yaml 2>&1 | grep -o 'conflict with .*'
```

```text
configmap/owned serverside-applied
configmap/owned serverside-applied
{"color":"green","size":"large"}
conflict with "team-a": .data.color
```

- Two actors without overlap share an object peacefully.
- An attempt to change another's field is a conflict.
- `--force-conflicts` takes ownership; controllers usually apply their objects forcibly and only with their own fields.

## Finalizers

A **finalizer** is a string in `metadata.finalizers` that postpones deletion until cleanup.

```bash
kubectl delete configmap guarded --ignore-not-found > /dev/null
kubectl create configmap guarded
kubectl patch configmap guarded --type=merge -p '{"metadata":{"finalizers":["shop.example.com/cleanup"]}}'
kubectl delete configmap guarded --wait=false
kubectl get configmap guarded -o jsonpath='deletionTimestamp set: {.metadata.deletionTimestamp}{"\n"}' | sed 's/: 2.*/: yes/'
kubectl patch configmap guarded --type=json -p '[{"op":"remove","path":"/metadata/finalizers"}]'
kubectl get configmap guarded --ignore-not-found
```

```text
configmap/guarded created
configmap/guarded patched
configmap "guarded" deleted from default namespace
deletionTimestamp set: yes
configmap/guarded patched
```

- `delete` only set `deletionTimestamp`.
- The object disappeared when the finalizer list became empty.
- If the controller that should remove the finalizer is not running, the object is "stuck" deleting.

## Ownership

`ownerReferences` ties a child object to a parent: the Kubernetes garbage collector deletes children after the owner is deleted. The collector is a controller too, so on an envtest server it does not happen. More in [module 06 of the roadmap](../../overview.en.md).

## Related materials

- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Kubernetes architecture](../../../kubernetes/modules/02-architecture/overview.en.md)
- [Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)

## Sources

- [Concurrency control](https://kubernetes.io/docs/reference/using-api/api-concepts/#efficient-detection-of-changes)
- [Server-Side Apply](https://kubernetes.io/docs/reference/using-api/server-side-apply/)
- [Finalizers](https://kubernetes.io/docs/concepts/overview/working-with-objects/finalizers/)
