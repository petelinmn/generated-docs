---
title: "01 · The API and the reconciliation loop: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 01-api-and-controllers
part: 1
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 01 · The API and the reconciliation loop: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## The request path

```mermaid
flowchart LR
  A["authentication"] --> B["authorization"] --> C["mutating admission"] --> D["schema validation"] --> E["validating admission"] --> F["etcd"]
```

`--dry-run=server` goes the whole way except the write and shows the defaults.

```bash
kubectl create deployment probe --image=nginx --dry-run=server -o jsonpath='strategy={.spec.strategy.type} revisions={.spec.revisionHistoryLimit}{"\n"}'
kubectl get deployment probe --ignore-not-found
kubectl auth can-i delete pods
kubectl auth can-i delete pods --as=system:serviceaccount:default:default
```

```text
strategy=RollingUpdate revisions=10
yes
no
```

## Watch and resourceVersion

- `list` returns objects and the list version; `watch` from that version sends changes.
- The server keeps history for a limited time: a stale version gives `410 Gone`, and the client reads the list again.
- `resourceVersion` is an opaque string to be compared for equality; do not build logic on it.
- `watch` events can be merged in meaning: the final object matters.

## Groups and versions

| Path | What |
|---|---|
| `/api/v1` | the core group: pods, services, configmaps |
| `/apis/<group>/<version>` | the rest, for example `apps/v1` |

One version of a resource is stored in etcd, the others are obtained by conversion. The `v1alpha1`, `v1beta1`, `v1` stages promise different stability.

## Gotchas

- After re-creation an object has the same name and a different `uid`.
- An empty `status` does not mean "all is bad": the controller may not have got there yet.
- Namespace deletion is performed by a controller; on an envtest server a namespace stays in `Terminating`.
- Two controllers fighting over one field rewrite each other forever.

## Interview questions

<details>
<summary>What is reconciliation?</summary>


Bringing the actual state to the desired one.


</details>

<details>
<summary>Level-based and event-based models?</summary>


The level-based one looks at the current state and survives missed events.


</details>

<details>
<summary>Who creates pods for a Deployment?</summary>


The Deployment and ReplicaSet controllers; the scheduler assigns a node, the kubelet runs them.


</details>

<details>
<summary>Why `resourceVersion`?</summary>


Optimistic locking and resuming a watch.


</details>

<details>
<summary>How does `generation` differ from `resourceVersion`?</summary>


`generation` grows with a change of the desired state, `resourceVersion` with any change.


</details>

<details>
<summary>Why a `status` subresource?</summary>


To separate rights and not mix updates.


</details>

<details>
<summary>What does a finalizer do?</summary>


Holds deletion until cleanup.


</details>

<details>
<summary>What is server-side apply?</summary>


A merge on the server that accounts for field owners.


</details>

<details>
<summary>Where is the cluster state stored?</summary>


In etcd, accessed only through the API server.


</details>

<details>
<summary>What happens if a controller is stopped?</summary>


Objects remain, divergences accumulate and are fixed after a restart.


</details>

## Code review checklist

- Reconciliation is idempotent.
- State is read from the API, not from memory.
- A conflict leads to a retry, not a lost change.
- `status` is written through the subresource.
- The finalizer is removed even on errors that will not fix themselves.

## Related materials

- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Kubernetes architecture](../../../kubernetes/modules/02-architecture/overview.en.md)
- [Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)

## Sources

- [API concepts](https://kubernetes.io/docs/reference/using-api/api-concepts/)
- [Admission controllers](https://kubernetes.io/docs/reference/access-authn-authz/admission-controllers/)
- [API versioning](https://kubernetes.io/docs/reference/using-api/#api-versioning)
