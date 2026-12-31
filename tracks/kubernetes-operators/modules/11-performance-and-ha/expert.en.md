---
title: "11 · Performance and high availability: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 11-performance-and-ha
part: 3
tags: [kubernetes, operator, performance, caching, leader-election]
versions: "Go 1.27, controller-runtime 0.25.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 11 · Performance and high availability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## Controller parameters

| Parameter | Default | Meaning |
|---|---|---|
| `MaxConcurrentReconciles` | 1 | the number of workers |
| `CacheSyncTimeout` | 2 minutes | how long to wait for the cache to fill |
| `ReconciliationTimeout` | none | the context limit of one pass |
| `RecoverPanic` | `true` | a panic in a pass becomes an error |
| `NeedLeaderElection` | `true` | run only on the leader |
| `UsePriorityQueue` | enabled | changes matter more than the initial list |
| `EnableWarmup` | `false` | fill the cache before becoming the leader |
| `RateLimiter` | an exponential pause | the pause after errors |

`GroupKindConcurrency` in the manager's settings sets the number of workers per type without changing the controllers' code.

## Leader election

| Parameter | Default | Meaning |
|---|---|---|
| `LeaseDuration` | 15 s | how long the others wait after the last renewal |
| `RenewDeadline` | 10 s | how long the leader tries to renew before giving up |
| `RetryPeriod` | 2 s | the pause between attempts |

`LeaseDuration > RenewDeadline > RetryPeriod` must hold. Leader election gives no strict guarantee: a frozen process may wake up and send a request after the leader has changed. `resourceVersion` and idempotency protect the data.

## Metrics

| Metric | Question |
|---|---|
| `controller_runtime_reconcile_total` | how many passes and with what outcome |
| `controller_runtime_reconcile_errors_total` | how many errors |
| `controller_runtime_terminal_reconcile_errors_total` | how many errors without a retry |
| `controller_runtime_reconcile_time_seconds` | how long a pass takes |
| `controller_runtime_active_workers` | whether all workers are busy |
| `workqueue_depth` | how many keys are waiting |
| `workqueue_queue_duration_seconds` | how long they wait |
| `rest_client_requests_total` | API requests by response code |

## Gotchas

- The first `Get` of a new type in `Reconcile` creates an informer and waits for a list of all objects: the pass is suddenly long, and the `list` permission may be missing.
- `ReaderFailOnMissingInformer: true` turns such implicit creation into an error.
- A field index works by exact equality; there are no ranges or partial matches.
- `SyncPeriod` (10 hours by default) repeats events from the cache, it does not read the server again.
- `UnsafeDisableDeepCopy` saves memory, but any change to an object you read corrupts the cache for everyone.
- With `LeaderElectionReleaseOnCancel` the code after `mgr.Start` no longer has the leader role: it must not change the cluster.

## Interview questions

<details>
<summary>Why is a value read right after a write old?</summary>


The read comes from the cache, which is updated by an event with a delay.


</details>

<details>
<summary>Can two workers process one object?</summary>


No: the queue does not hand out a key while it is being processed; a repeated event waits.


</details>

<details>
<summary>Why two replicas if only one works?</summary>


For a quick replacement: the second is already running and waits for the lease.


</details>

<details>
<summary>How to reduce the operator's memory?</summary>


Selecting by a label or namespace, stripping `managedFields`, metadata only, no cache for a rarely read type.


</details>

<details>
<summary>What happens when the lease is lost?</summary>


The manager returns an error, and the process must exit.


</details>

<details>
<summary>How does an index differ from a label selector?</summary>


The server knows labels; an index exists only in the cache.


</details>

<details>
<summary>When do more workers not help?</summary>


When the limit is an external service, the server or a shared object.


</details>

<details>
<summary>What shows that the operator does not keep up?</summary>


`workqueue_depth` and the waiting time grow, `active_workers` equals the limit.


</details>

<details>
<summary>What is `APIReader` for?</summary>


An exact read past the cache and before it starts.


</details>

<details>
<summary>Does leader election guarantee a single worker?</summary>


No, it only makes simultaneous work unlikely; version checks protect the data.


</details>

## Code review checklist

- Every type being read justifies its cache.
- There is no read right after a write.
- There is no `time.Sleep` or waiting in a pass.
- Shared fields of the controller are protected.
- Frequent searches use an index.
- Leader election is on and the replacement time is known.
- There is an alert on queue length and the error rate.

## Related materials

- [client-go](../02-client-go/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Status and events](../07-status-and-events/overview.en.md)
- [Go performance](../../../golang/modules/17-performance-and-profiling/overview.en.md)

## Sources

- [controller.TypedOptions](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/controller#TypedOptions)
- [manager.Options](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/manager#Options)
- [client-go leaderelection](https://pkg.go.dev/k8s.io/client-go/tools/leaderelection)
