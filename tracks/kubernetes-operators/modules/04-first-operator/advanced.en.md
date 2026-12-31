---
title: "04 · The first operator: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 04-first-operator
part: 1
tags: [kubernetes, operator, kubebuilder, controller-runtime, reconcile]
versions: "Go 1.27, Kubebuilder 4.16, controller-runtime 0.25, controller-gen 0.22, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 04 · The first operator: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

## What the manager does

The **manager** from `cmd/main.go` holds the shared cache, the client and the controllers, serves health checks and metrics, and takes part in leader election (the `--leader-elect` flag).

- Reads come from a cache built on [informers](../02-client-go/basics.en.md), writes go straight to the API server. What was just written may not be in the cache yet.
- Events become `namespace/name` keys in a queue; equal keys are merged.
- An error from `Reconcile` returns the key to the queue with a growing delay.

## Version conflict

In one of the runs the log showed a status update error:

```text
Operation cannot be fulfilled on teashops.shop.example.com "main": the object has been modified; please apply your changes to the latest version and try again
```

The cached object was older than the server's. It is not a breakage: the key returns to the queue and the next pass reads a fresh version. Covered in [module 05](../05-reconcile-patterns/overview.en.md).

## RBAC from markers

```go
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops,verbs=get;list;watch
// +kubebuilder:rbac:groups=shop.example.com,resources=teashops/status,verbs=get;update;patch
// +kubebuilder:rbac:groups=apps,resources=deployments,verbs=get;list;watch;create;update;patch
```

`controller-gen` writes `config/rbac/role.yaml` from them. Exactly the verbs the code performs are needed: reading through the cache requires `list` and `watch`.

## Related materials

- [Custom resources](../03-custom-resources/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Go](../../../golang/overview.en.md)

## Sources

- [Manager](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/manager)
- [RBAC markers](https://book.kubebuilder.io/reference/markers/rbac.html)
