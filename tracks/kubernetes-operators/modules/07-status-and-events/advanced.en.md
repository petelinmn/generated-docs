---
title: "07 · Status and events: advanced"
lang: en
track: kubernetes-operators
kind: module
doc: advanced
slug: 07-status-and-events
part: 2
tags: [kubernetes, operator, status, conditions, events]
versions: "Go 1.27, controller-runtime 0.25, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 07 · Status and events: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~30 min

## Which conditions to have

A single `Ready` condition answers the main question. Others are added when the state has independent sides:

| Condition | When |
|---|---|
| `Ready` | the outcome: the object can be used |
| `Progressing` | a change is under way; useful along with `Ready=True` during an update |
| `Degraded` | works, but not fully |
| `DatabaseReady`, `CertificateReady` | a separate part whose failure is fixed separately |

A condition type describes a state, not an action: `Ready`, not `CreateDeployment`. Set conditions on the very first pass, even with no answer yet (`Unknown`): a missing entry looks the same as an operator that is not running.

## Patch or update

| Way | Behaviour |
|---|---|
| `Status().Update` | sends the whole status, checks `resourceVersion`, may conflict |
| `Status().Patch` with `MergeFrom` | sends the difference, does not check the version; the condition list is replaced as a whole |
| `Status().Apply` | [Server-Side Apply](../05-reconcile-patterns/advanced.en.md): each field has an owner, conditions are merged by `type` |

If one controller writes the status, any way will do. When several controllers add conditions, `MergeFrom` wipes somebody else's entry: its list replaces the whole list. In that case use `Apply` or `MergeFromWithOptimisticLock`.

## Errors: retry or not

| Cause | Condition | What to return |
|---|---|---|
| the server is temporarily unavailable | `ApplyFailed` | `err` |
| a wrong value in `spec` | `InvalidImage` | `reconcile.TerminalError(err)` |
| the needed `Secret` is missing | `SecretNotFound` | `RequeueAfter` or a watch on the `Secret` |
| waiting for Pods | `Progressing` | `nil`: a Deployment event will wake the operator |

A check that the CRD schema can express belongs there ([module 03](../03-custom-resources/basics.en.md)): the user is refused at once instead of finding it in the status.

## Diagnosing somebody else's failure

A Deployment cannot say why a Pod does not start: it only reports replica counts. A helpful operator lifts the cause up: it reads the `Progressing` condition with the `ProgressDeadlineExceeded` reason or the container state `ImagePullBackOff` and puts a short version into its own message. The price is extra permissions and a cache of Pods.

## Related materials

- [The first operator](../04-first-operator/overview.en.md)
- [Reconcile patterns](../05-reconcile-patterns/overview.en.md)
- [Observability in Kubernetes](../../../kubernetes/modules/16-observability/overview.en.md)

## Sources

- [Conditions in API conventions](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api-conventions.md#typical-status-properties)
- [Deployment status](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/#deployment-status)
- [reconcile.TerminalError](https://pkg.go.dev/sigs.k8s.io/controller-runtime@v0.25.3/pkg/reconcile#TerminalError)
