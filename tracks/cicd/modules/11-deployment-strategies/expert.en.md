---
title: "Deployment strategies: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Deployment strategies: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

### Strategy comparison

| Strategy | Downtime | Versions at once | Extra resources | Rollback speed | Risk for users |
|---|---|---|---|---|---|
| Recreate | yes | no | no | a new rollout | everyone at once |
| Rolling update | no | yes, during the rollout | `maxSurge` | a new rollout in reverse | grows during the rollout |
| Blue-green | no | no (whole switch) | ×2 during the rollout | instant | everyone at once after the switch |
| Canary | no | yes, for long | a share of copies | instant (weight) | a share of traffic |
| Shadow (mirroring) | no | yes | ×2 | not needed — new version responses are not returned | none, but side effects (DB writes) are dangerous |
| Feature flag | no | one code version | no | turn the flag off | a user segment |

### Rolling update in Kubernetes

| Field | Default | Meaning |
|---|---|---|
| `strategy.type` | `RollingUpdate` | or `Recreate` |
| `maxSurge` | 25%, rounded up | pods above `replicas` |
| `maxUnavailable` | 25%, rounded down | pods that may be missing |
| `minReadySeconds` | 0 | how long a pod must be ready to count as available |
| `progressDeadlineSeconds` | 600 | after that — condition `Progressing=False`, reason `ProgressDeadlineExceeded` |
| `revisionHistoryLimit` | 10 | old ReplicaSets kept for rollback |

| `replicas` | `maxSurge` 25% (up) | `maxUnavailable` 25% (down) | Pods during the update |
|---|---|---|---|
| 4 | 1 | 1 | from 3 to 5 |
| 3 | 1 | 0 | from 3 to 4 |
| 10 | 3 | 2 | from 8 to 13 |
| 1 | 1 | 0 | from 1 to 2 |

When `progressDeadlineSeconds` is exceeded, Kubernetes only reports the status, and `kubectl rollout status` exits non-zero. The pipeline does the rollback (`kubectl rollout undo`).

### Argo Rollouts

| Field | Meaning |
|---|---|
| `canary.steps[].setWeight` | the new version's share, % |
| `canary.steps[].pause` | `{duration: 10m}` (units `s`, `m`, `h`, seconds by default) or `{}` — indefinitely |
| `canary.analysis` | background analysis; failure aborts the rollout |
| `blueGreen.activeService` | the mandatory Service that receives traffic |
| `blueGreen.previewService` | a Service to check the new version without user traffic |
| `blueGreen.autoPromotionEnabled` | `true` by default — switch as soon as the new ReplicaSet is ready |
| `blueGreen.scaleDownDelaySeconds` | 30 — how long to wait before scaling down the old ReplicaSet |

### Feature toggle categories

| Category | Purpose | Longevity |
|---|---|---|
| Release | ship unfinished code disabled | days, a week or two |
| Experiment | A/B tests | until a statistically significant result |
| Ops | control system behavior, kill switch | usually short; kill switches — long |
| Permissioning | features for specific users (premium, beta) | years |

## Internals

- **Switching in nginx.** `nginx -s reload` checks the configuration, starts new worker processes with the new configuration and tells the old ones to shut down: they stop accepting new connections and finish the current requests. That is why the blue-green switch loses no requests.
- **Weights in upstream.** The balancer distributes requests in proportion to `weight`; the share is per request, not per user.
- **Rollback in Kubernetes.** Every pod template change creates a new ReplicaSet; `rollout undo` scales the previous ReplicaSet back up with the same rolling update.
- **Canary analysis.** The canary and the control (the rest of the system) get traffic of the same nature; a few key metrics are compared over an interval no longer than the canary itself, plus absolute SLO thresholds.

## Gotchas

### A canary without user affinity

nginx weights work per request: one user lands on 1.0, then on 2.0 (in the setup all 1000 requests came from one client — `901 1.0` and `99 2.0`). For features with state in the UI you need affinity: `hash $cookie_user consistent;` in the upstream, a header or a cookie in ingress/mesh routing.

### Contract while old code still writes

