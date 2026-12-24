---
title: "Deploying microservices: basics"
lang: en
track: microservices
kind: module
doc: basics
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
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

An analogy: repairing metro escalators one at a time. The others keep working, and if a repair goes badly it is stopped.

A **rolling update** replaces instances with the new version one by one; after each step it checks health and, if it got worse, stops.

```mermaid
flowchart LR
    A[10 × v1] --> B[9 × v1 + 1 × v2] --> C[8 × v1 + 2 × v2] --> D[... 10 × v2]
    C -. health check failed .-> H[stop and roll back]
```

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

### Walkthrough

- "All at once" replaced all 10 instances with the bad version: 13 of 20 requests failed. Rollback is possible but users are already hurt.
- The rolling update with a check stopped after 2 of 10 instances were replaced: 6 of 40 requests failed. The other 8 instances stayed on the working version.
- The stop condition is an error share above 5 %. Without a health check a rolling update does not protect: it merely rolls out the bad version more slowly.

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

A **canary** directs a small share of traffic (say 5 %) to the new version and compares metrics with the stable version. If all is well, the share is increased; if not, it is returned.

```python
# Canary: send a small share of traffic to the new version and compare error rates.
import random
random.seed(11)

def request(version):
    fail_rate = {"stable": 0.01, "canary": 0.20}[version]       # the canary build is faulty
    return random.random() > fail_rate

def run(share, n=1000):
    stats = {"stable": [0, 0], "canary": [0, 0]}                # [requests, failures]
    for _ in range(n):
        v = "canary" if random.random() < share else "stable"
        stats[v][0] += 1
        stats[v][1] += not request(v)
    return stats

stats = run(share=0.05)
for v, (r, f) in stats.items():
    print(f"{v:7} requests={r:4} failures={f:3} rate={f / r:.1%}")
total_fail = sum(f for _, f in stats.values())
print(f"users affected by the faulty build: {stats['canary'][1]} of 1000 requests (total failures {total_fail})")
```

Output:

```text
stable  requests= 955 failures=  3 rate=0.3%
canary  requests=  45 failures=  7 rate=15.6%
users affected by the faulty build: 7 of 1000 requests (total failures 10)
```

### Walkthrough

- The canary received 45 of 1000 requests (about 5 %); it has 15.6 % errors against 0.3 % on the stable version.
- The difference is obvious in the metrics, while only 7 requests of 1000 suffered. Rolled out to everyone, the bad version would have affected tens of percent of traffic.
- A limitation: a canary needs observability ([09 · Observability](../09-observability/overview.en.md)) and enough traffic for the difference to become visible.

## Feature flag

Sometimes a problem is better not rolled back by a deployment. A **feature flag** is a condition in code that enables a feature without a new deployment. The code with the new capability is rolled out "off", then enabled for testers, then for everyone. On problems the feature is switched off at once.

```python
# Feature flag: deploy the code dark, turn the feature on for a group without a new deployment.
flags = {"new_checkout": {"enabled": False, "users": set()}}

def checkout(user):
    f = flags["new_checkout"]
    if f["enabled"] or user in f["users"]:
        return "new checkout"
    return "old checkout"

print("before :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"]["users"].add("ada")             # internal tester only
print("tester :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"]["enabled"] = True               # open for everyone
print("all    :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"].update(enabled=False, users=set())   # instant "rollback" without redeploy
print("off    :", checkout("ada"), "|", checkout("bob"))
```

Output:

```text
before : old checkout | old checkout
tester : new checkout | old checkout
all    : new checkout | new checkout
off    : old checkout | old checkout
```

### Walkthrough

- At first the new checkout is off for everyone (`before`).
- It is on for the tester `ada` and off for `bob` (`tester`), then on for everyone (`all`).
- Switching off also clears the enablement for individual users (`off`: `ada` also gets the old one). If only the general flag is reset, the testers list keeps working: a kill switch must switch off completely.
- Deploying code and enabling a capability are separate: a release stops being a risk event.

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

1. In the canary model raise the share to 50 %. How many requests suffer?
2. In the flag model after `off` reset only `enabled`, not `users`. What will `ada` see?
3. How many instances are needed during a release in blue-green if the service runs on 10?

<details><summary>Answers</summary>

1. 91 of 1000 requests (against 7 at 5 %): the larger the share, the greater the damage from a bad version.
2. The old checkout will not appear: `ada` still sees the new one because the testers list remained. A kill switch must reset everything.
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
