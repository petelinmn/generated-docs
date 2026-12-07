---
title: "Zero-downtime deployment: expert theory"
lang: en
track: kubernetes
kind: recipe
doc: expert
slug: zero-downtime-deploy
part: 2
tags: [rolling-update,readiness-probe,pod-disruption-budget,graceful-shutdown,deployment,rollback]
versions: "Kubernetes 1.37"
status: draft
updated: 2026-12-07
---

# Zero-downtime deployment: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Parameter reference

| Parameter | Purpose | Default |
|---|---|---|
| `strategy.type` | `RollingUpdate` or `Recreate` | `RollingUpdate` |
| `maxSurge` | how many pods above `replicas` | 25% |
| `maxUnavailable` | how many pods may be unavailable | 25% |
| `minReadySeconds` | how long a pod must be ready to count as available | 0 |
| `progressDeadlineSeconds` | when an update counts as stuck | 600 |
| `revisionHistoryLimit` | how many old ReplicaSets to keep | 10 |
| `terminationGracePeriodSeconds` | time until SIGKILL | 30 |
| PDB `minAvailable` / `maxUnavailable` | a limit on voluntary disruptions | — |
| PDB `unhealthyPodEvictionPolicy` | whether unready pods may be evicted | `IfHealthyBudget` |

> ⚠️ Check: the default values are taken from the Kubernetes documentation and were not printed from the API in these examples.

## Internals

A Deployment creates a new ReplicaSet and scales it up step by step while scaling the old one down, respecting `maxSurge` and `maxUnavailable`. A pod counts as available when it has been ready for at least `minReadySeconds`. A Service sees pods through EndpointSlices: only ready ones are included. The eviction API checks PDBs and answers `429` when the budget is exhausted; ordinary pod deletion does not check them.

## Gotchas

- **`maxSurge: 0` and `maxUnavailable: 0` together are forbidden:** the update could not progress.
- **Free resources are needed for the surge:** otherwise the new pod is `Pending` and the update stalls.
- **`kubectl rollout status` fails on timeout, but the update continues.**
- **A rollback does not restore ConfigMaps or database migrations** — only the pod template.
- **Keep-alive connections** to an old pod outlive its removal from the EndpointSlice.

> ⚠️ Check: the behaviour of long-lived connections depends on the client and the network plugin; not checked.

## Trade-offs and alternatives

- **Recreate:** simpler, but downtime.
- **Blue-green and canary:** controlled switching and checking on part of the traffic, more resources.
- **Argo Rollouts, Flagger:** metric-driven canary automation.

> ⚠️ Check: the capabilities of Argo Rollouts and Flagger — see the documentation; not run.

## Interview questions

<details><summary>1. Is a rolling update enough for zero downtime?</summary>

No: you need a readiness probe, suitable `maxUnavailable`/`maxSurge`, a pause before termination and SIGTERM handling.

→ [basics](basics.en.md#what-matters-here)

</details>

<details><summary>2. What happens without a readiness probe?</summary>

A pod counts as ready as soon as the container starts and gets traffic before it listens.

→ [basics](basics.en.md#a-naive-update)

</details>

<details><summary>3. Why `preStop: sleep`?</summary>

The pod is removed from the Service in parallel with termination; the pause lets the rules update.

→ [advanced](advanced.en.md#pod-termination)

</details>

<details><summary>4. What does `maxUnavailable: 0` do?</summary>

It does not let an old pod be removed until a new one is available.

→ [basics](basics.en.md#what-matters-here)

</details>

<details><summary>5. What does a PDB protect against?</summary>

Voluntary disruptions (eviction, drain), not failures and not `delete pod`.

→ [advanced](advanced.en.md#poddisruptionbudget)

</details>

<details><summary>6. What does the eviction API answer when the budget is exhausted?</summary>

A rejection (`429`): the eviction would violate the PDB.

→ [expert](expert.en.md#internals)

</details>

<details><summary>7. What happens when updating to a non-existent image with `maxUnavailable: 0`?</summary>

The new pod is not ready, the old ones keep serving; the update stalls.

→ [advanced](advanced.en.md#a-failed-update-and-rollback)

</details>

<details><summary>8. Can you set `maxSurge: 0` and `maxUnavailable: 0`?</summary>

No, the API rejects that combination.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Does `rollout undo` roll back ConfigMaps and the database?</summary>

No, only the pod template.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Why may a signal not reach the application?</summary>

The process is started through a shell without `exec`, so the shell receives SIGTERM.

→ [advanced](advanced.en.md#common-mistakes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [20 · GitOps](../../modules/20-gitops/overview.en.md)
- [21 · Troubleshooting](../../modules/21-troubleshooting/overview.en.md)

## Sources

- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Kubernetes: Specifying a Disruption Budget](https://kubernetes.io/docs/tasks/run-application/configure-pdb/)
