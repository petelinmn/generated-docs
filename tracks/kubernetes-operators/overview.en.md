---
title: "Kubernetes operators in Go"
lang: en
track: kubernetes-operators
kind: track
doc: overview
slug: kubernetes-operators
tags: [golang, kubernetes, operator, controller-runtime, crd]
versions: "Go 1.27, controller-runtime 0.25, client-go 0.38, Kubebuilder 4.16"
default_level: 4
status: draft
updated: 2026-12-30
---

# Kubernetes operators in Go

🌐 [Русский](overview.ru.md) · **English**

## In short

An operator extends [Kubernetes](../kubernetes/overview.en.md) with its own resource types (CRDs) and a controller that drives the cluster to the described state. The main tool is [Go](../golang/overview.en.md): the client-go and controller-runtime libraries and the Kubebuilder project generator. The track is for those who automate the operation of applications on a cluster.

**Prerequisites:** Go: modules 01–10; Kubernetes: objects, Deployments, RBAC.

## How to read the track

Read the modules in order: `basics` first in each, then `advanced`, `expert`, the quiz and exercises if wanted. The running example is an operator that deploys the "Tea Shop" online store.

Unfamiliar concepts are explained in the [glossary](glossary.en.md): on the site they are tinted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| SDK | Go 1.27 |
| Tools | Kubebuilder 4.16, controller-gen, kubectl |
| Cluster | kind |
| Tests | `testing`, envtest |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |

## Roadmap

The default level of detail for modules is **4** (theory and self-check, no `code/`), see [levels of detail](../../README.en.md#levels-of-detail).

### Part 1. Fundamentals

- [01 · API and the reconcile loop](modules/01-api-and-controllers/overview.en.md) — objects, `spec` and `status`, level-triggered control
- [02 · client-go](modules/02-client-go/overview.en.md) — clients, watch, informers, work queues
- [03 · Custom resources](modules/03-custom-resources/overview.en.md) — CRDs, schema, validation, versions
- [04 · The first operator](modules/04-first-operator/overview.en.md) — Kubebuilder, project layout, `Reconcile`

### Part 2. Advanced topics

- [05 · Reconcile patterns](modules/05-reconcile-patterns/overview.en.md) — idempotency, requeue, server-side apply
- [06 · Ownership and finalizers](modules/06-ownership-and-finalizers/overview.en.md) — owner references, deletion, external resources
- [07 · Status and events](modules/07-status-and-events/overview.en.md) — conditions, events, clear errors
- [08 · RBAC and security](modules/08-rbac-and-security/overview.en.md) — least privilege, running without root
- [09 · Testing](modules/09-testing/overview.en.md) — envtest, the fake client, checks in kind

### Part 3. Expert topics

- [10 · Webhooks](modules/10-webhooks/overview.en.md) — validating and mutating objects, version conversion
- [11 · Performance and high availability](modules/11-performance-and-ha/overview.en.md) — cache and indexes, concurrency, leader election
- [12 · Delivery and upgrades](modules/12-delivery/overview.en.md) — image, manifests, Helm, CRD upgrades

## Related tracks

- [Go](../golang/overview.en.md)
- [Kubernetes](../kubernetes/overview.en.md)
- [CI/CD](../cicd/overview.en.md)
- [Observability](../observability/overview.en.md)

## Sources

- [Kubernetes: Operator pattern](https://kubernetes.io/docs/concepts/extend-kubernetes/operator/)
- [Kubebuilder book](https://book.kubebuilder.io/)
- [controller-runtime](https://pkg.go.dev/sigs.k8s.io/controller-runtime)
