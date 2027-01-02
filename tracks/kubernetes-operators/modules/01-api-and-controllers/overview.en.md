---
title: "01 · The API and the reconciliation loop"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 01-api-and-controllers
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, controller, reconciliation, kubernetes-api]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2027-01-02
---

# 01 · The API and the reconciliation loop

🌐 [Русский](overview.ru.md) · **English**

> Kubernetes stores objects with a desired state, and controllers bring reality in line with them again and again. An operator is the same kind of controller written for your own application.

## In short

The module covers the structure of API objects, the split between `spec` and `status`, the reconciliation loop and how level-based control differs from reacting to events.

## Key ideas

- The API server only stores and validates objects.
- `spec` is what is wanted, `status` is what exists.
- A controller compares state rather than processing a history of events.
- `resourceVersion` prevents overwriting someone else's change.
- Reconciliation must be idempotent.

## Minimal example

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: shop
  labels:
    app: shop
spec:
  replicas: 3
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: web
          image: nginx:1.29
```

```bash
kubectl delete deployment shop --ignore-not-found > /dev/null
kubectl apply -f shop.yaml
kubectl get deployment shop -o jsonpath='spec.replicas={.spec.replicas} generation={.metadata.generation}{"\n"}'
kubectl get deployment shop -o jsonpath='status={.status}{"\n"}'
kubectl get pods
```

```text
deployment.apps/shop created
spec.replicas=3 generation=1
status={}
No resources found in default namespace.
```

The object is stored, but there are no pods: no controllers run on this server.

## When to use it and when not

| Task | Tool |
|---|---|
| Deploy an application from ready-made objects | Helm, Kustomize, GitOps |
| Automate operations: backups, failovers, tenant creation | an operator |
| Check and change others' objects on creation | policies or a webhook |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | objects, `spec` and `status`, level-based control |
| [2. Advanced](advanced.en.md) | `generation`, version conflicts, server-side apply, finalizers |
| [3. Expert](expert.en.md) | the request path, watch and `resourceVersion`, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 01-api-and-controllers level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 01-api-and-controllers level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Kubernetes architecture](../../../kubernetes/modules/02-architecture/overview.en.md)
- [Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
