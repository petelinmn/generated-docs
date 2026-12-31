---
title: "Glossary: Kubernetes operators"
lang: en
track: kubernetes-operators
kind: track
doc: glossary
slug: kubernetes-operators
tags: [kubernetes-operators, glossary]
versions: "Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# Glossary: Kubernetes operators

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Operator

<!-- match: operator, operators -->

A controller with its own resource types that automates running an application. [More](modules/01-api-and-controllers/basics.en.md)

## Reconciliation

<!-- match: reconciliation, `Reconcile` -->

Bringing the actual state to the desired one. [More](modules/01-api-and-controllers/basics.en.md)

## Finalizer

<!-- match: finalizer, finalizers -->

A marker postponing deletion of an object until cleanup is done. [More](modules/01-api-and-controllers/advanced.en.md)

## envtest

<!-- match: envtest -->

A local API server and etcd for tests without a cluster. [More](modules/01-api-and-controllers/basics.en.md)

## client-go

<!-- match: client-go -->

The official Go library for the Kubernetes API. [More](modules/02-client-go/basics.en.md)

## Informer

<!-- match: informer -->

A local cache of API objects with a subscription to changes. [More](modules/02-client-go/basics.en.md)

## Work queue

<!-- match: work queue, `workqueue` -->

A queue of keys with deduplication and delays. [More](modules/02-client-go/basics.en.md)

## CRD

<!-- match: CRD, `CustomResourceDefinition` -->

An object adding a new resource type to the Kubernetes API. [More](modules/03-custom-resources/basics.en.md)

## CEL

<!-- match: CEL -->

An expression language used to define object checks on the API server. [More](modules/03-custom-resources/advanced.en.md)

## Marker

<!-- match: ~marker, ~markers -->

A `+kubebuilder:...` comment from which the generator builds the CRD and permissions. [More](modules/04-first-operator/basics.en.md)

## Controller manager

<!-- match: manager -->

The controller-runtime object with the shared cache, client and controllers. [More](modules/04-first-operator/advanced.en.md)

## Kubebuilder

<!-- match: Kubebuilder -->

A tool creating the skeleton of an operator project in Go. [More](modules/04-first-operator/basics.en.md)

## Idempotency

<!-- match: idempotency, idempotent -->

The property that repeating gives the same result. [More](modules/05-reconcile-patterns/basics.en.md)

## Optimistic concurrency

<!-- match: optimistic concurrency -->

A write is accepted only if the object has not changed since it was read. [More](modules/05-reconcile-patterns/basics.en.md)

## Server-side apply

<!-- match: server-side apply, SSA -->

A way of writing where the server keeps field owners. [More](modules/05-reconcile-patterns/advanced.en.md)

## Predicate

<!-- match: predicate, predicates -->

A filter of events before queuing. [More](modules/05-reconcile-patterns/advanced.en.md)

## Owner reference

<!-- match: owner reference, owner references, `ownerReferences` -->

A record in object metadata of whom it belongs to. [More](modules/06-ownership-and-finalizers/basics.en.md)

## Cluster garbage collector

<!-- match: garbage collector -->

A Kubernetes controller removing objects whose owner is gone. [More](modules/06-ownership-and-finalizers/basics.en.md)
