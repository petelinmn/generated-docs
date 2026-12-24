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
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

```python
# Rolling update with a health gate vs replacing everything at once.
import random
random.seed(3)

def handle(version):
    return version != "v2-bad" or random.random() > 0.5      # the bad build fails half of the requests

def deploy(gate, instances=10, per_step=20):
    versions = ["v1"] * instances
    failed = total = 0
    for step in range(1, instances + 1):
        # replace one instance per step (all-at-once: all of them in the first step)
        upto = step if gate else instances
        for i in range(upto):
            versions[i] = "v2-bad"
        for _ in range(per_step):
            total += 1
            failed += not handle(random.choice(versions))
        if gate and failed / total > 0.05:
            return f"gated rolling : halted after {step}/{instances} instances, failed {failed}/{total}"
        if not gate and step == 1:
            break
    return f"all at once   : replaced {instances}/{instances}, failed {failed}/{total}"

print(deploy(gate=False))
print(deploy(gate=True))
```

Output:

```text
all at once   : replaced 10/10, failed 13/20
gated rolling : halted after 2/10 instances, failed 6/40
```

## When to use and when not

- ✅ Many releases a day: gradual strategies and automatic rollback.
- ✅ A risky change: a canary and a feature flag.
- ❌ Do not roll out to 100 % at once without health checks.
- ❌ Do not change the database schema incompatibly in one step: safe steps are needed.

## Levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | rolling update, canary, feature flag on models |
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
