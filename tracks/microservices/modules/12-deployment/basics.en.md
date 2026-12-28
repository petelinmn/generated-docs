---
title: "Deploying microservices: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Deploying microservices: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What this module is about

Independent deployment ([01 · What microservices are](../01-what-are-microservices/overview.en.md)) means many releases, and so many chances to break something. If all instances are replaced at once and the version turns out bad, the whole system goes down. The module teaches how to release gradually and roll back quickly. By the end the reader can:

- explain rolling update, blue-green and canary release and choose the right one;
- separate deploying code from enabling a feature with a flag;
- understand the idea of GitOps.

The module relies on service independence ([01 · What microservices are](../01-what-are-microservices/overview.en.md)), health checks and metrics ([09 · Observability](../09-observability/overview.en.md)) and contract tests ([11 · Testing](../11-testing/overview.en.md)).

## An immutable image

Each service is built into a **container image** ([Docker](../../../docker/overview.en.md)): a package with code and dependencies. The rule: the image is **immutable** and passes through all environments without rebuilding; only the configuration differs. Then what was verified in a test environment is the same thing that runs in production. An orchestrator ([Kubernetes](../../../kubernetes/overview.en.md)) manages running the images.

## Rolling update

An analogy: repairing metro escalators one at a time. The others keep working, and if the repair goes badly it is stopped.

A **rolling update** replaces instances with the new version one by one; after each step it checks health and stops if it got worse.

```mermaid
flowchart LR
    A[10 × v1] --> B[9 × v1 + 1 × v2] --> C[8 × v1 + 2 × v2] --> D[... 10 × v2]
    C -. health check failed .-> H[halt and roll back]
```

Example: 10 instances, and the new version fails half of its requests.

| Strategy | Replaced before stopping | Share of requests on the new version | Expected error rate across the system |
|---|---|---|---|
| all at once | 10 of 10 | 100% | 50% |
| one by one with a check, threshold 5% | 2 of 10, then halt | 20% at the second step | about 10% at that step |


### Walkthrough

- "All at once" replaces every instance with the bad version: half of the requests fail. Rollback is possible, but users are already hurt.
- A rolling update with a check halts after two instances of ten. The other 8 stay on the working version.
- The halt condition is an error rate above a threshold (5% here). Without a health check a rolling update gives no protection: it just ships the bad version more slowly.


## Blue-green

**Blue-green** keeps two full sets: the current one ("blue") and the new one ("green"). The new one is checked while it receives no traffic, then the router switches **entirely** to it. Rollback is switching back.

```mermaid
flowchart LR
    U[Users] --> R{Router}
    R -->|now| B[Blue: v1]
    R -.->|after the switch| G[Green: v2]
```

Pros: instant switching and rollback, checking before traffic. Cons: a double set of resources during the release; the shared database must support both versions.

## Canary release

A **canary** sends a small share of traffic (say 5%) to the new version and compares its metrics with the stable one. If all is well the share grows, if not the traffic goes back.

```mermaid
flowchart LR
    U[1000 requests] --> R{Router}
    R -->|95%| S["stable v1<br/>about 1% errors"]
    R -->|5%| C["canary v2<br/>about 20% errors"]
    S --> M[compare metrics]
    C --> M
    M -->|canary is worse| B[return traffic to v1]
    M -->|not worse| G[increase the share]
```

| Canary share | Requests to v2 out of 1000 | Of them failing (about 20%) |
|---|---|---|
| 5% | about 50 | about 10 |
| 50% | about 500 | about 100 |
| 100% | 1000 | about 200 |


### Walkthrough

- At a 5% share the canary gets about 50 requests of 1000; its error rate is many times higher than the stable version's.
- The difference is obvious in the metrics, and about ten requests in a thousand are affected. Rolled out to everyone, the bad version would hit a fifth of the traffic.
- The limit: a canary needs observability ([09 · Observability](../09-observability/overview.en.md)) and enough traffic for the difference to show.


## Feature flag

Sometimes a problem is better not rolled back by a deployment. A **feature flag** is a condition in the code that turns a feature on without a new deployment. Code with the new capability is shipped switched off, then turned on for testers, then for everyone. On trouble the feature is switched off at once.

```mermaid
stateDiagram-v2
    [*] --> Off: code is deployed
    Off --> Testers: add ada to the list
    Testers --> Everyone: turn on the global flag
    Everyone --> Off: reset the flag and the list
```

| State | What `ada` (a tester) sees | What `bob` sees |
|---|---|---|
| off | old checkout | old checkout |
| testers only | new | old |
| everyone | new | new |
| off again | old | old |


### Walkthrough

