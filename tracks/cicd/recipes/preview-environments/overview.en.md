---
title: "Preview environments for pull requests"
lang: en
track: cicd
kind: recipe
doc: overview
slug: preview-environments
part: 3
levels: [1, 2, 3, 4]
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Preview environments for pull requests

🌐 [Русский](overview.ru.md) · **English**

> Every pull request gets its own copy of the application, removed when the pull request is closed.

## In short

The base is a namespace per pull request: create on open, update on push, delete on close. The production version adds quotas, a link comment, cleanup of forgotten environments and protection against code from forks. The scripts ran in a kind cluster with a preloaded image; the workflows passed actionlint, were not run on GitHub, and no DNS or Ingress was set up.

## Key ideas

- One pull request — one namespace — one delete command.
- Reruns are safe: the scripts are idempotent.
- Quotas stop environments from consuming the cluster.
- The `closed` event can be lost — periodic cleanup is required.
- A preview runs unreviewed code: isolate it from everything valuable.

## Minimal example

```bash
bash preview-up.sh 7 ghcr.io/owner/app:pr-7
bash preview-down.sh 7
```

## When to use and when not

| Situation | Solution |
|---|---|
| A web app that reviewers want to try | a preview per pull request |
| A library without a UI | tests, no environment needed |
| Heavy state and shared databases | a shared staging or isolated data copies |
| A static site | previews of the static hosting |
| GitOps already in place | the pull request generator of Argo CD ApplicationSet |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a namespace per pull request: create and delete |
| [2. Advanced theory](advanced.en.md) | quotas, a link comment, orphan cleanup, fork safety |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd preview-environments level 5` |
| 6. Tests | not created yet — `/learn cicd preview-environments level 6` |

## Related materials

- [11 · Deployment strategies](../../modules/11-deployment-strategies/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
- [GitHub CLI](../../tools/gh/overview.en.md)
- [Probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md)
