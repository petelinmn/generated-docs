---
title: "05 · Reconcile patterns: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 05-reconcile-patterns
part: 2
tags: [kubernetes, operator, idempotency, optimistic-concurrency, server-side-apply]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 05 · Reconcile patterns: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~30 min

## Ways of writing

| Way | Conflict on someone else's edit | What is sent |
|---|---|---|
| `Update` | yes | the whole object |
| `Patch` with `MergeFrom` | no, unless the optimistic lock is on | the difference; lists are replaced whole |
| `Patch` with `StrategicMergeFrom` | same | the difference with list merging (built-in types only) |
| `Apply` | per field, between owners | only your fields |

## Gotchas

- `MergeFrom` without `MergeFromWithOptimisticLock` silently overwrites someone else's change of the same field.
- `RequeueAfter` together with an error: the delay is ignored, error retry applies.
- `Result.Requeue` is deprecated; use `RequeueAfter` or an error.
- The queue limiter combines per-key exponential delay with an overall rate limit.
- Reading from the cache right after writing may return the old version.
- A time or random value in a child object causes a write on every pass.

## Interview questions

<details>
<summary>What is idempotency?</summary>


Repeating does not change the result.


</details>

<details>
<summary>How does the server notice a stale write?</summary>


By `resourceVersion`.


</details>

<details>
<summary>What to do on a conflict?</summary>


Read again and repeat.


</details>

<details>
<summary>How does `RequeueAfter` differ from an error?</summary>


A fixed delay versus a growing one; the error reaches logs and metrics.


</details>

<details>
<summary>What is `TerminalError`?</summary>


An error without retry.


</details>

<details>
<summary>Why SSA?</summary>


Several actors change different fields of one object without overwriting each other.


</details>

<details>
<summary>What are `managedFields`?</summary>


The record of field owners.


</details>

<details>
<summary>When is `GenerationChangedPredicate` dangerous?</summary>


When changes of `status`, labels or annotations are needed.


</details>

<details>
<summary>Why not keep state in memory?</summary>


The operator gets restarted, and there may be several copies.


</details>

<details>
<summary>What if a pass always writes something?</summary>


An endless event loop.


</details>

## Code review checklist

- A repeated pass writes nothing.
- The object is read inside the conflict retry.
- Child object names are deterministic.
- An apply holds only managed fields.
- Predicates do not cut off needed events.

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Ownership and finalizers](../06-ownership-and-finalizers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)

## Sources

- [client.Patch](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/client)
- [reconcile.Result](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.0/pkg/reconcile)
- [workqueue](https://pkg.go.dev/k8s.io/client-go/util/workqueue)
