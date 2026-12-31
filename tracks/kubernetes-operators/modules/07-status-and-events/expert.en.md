---
title: "07 · Status and events: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Status and events: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~30 min

## Fields of `metav1.Condition`

| Field | Required | Schema limits |
|---|---|---|
| `type` | yes | up to 316 characters, label name format |
| `status` | yes | `True`, `False`, `Unknown` |
| `reason` | yes | 1–1024 characters, starts with a letter, no spaces |
| `message` | yes (may be an empty string) | up to 32768 characters |
| `lastTransitionTime` | yes | date and time |
| `observedGeneration` | no | at least 0 |

An empty `reason` fails schema validation, and writing the status ends with an error.

## Functions of the `meta` package

| Function | What it does |
|---|---|
| `SetStatusCondition` | adds or updates; returns whether anything changed |
| `RemoveStatusCondition` | removes by type |
| `FindStatusCondition` | a pointer to the entry or `nil` |
| `IsStatusConditionTrue`, `IsStatusConditionFalse` | check the status; both give `false` for a missing entry |

## Events: the old and the new API

| | `record.EventRecorder` | `events.EventRecorder` |
|---|---|---|
| API group | core `v1` | `events.k8s.io/v1` |
| from the manager | `GetEventRecorderFor` (deprecated) | `GetEventRecorder` |
| call | `Event(obj, type, reason, message)` | `Eventf(regarding, related, type, reason, action, note, args…)` |
| RBAC permission | `events` in the `""` group | `events` in the `events.k8s.io` group |

Sending an event is asynchronous and returns no error: without the permission the event is lost while the pass succeeds.

## Gotchas

- `generation` grows only when `spec` changes (with the `status` subresource enabled): writing the status or a label does not change it.
- `SetStatusCondition` sets `lastTransitionTime` itself if it is not given; a time you set by hand is stored when the status changes.
- `GenerationChangedPredicate` on `For` does not prevent reacting to the Deployment: `Owns` has its own predicates.
- `kubectl wait` waits 30 seconds by default; if `Ready=True` is left over from the previous `spec`, the command returns at once. It compares the condition's `observedGeneration` when that is filled in, one more argument for filling it in.
- Without `omitempty` the `readyReplicas` field shows `0`; with it the field disappears and the column would be empty.

## Interview questions

<details>
<summary>How does a condition differ from an event?</summary>


A condition is the state now, one per type. An event records an occurrence and is kept briefly.


</details>

<details>
<summary>What is `observedGeneration` for?</summary>


To tell whether the status refers to the current `spec`.


</details>

<details>
<summary>When does `lastTransitionTime` change?</summary>


When `status` changes, not `reason` or `message`.


</details>

<details>
<summary>Why is `phase` discouraged?</summary>


One word cannot describe independent sides, and a new value breaks clients that enumerated the old ones.


</details>

<details>
<summary>What should be returned for a wrong `spec`?</summary>


Write the condition and return `TerminalError`: a retry will not help.


</details>

<details>
<summary>Why not write the status on every pass?</summary>


The write produces a watch event and a new pass.


</details>

<details>
<summary>Can logic be built on Kubernetes events?</summary>


No: they are deleted, merged and may be lost.


</details>

<details>
<summary>What is the `status` subresource for?</summary>


It separates permissions and writes: the user changes `spec`, the controller changes `status`.


</details>

<details>
<summary>How to wait for readiness in a script?</summary>


`kubectl wait --for=condition=Ready`.


</details>

<details>
<summary>How do two controllers write conditions to one object?</summary>


Each writes its own, through Server-Side Apply with a `listType=map` list.


</details>

## Code review checklist

- Every error is reflected in a condition.
- `observedGeneration` is filled in.
- Status and events are written only on a change.
- `reason` comes from a known set and has no spaces.
- Messages contain no secrets or changing values.
- User mistakes are not retried forever.

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Observability in Kubernetes](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [Condition](https://pkg.go.dev/k8s.io/apimachinery/pkg/apis/meta/v1#Condition)
- [client-go: tools/events](https://pkg.go.dev/k8s.io/client-go/tools/events)
- [kubectl wait](https://kubernetes.io/docs/reference/kubectl/generated/kubectl_wait/)
