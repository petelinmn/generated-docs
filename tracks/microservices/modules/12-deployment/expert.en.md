---
title: "Deploying microservices: expert"
lang: en
track: microservices
kind: module
doc: expert
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Deploying microservices: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced](advanced.en.md) levels.

## Under the hood

A rolling update in an orchestrator is governed by two parameters: how many instances may be temporarily added above the needed number (surge) and how many may be temporarily lost (unavailable). The orchestrator creates a new instance, waits for its readiness, then removes the old one. These numbers regulate speed and risk.

**Blue-green and canary** are implemented at the routing level: a load balancer, gateway or service mesh ([14 · Sidecar and service mesh](../14-sidecar-and-service-mesh/overview.en.md)) distributes traffic by weights. For a canary the weights change on a schedule, and metric analysis decides whether to continue.

**GitOps** rests on a reconciliation loop: the operator compares the desired state from Git with the actual one and removes the difference; manual changes in the cluster are overwritten.

## Reference

| Concept | Meaning |
|---|---|
| rolling update | a stage-by-stage replacement of instances |
| surge / unavailable | instance headroom / allowed loss during the update |
| blue-green | two sets, switching entirely |
| canary | a small share of traffic to the new version |
| feature flag | enabling a feature without deployment |
| expand/contract | compatible staged migrations |
| readiness / liveness | ready to accept traffic / is the process alive |
| reconciliation | bringing the actual state into line with the desired one |
| progressive delivery | gradual release with automatic analysis |

## Gotchas

### Data migration and rollback

Rolling back code is easy, rolling back data is not. If the new version wrote data in a new format, the old one may not understand it. So formats are supported in both directions for the duration of the release.

### Two versions at once

During a release requests can hit both versions. API and event contracts must be backward and forward compatible ([15 · Versioning and contract evolution](../15-versioning-and-evolution/overview.en.md)).

### A canary without traffic

On small traffic the metric difference is statistically invisible. A canary needs enough requests or artificial load.

### Flag clutter

Forgotten flags multiply behaviour combinations and complicate testing. An owner and a removal date are needed.

### Configuration drift

Manual edits in the cluster are not reflected in Git; the next sync overwrites them or, conversely, hides the drift. In GitOps changes are made only through the repository.

## Trade-offs and alternatives

| Approach | Strengths | Weaknesses |
|---|---|---|
| rolling update | simple, no headroom | part of the users see the failure, rollback is stepwise |
| blue-green | instant rollback | double resources, a shared database |
| canary | small risk, metric comparison | complexity, needs traffic |
| feature flag | instant switch-off | conditional code, flag bookkeeping |

The trade-off: **speed and simplicity versus safety**. The riskier the change, the more gradual the release.

## Interview questions

## Deployment checklist

1. The image is immutable and the same in all environments; configuration is separate.
2. There are readiness and health checks that stop the update.
3. Rollback is automated and tested.
4. Risky changes go through a canary or a feature flag.
5. Database migrations are compatible with the previous and next code versions.
6. The environment state is described in Git and applied automatically.
7. Feature flags are tracked and removed after release.

## Interview questions

<details><summary>1. How does a rolling update differ from blue-green?</summary>

A rolling update replaces instances one by one within one set; blue-green keeps two sets and switches traffic entirely, rolling back by switching back.

</details>

<details><summary>2. What is a canary release?</summary>

Directing a small share of traffic to the new version and comparing metrics with the stable one; on good results the share grows, on bad ones it is returned.

</details>

<details><summary>3. Why feature flags?</summary>

They separate deploying code from enabling a capability: enable by group and switch off instantly without a new release.

</details>

<details><summary>4. What is GitOps?</summary>

The desired environment state is stored in Git and an operator brings the cluster to it; a release is a commit, a rollback is reverting a commit.

</details>

<details><summary>5. How to change a database schema safely during a rolling update?</summary>

Expand/contract: add the new, switch over and only then remove the old; each step is compatible with neighbouring code versions.

</details>

<details><summary>6. Why a readiness probe during an update?</summary>

So a new instance gets no traffic until it is ready; without it there will be errors at release time.

</details>

<details><summary>7. Why must an image be immutable?</summary>

So that what was verified in tests is the same artifact that runs in production; differences are only in configuration.

</details>

<details><summary>8. When is blue-green bad?</summary>

When holding double resources is costly or when a shared database is not compatible with both versions.

</details>

<details><summary>9. Gotcha: is rolling back code always safe?</summary>

No: if the new version wrote data in a new format or an incompatible migration was applied, the old version may not work.

</details>

<details><summary>10. Gotcha: will a 1 % canary always reliably reveal a problem?</summary>

No: on small traffic the metric difference is statistically invisible; a sufficient sample is needed.

</details>

## Related materials

- [Previous module: testing](../11-testing/overview.en.md)
- Next module: [13 · Migration from a monolith](../13-migration/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Kubernetes. Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [Martin Fowler. BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler. CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler. Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [OpenGitOps. Principles](https://opengitops.dev/)
