---
title: "Self-hosted runners"
lang: en
track: cicd
kind: module
doc: overview
slug: 16-self-hosted-runners
part: 3
levels: [1, 2, 3, 4]
tags: [ci,github-actions,self-hosted-runner,ephemeral-runner,arc,kubernetes,autoscaling]
versions: "GitHub Actions, actions/runner, ARC gha-runner-scale-set 0.15, actionlint 1.7"
status: draft
updated: 2026-12-28
---

# Self-hosted runners

🌐 [Русский](overview.ru.md) · **English**

> Your own machines for GitHub Actions: when they are needed, how to register them and choose them with `runs-on`, why a runner must be ephemeral and how to scale runners in Kubernetes with Actions Runner Controller.

## In short

A **self-hosted runner** is your machine (a VM, a server, a pod) running the `actions/runner` application: it connects to GitHub over HTTPS by itself and picks up jobs. It is needed for special hardware, access to the internal network and large volumes. The main risk is state left between jobs. The solution is **ephemeral** runners (one job — one clean machine); in Kubernetes **Actions Runner Controller (ARC)** creates them automatically.

## Key ideas

- The runner connects to GitHub itself (outbound HTTPS 443) — no inbound ports are needed.
- `runs-on` chooses a runner that has **all** listed labels.
- A persistent runner accumulates state: files, caches, swapped tools.
- Self-hosted is only for trusted code; for public repositories it is dangerous.
- `--ephemeral` and JIT: the runner runs one job and disappears.
- ARC: runner pods on demand, from `minRunners` to `maxRunners`.
- Minutes are free, machines and administration are not.

## Minimal example

```yaml
jobs:
  train:
    runs-on: [self-hosted, linux, gpu]
```

The job goes only to a runner with the labels `self-hosted`, `linux` and `gpu`. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to choose |
|---|---|
| Regular builds and tests | GitHub-hosted |
| GPU, a special architecture, large machines | self-hosted or larger runners |
| Access to internal systems without exposing them | self-hosted in the internal network |
| A public repository with PRs from forks | GitHub-hosted |
| You already have Kubernetes and need autoscaling | ARC |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | why your own runners, registration, labels and runs-on, the danger of persistent runners |
| [2. Advanced theory](advanced.en.md) | ephemeral and JIT runners, Actions Runner Controller in Kubernetes, groups, cost |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 16-self-hosted-runners level 5` |
| 6. Tests | not created yet — `/learn cicd 16-self-hosted-runners level 6` |

## Related materials

- Basics: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Before: [14 · Pipeline security](../14-pipeline-security/overview.en.md), [15 · Supply chain](../15-supply-chain/overview.en.md)
- Kubernetes: [Helm](../../../kubernetes/modules/13-helm/overview.en.md), [Autoscaling](../../../kubernetes/modules/15-autoscaling/overview.en.md)
- Next: [17 · Performance and monorepos](../17-performance-and-monorepos/overview.en.md)