- At first the new checkout is off for everyone.
- Then it is on for the tester `ada` but not for `bob`; then on for everyone.
- Switching off must also reset per-user enablement. If only the global flag is reset, the tester list keeps working: a flag must switch off completely.
- Deploying code and enabling a capability are separated: a release stops being a risk event.


## GitOps

**GitOps** is an approach in which the desired state of an environment (image versions, settings) is stored in Git. An operator in the cluster watches the repository and brings the cluster into line. A release is a commit, a rollback is reverting a commit. This gives history, change review and reproducibility.

## A scenario: releasing a new version of the payment service

The payment team has prepared version 2: a new way of computing the fee. Let us follow the version to all users.

### Build and checks

A commit starts the pipeline: build, unit and component tests, contract checks ([11 · Testing](../11-testing/overview.en.md)), image build. The image gets a unique tag (for example the commit hash) and does not change afterwards. Exactly it is rolled out to the test environment.

### Release to a small share of traffic

In production a canary is created: version 2 receives 5 % of requests. The pipeline compares the canary's metrics with the stable version: error share, p99, the business metric "share of successful payments" ([09 · Observability](../09-observability/overview.en.md)). If the difference is within acceptable limits, the share grows: 25 %, 50 %, 100 %. If not, traffic returns to version 1 and the version 2 image stays for analysis.

### Enabling the feature separately

The new fee computation is hidden behind a feature flag. The version 2 code already runs for everyone, but the computation is enabled only for employees. A week later it is enabled for 10 % of customers, then for all. On problems the flag is switched off within seconds without a new rollout.

### Database migration

Version 2 needs a new column `fee_model`. The migration follows expand/contract: the column is added in advance (the old version ignores it), version 2 starts using it, and only after the full release and removal of version 1 are obsolete columns dropped. So both versions work with one database during the release.

### What can go wrong and how it is caught

| Problem | How it is caught | What the system does |
|---|---|---|
| the new version does not start | the readiness probe fails | no traffic is sent, the update stops |
| errors grow after release | canary metric analysis | an automatic rollback |
| a business logic error with healthy metrics | a business metric (share of payments) | a rollback or flag switch-off |
| an incompatible migration | a schema compatibility test, the canary | the release stops |

### Rollback

Rolling back code is returning to the previous image, which is fast. Rolling back data is harder: if version 2 wrote data in a new format, version 1 must understand it. So the data format stays compatible during the release, and irreversible changes are postponed to the contract stage.

### Environment state in Git

The image version, the number of replicas and the settings live in a configuration repository. An operator brings the cluster to the state from Git. A release is a commit, a rollback is reverting it, and "who changed the version and when" is visible from the history.

### What to automate first

1. Image build and tests on every commit.
2. Rolling out to the test environment without manual steps.
3. Readiness checks and rollback when they fail.
4. Then the canary and automatic metric analysis.

Manual steps in the release process are the main source of errors: they are removed first.

## When to use

| Situation | Strategy |
|---|---|
| an ordinary release, health checks exist | rolling update |
| instant switching and rollback are needed | blue-green |
| a risky change, metrics must be compared | canary |
| you want to enable a feature by group and switch it off instantly | feature flag |
| not suitable: replacing all instances at once | any error is seen by everyone |

Comparison of strategies:

| Criterion | Rolling | Blue-green | Canary |
|---|---|---|---|
| resources | almost no headroom | double set | small headroom |
| rollback speed | minutes | instant | fast |
| user reach on error | grows step by step | all after the switch | small share |
| complexity | low | medium | high (metrics, routing) |

Platforms: [Kubernetes](../../../kubernetes/overview.en.md), pipelines: [CI/CD](../../../cicd/overview.en.md).

## Try it yourself

1. In the canary example the share is raised to 50%. How many requests of 1000 are affected?
2. In the flag example only the global flag is reset, not the tester list. What does `ada` see?
3. How many instances are needed during a blue-green release if the service runs on 10?

<details><summary>Answers</summary>

1. About 100 (against 10 at 5%): the larger the share, the larger the damage from a bad version.
2. The new checkout: the tester list is still there. A flag must reset everything.
3. About 20: two full sets (current and new) during the switch.

</details>


## Common beginner mistakes

- ❌ Rolling out to 100 % without health checks.
- ❌ Rebuilding the image for each environment.
- ❌ A canary without metrics to compare.
- ❌ Feature flags that are forgotten and never removed.
- ❌ A database migration that breaks the previous code version.

## Summary

- Gradual strategies lower the risk: rolling update, blue-green, canary.
- Stopping an update is decided by health checks and metrics.
- A feature flag separates deployment from enabling.
- The image is immutable; only configuration differs.
- GitOps: the desired state is in Git, a release is a commit.

**Next:** how to move from a monolith to such a system gradually is in module [13 · Migration from a monolith](../13-migration/overview.en.md).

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