The column was dropped while a version that still writes it is running — an error (`v2: ERROR table users has no column named name` in the [example](advanced.en.md#db-migrations-expand-and-contract)). First roll out a version that does not touch the old column, then contract.

### Backfill before the rollout ends

Rows written by the old version **during** the rollout have no value in the new column (`(None,)` in the example). The backfill is repeated after the old version is gone, or a trigger fills the new column.

### A code rollback does not roll back the schema

A "drop column" migration in the same rollout as the code: a code rollback returns a version that needs this column. Migrations must be compatible with both the current and the previous code version.

### A canary without traffic

At night the canary got 140 requests and 0 errors. That is not "0% errors" but no data:

```console
$ python scripts/canary_check.py metrics/quiet.json    # {"canary": {"requests": 140, "errors": 0}, …}
ROLLBACK: not enough traffic: 140 < 500
```

A minimum amount of traffic is a mandatory part of the analysis.

### A smoke test through the proxy

Checking `curl https://example.com/health` before a blue-green switch checks the **old** version. Check the new color directly (like `wget http://learn-app-$target:8000/` in `switch.sh`) or through a preview address.

### A random flag instead of a hash

`random.random() < 0.1` on every request enables the feature for 10% of **requests**, not users: the UI flickers between versions. You need a deterministic hash of the user.

## Trade-offs and alternatives

- **Rolling** — free and the default, but rollback is as slow as the rollout.
- **Blue-green** — instant rollback and a check before traffic; the cost is double resources and a shared DB that still needs compatible migrations.
- **Canary** — minimal damage, but needs metrics, enough traffic and automated analysis.
- **Feature flags** — separate release from rollout and give the fastest rollback; the cost is branches in code and debt from forgotten flags.
- **Progressive delivery** (Argo Rollouts, Flagger) — canary and analysis as a controller in the cluster instead of CI steps; combines well with GitOps ([13 · GitOps](../13-gitops/overview.en.md)).

## Interview questions

<details><summary>1. How does deployment differ from release?</summary>

Deployment installs a new version on servers; release is the moment users get the change. Feature flags and canaries separate them: the code is already in production, but the feature is not enabled for everyone.

→ [basics](basics.en.md#deployment-and-release)

</details>

<details><summary>2. Compare recreate and rolling update.</summary>

Recreate stops all old copies, then starts new ones — downtime, but no version mixing. Rolling replaces copies in batches — no downtime, but both versions run for a while.

→ [basics](basics.en.md#recreate-and-rolling-update)

</details>

<details><summary>3. How does blue-green work and what does it cost?</summary>

Two identical environments; the new version goes into the idle one, is checked, then traffic is switched entirely. Rollback is switching back. The cost is double resources during the rollout.

→ [basics](basics.en.md#blue-green)

</details>

<details><summary>4. How does a canary differ from blue-green?</summary>

A canary moves a small share of traffic to the new version and compares metrics with the rest, then increases the share. Blue-green switches everything at once.

→ [basics](basics.en.md#canary-release)

</details>

<details><summary>5. How does CI decide whether to promote a canary or roll it back?</summary>

An analysis compares canary metrics with the baseline (errors, latency) against thresholds; the job fails on degradation, the rollback job runs on `if: failure()`.

→ [advanced](advanced.en.md#automated-canary-analysis)

</details>

<details><summary>6. Why can a column not be renamed in one migration during a rolling update?</summary>

During the rollout the old and new versions both run; the old one uses the old name and fails. You need the expand → migrate → contract sequence.

→ [advanced](advanced.en.md#db-migrations-expand-and-contract)

</details>

<details><summary>7. When can the old column be dropped?</summary>

When no running version reads or writes it — usually after one more rollout that stopped touching it.

→ [expert](expert.en.md#contract-while-old-code-still-writes)

</details>

<details><summary>8. How do you make a percentage flag rollout stable for a user?</summary>

Deterministic hashing of `flag:user` into a 0–99 bucket compared with the percentage. As the percentage grows, enabled users stay enabled.

→ [advanced](advanced.en.md#feature-flags)

</details>

<details><summary>9. Which feature toggle categories does Pete Hodgson describe?</summary>

Release, experiment, ops and permissioning; they differ in longevity and in how dynamically they change.

→ [expert](expert.en.md#feature-toggle-categories)

</details>

<details><summary>10. Does a code rollback roll back the database?</summary>

No. If a migration is incompatible with the old code, rolling back the application breaks it. That is why migrations are made backward compatible and separated from code rollouts.

→ [expert](expert.en.md#a-code-rollback-does-not-roll-back-the-schema)

</details>

<details><summary>11. Why does a canary need a minimum amount of traffic?</summary>

On a small sample the error rate is random: 0 errors in 140 requests proves nothing. An analysis without a minimum gives a false "all good".

→ [expert](expert.en.md#a-canary-without-traffic)

</details>

<details><summary>12. What does Kubernetes do when `progressDeadlineSeconds` is exceeded?</summary>

It sets the `Progressing=False` condition with reason `ProgressDeadlineExceeded`, and `kubectl rollout status` exits non-zero. It does not roll back itself: the pipeline does that.

→ [expert](expert.en.md#rolling-update-in-kubernetes)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/expert.en.md)
- [System design: reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)

## Sources

- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
- [Argo Rollouts: Canary](https://argo-rollouts.readthedocs.io/en/stable/features/canary/)
- [Argo Rollouts: BlueGreen](https://argo-rollouts.readthedocs.io/en/stable/features/bluegreen/)
- [Pete Hodgson: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Martin Fowler: ParallelChange](https://martinfowler.com/bliki/ParallelChange.html)
- [nginx: Controlling nginx](https://nginx.org/en/docs/control.html)
- [Google SRE Workbook: Canarying releases](https://sre.google/workbook/canarying-releases/)
