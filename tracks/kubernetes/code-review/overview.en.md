---
title: "Code review: Kubernetes"
lang: en
track: kubernetes
kind: code-review
doc: overview
slug: code-review
tags: [code-review]
versions: "Kubernetes 1.34 manifests (kubeconform, PyYAML); nothing is applied to a cluster"
status: draft
updated: 2026-12-16
---


# Code review: Kubernetes

🌐 [Русский](overview.ru.md) · **English**

Code review practice: you get a change from a pull request with its requirements, and problems are planted in it. The topics are mixed and not named in advance, as in a real review.

## How to work through it

1. Read the context: some errors are visible only from the requirements.
2. Write down your comments: the line, what will happen, how serious it is, how to fix it.
3. Open the walkthrough and compare. Count both misses and false alarms: every task has code that looks suspicious but is correct.

## Severity of comments

| Severity | Meaning |
|---|---|
| Blocker | A wrong result, lost money or data, a hang, a security hole. Must not be merged |
| Important | A requirement is broken, there will be a problem under load or in a rare case. Fix before merging |
| Minor | Readability and style. Does not block |

## Tasks

| Task | Difficulty | Part |
|---|---|---|
| [01 · A Deployment and a Service for a web application](01-shop-web-deployment.en.md) | 🟢 | 1 |
| [04 · Configuration and a password for billing-worker](04-billing-worker-config.en.md) | 🟢 | 1 |
| [02 · Nightly cleanup: a CronJob and its permissions](02-nightly-cleanup-cronjob.en.md) | 🟡 | 2 |
| [05 · A cache cluster: a StatefulSet and storage](05-cache-store-statefulset.en.md) | 🟡 | 2 |
| [03 · Rolling out orders-api: HPA, PDB and probes](03-orders-api-rollout.en.md) | 🔴 | 3 |
| [06 · Publishing the shop: an Ingress and a NetworkPolicy](06-shop-ingress-networkpolicy.en.md) | 🔴 | 3 |

The original and the fixed code with tests are in [code/](code/). Do not look there before the walkthrough.

## How to run the tests

From the repository root:

```bash
cd tracks/kubernetes/code-review/code
python -m pip install pyyaml   # once; kubeconform must be on PATH too
bats tests                      # the manifests are only parsed and validated: no cluster is touched
```

## Related materials

- [Kubernetes track](../overview.en.md)
