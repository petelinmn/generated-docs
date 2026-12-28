---
title: "GitOps in the pipeline"
lang: en
track: cicd
kind: module
doc: overview
slug: 13-gitops
part: 3
levels: [1, 2, 3, 4]
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitOps in the pipeline

🌐 [Русский](overview.ru.md) · **English**

> How CI and GitOps share the work: CI builds an image and changes one line in the configuration repository, an agent in the cluster brings the cluster to that state itself.

## In short

**GitOps** — the desired state of the system is stored in Git, and an agent in the cluster (Argo CD, Flux) continuously applies it. For CI this means: instead of `kubectl apply` from the pipeline — a commit with a new image tag to the **configuration repository**. Environments are directories (kustomize overlays), promotion is a tag change in the next environment's directory, rollback is `git revert`. Argo CD itself is covered in detail in [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.en.md); here — the pipeline side.

## Key ideas

- Pull instead of push: CI has no access to the cluster, only to Git.
- Code and configuration are in different repositories with different permissions.
- Environments are directories on one branch, not branches.
- CI changes the image tag; the agent syncs.
- Promotion to production is a reviewed PR.
- Immutable tags (a version, a SHA, a digest), never `latest`.

## Minimal example

```yaml
# shop-config/overlays/staging/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-staging
resources:
- ../../base
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

After the build CI changes `newTag` and commits — Argo CD or Flux rolls it out.

## When it is needed and when not

| Situation | Approach |
|---|---|
| Kubernetes, several environments and clusters | GitOps (Argo CD, Flux) |
| An audit of "who rolled out what and when" is mandatory | GitOps: the history is Git |
| One server or a PaaS without Kubernetes | push from CI is simpler |
| Rollouts happen more often than PRs can be reviewed | GitOps with automatic tag updates in staging |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | pull versus push, a config repository, environments as overlays, CI updates the tag |
| [2. Advanced theory](advanced.en.md) | promotion through PRs, pipeline races, tokens for another repository, Flux image automation and Argo CD Image Updater |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 13-gitops level 5` |
| 6. Tests | not created yet — `/learn cicd 13-gitops level 6` |

## Related materials

- Argo CD in detail: [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.en.md), overlays: [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/overview.en.md)
- Before: [11 · Deployment strategies](../11-deployment-strategies/overview.en.md), [08 · Containers in CI](../08-containers-in-ci/overview.en.md)
- Next: [14 · Pipeline security](../14-pipeline-security/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Cloud: infrastructure as code](../../../cloud/modules/10-infrastructure-as-code/overview.en.md)
