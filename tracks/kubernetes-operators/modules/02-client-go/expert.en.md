---
title: "02 · client-go: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 02-client-go
part: 1
tags: [kubernetes, client-go, informer, workqueue, controller, golang]
versions: "client-go 0.38, Kubernetes 1.38, Go 1.27"
status: draft
updated: 2026-12-30
---

# 02 · client-go: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Informer internals

```mermaid
flowchart LR
  W["list / watch"] --> R["Reflector"] --> F["FIFO of deltas"] --> S["indexed store"]
  F --> H["event handlers"]
```

- The **Reflector** reads the list and the stream of changes and resumes the watch.
- The **Store** is a cache with indexes.
- The factory shares one informer per type between all subscribers.

## Resync

The second argument of the factory is the resync period: handlers get all objects **from the cache** again. It is not a new request to the server and not a cure for missed events; `0` turns it off. To check external systems, put the key back into the queue with a delay explicitly (`AddAfter`).

## Gotchas

- Objects from the `Lister` are shared by everyone: changing one corrupts the cache.
- Event handlers are called one after another; long work in them delays the others.
- `UpdateFunc` arrives without a `spec` change too: compare `generation`.
- The cache lags: after `Create` an object may not be visible in the `Lister` yet.
- The queue guarantees that one key is not processed by two workers at once.

## Interview questions

<details>
<summary>What is an informer?</summary>


A cache of objects with a subscription to changes on top of list and watch.


</details>

<details>
<summary>Why keys in the queue?</summary>


To merge events and read fresh state.


</details>

<details>
<summary>What does resync do?</summary>


Delivers objects from the cache again.


</details>

<details>
<summary>How to limit retries?</summary>


A rate limiter and the `NumRequeues` counter.


</details>

<details>
<summary>May an object from the cache be changed?</summary>


Only a copy.


</details>

<details>
<summary>Why `Done`?</summary>


To allow the key to be handed out again.


</details>

<details>
<summary>What is `RetryOnConflict`?</summary>


A repeat of the "read, change, write" cycle on a conflict.


</details>

<details>
<summary>How does the dynamic client differ from the typed one?</summary>


It works with unstructured objects of any resource.


</details>

<details>
<summary>What does the fake client not check?</summary>


The schema, admission, the server's behaviour in detail.


</details>

<details>
<summary>How to reduce a controller's memory?</summary>


Filters, separate namespaces, transforming objects before caching.


</details>

## Code review checklist

- Work is done in workers, not in handlers.
- There is `WaitForCacheSync`.
- `Done` and `Forget` are called correctly.
- Cache objects are copied before changes.
- Watch and cache are limited by filters.

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [Synchronisation and context](../../../golang/modules/10-synchronization-and-context/overview.en.md)
- [Goroutines and channels](../../../golang/modules/09-goroutines-and-channels/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)

## Sources

- [tools/cache](https://pkg.go.dev/k8s.io/client-go/tools/cache)
- [Writing controllers](https://github.com/kubernetes/community/blob/main/contributors/devel/sig-api-machinery/controllers.md)
- [sample-controller](https://github.com/kubernetes/sample-controller)
