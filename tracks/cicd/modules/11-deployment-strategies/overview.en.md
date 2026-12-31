---
title: "Deployment strategies"
lang: en
track: cicd
kind: module
doc: overview
slug: 11-deployment-strategies
part: 2
levels: [1, 2, 3, 4]
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Deployment strategies

🌐 [Русский](overview.ru.md) · **English**

> How to roll out a new version without downtime and with a fast rollback: rolling, blue-green, canary, feature flags and compatible DB migrations.

## In short

A deployment strategy decides **how** a new version replaces the old one: all copies at once (recreate), in batches (rolling update), by switching between two environments (blue-green) or through a small share of traffic with a metrics check (canary). Feature flags separate shipping code from enabling a feature. Database migrations are done in several steps (expand/contract) so that the old and new versions work with one schema.

## Key ideas

- Deploy means installing the code; release means enabling it for users. They can be separated.
- Zero downtime almost always means both versions run for a while.
- Blue-green gives an instant rollback at the cost of double resources.
- A canary limits damage with a share of traffic, but needs automated metrics analysis.
- Rollback must be as automated as the rollout.
- The DB schema changes in a backward-compatible way: expand → migrate → contract.

## Minimal example

Blue-green on nginx: check the idle color and switch the proxy.

```bash
#!/usr/bin/env bash
# Blue-green switch: smoke-test the idle color, then point the proxy at it.
set -euo pipefail
target=$1                                   # blue | green
conf=proxy/default.conf

docker exec learn-proxy wget -qO- "http://learn-app-$target:8000/" >/dev/null \
  || { echo "smoke test failed for $target, proxy unchanged"; exit 1; }

sed -i -E "s/learn-app-(blue|green)/learn-app-$target/" "$conf"
docker exec learn-proxy nginx -t -q
docker exec learn-proxy nginx -s reload
echo "proxy -> $target"
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Strategy | When |
|---|---|
| Recreate | downtime is acceptable, versions are incompatible, dev environments |
| Rolling update | the default for stateless services in Kubernetes |
| Blue-green | an instant rollback is needed, resources suffice for two environments |
| Canary | high traffic and good metrics; the cost of a mistake is high |
| Feature flags | a feature is partly ready or is enabled by user segment |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | recreate, rolling, blue-green, canary, rollback — run on nginx |
| [2. Advanced theory](advanced.en.md) | automated canary analysis, feature flags, expand/contract DB migrations, promotion across environments, Argo Rollouts |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 11-deployment-strategies level 5` |
| 6. Tests | not created yet — `/learn cicd 11-deployment-strategies level 6` |

## Related materials

- Before: [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md) (environment protection), [10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)
- Rolling update in Kubernetes: [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- Reliability: [System design: reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- Next: [13 · GitOps](../13-gitops/overview.en.md)
- Environments and review apps in GitLab: [12 · GitLab CI/CD](../12-gitlab-ci/overview.en.md)
- [Deploying to Kubernetes](../../recipes/deploy-to-kubernetes/overview.en.md)
- [Preview environments for pull requests](../../recipes/preview-environments/overview.en.md)
- [Cloud: Azure fundamentals](../../../cloud/modules/01-cloud-fundamentals/overview.en.md)
- [Cloud: compute](../../../cloud/modules/03-compute/overview.en.md)
- [Cloud: multicloud and migration](../../../cloud/modules/17-multicloud-and-migration/overview.en.md)
- [13 · Deployment (Django)](../../../django/modules/13-deployment/overview.en.md)
