---
title: "Deploying to Kubernetes"
lang: en
track: cicd
kind: recipe
doc: overview
slug: deploy-to-kubernetes
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Deploying to Kubernetes

🌐 [Русский](overview.ru.md) · **English**

> A pipeline that rolls a built image out to a cluster, waits for the result and restores the previous version on failure.

## In short

The minimum is `kubectl apply` plus a mandatory `rollout status`. The production version separates environments with Kustomize, rolls back on failure and runs with narrow permissions. All `kubectl` commands ran in a kind cluster (Kubernetes 1.37); the `learn/web` images were preloaded into the node and tag `v3` is deliberately missing. The workflows passed actionlint and were not run on GitHub.

## Key ideas

- `apply` only records the desired state; `rollout status` gives the outcome.
- `maxUnavailable: 0` and a readiness probe keep the old version until the new one is ready.
- One set of manifests; environment differences live in overlays.
- A rollback in the cluster does not change git: fix that too.
- The pipeline needs rights in its own namespace only.

## Minimal example

```bash
kubectl apply -k k8s/overlays/staging
kubectl -n staging rollout status deployment/web --timeout=120s
```

## When to use and when not

| Situation | Solution |
|---|---|
| A few services, one cluster | push from the pipeline, this recipe |
| Many clusters, audit, drift | [GitOps](../../modules/13-gitops/overview.en.md) |
| Heavy parameterisation, third-party charts | Helm |
| Gradual traffic, canary | [deployment strategies](../../modules/11-deployment-strategies/overview.en.md) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a manifest, kubectl apply and rollout status |
| [2. Advanced theory](advanced.en.md) | environments with Kustomize, rollback, checks, pipeline permissions |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd deploy-to-kubernetes level 5` |
| 6. Tests | not created yet — `/learn cicd deploy-to-kubernetes level 6` |

## Related materials

- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [13 · GitOps](../../modules/13-gitops/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [Kubernetes Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
