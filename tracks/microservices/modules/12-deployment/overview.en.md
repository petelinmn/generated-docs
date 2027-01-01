---
title: "Deploying microservices"
lang: en
track: microservices
kind: module
doc: overview
slug: 12-deployment
part: 2
levels: [1, 2, 3, 4]
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Concepts as of 2026-12"
status: draft
updated: 2026-12-28
---

# Deploying microservices

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Independent deployment is the main promise of microservices and also the main source of risk: there are many releases and each can break the system. Safety comes from gradual release techniques: a rolling update with health checks, blue-green, canary releases and feature flags. Deployment is separated from enabling a feature, and the cluster state is described in Git and applied automatically (GitOps).

## Key ideas

- Each service is built, tested and released by its own pipeline.
- A container image is immutable: the same image passes through all environments.
- A rolling update replaces instances one by one and stops when health degrades.
- Blue-green keeps two sets: switching is instant, rollback is switching back.
- A canary sends a small share of traffic to the new version and compares metrics.
- A feature flag separates deploying code from enabling a capability.
- GitOps: the desired state lives in Git, an operator brings the cluster into line.

## Minimal example

A rolling update with a health check against replacing every instance at once.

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


## When to use and when not

- ✅ Many releases a day: gradual strategies and automatic rollback.
- ✅ A risky change: a canary and a feature flag.
- ❌ Do not roll out to 100 % at once without health checks.
- ❌ Do not change the database schema incompatibly in one step: safe steps are needed.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | rolling update, canary, feature flag on diagrams |
| [2. Advanced](advanced.en.md) | blue-green, database migrations (expand/contract), GitOps, pipelines |
| [3. Expert](expert.en.md) | rollback and data, gotchas, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: testing](../11-testing/overview.en.md)
- Next module: [13 · Migration from a monolith](../13-migration/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [11 · Delivery (Go microservices)](../../../go-microservices/modules/11-delivery/overview.en.md)
