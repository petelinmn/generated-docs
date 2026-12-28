---
title: "Deployment strategies: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Deployment strategies: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. The "deploy" steps in the workflow are `echo` stubs: the real command depends on the platform (kubectl, Argo Rollouts, a cloud API).

## Automated canary analysis

A script makes the decision: it compares the canary's error rate with the baseline and fails if the canary is worse. In a real system the numbers come from monitoring (Prometheus, Datadog); here — from a file.

```python
# scripts/canary_check.py
"""Compare canary and baseline error rates; exit 1 if the canary is worse."""
import json
import sys

MIN_REQUESTS = 500     # too few requests -> no decision
MAX_RATIO = 2.0        # canary may be at most 2x worse than baseline
ABS_LIMIT = 0.01       # and never above 1% errors


def verdict(canary, baseline):
    if canary["requests"] < MIN_REQUESTS:
        return False, f"not enough traffic: {canary['requests']} < {MIN_REQUESTS}"
    c = canary["errors"] / canary["requests"]
    b = baseline["errors"] / baseline["requests"]
    ok = c <= ABS_LIMIT and c <= max(b, 0.001) * MAX_RATIO
    return ok, f"canary {c:.2%} vs baseline {b:.2%}"


if __name__ == "__main__":
    data = json.load(open(sys.argv[1]))
    ok, reason = verdict(data["canary"], data["baseline"])
    print(("PROMOTE: " if ok else "ROLLBACK: ") + reason)
    sys.exit(0 if ok else 1)
```

```text
// metrics/good.json
{"canary": {"requests": 1200, "errors": 3}, "baseline": {"requests": 10800, "errors": 22}}
// metrics/bad.json
{"canary": {"requests": 1200, "errors": 31}, "baseline": {"requests": 10800, "errors": 22}}
```

The workflow: canary → analysis → promotion or rollback.

```yaml
name: Canary deploy
on:
  workflow_dispatch:
    inputs:
      metrics:
        description: "Metrics file the analysis reads (stands in for a monitoring query)"
        default: metrics/good.json
concurrency:
  group: deploy-production
  cancel-in-progress: false
permissions:
  contents: read
jobs:
  canary:
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "deploy v2 to 10% of traffic"
  analyze:
    needs: canary
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo "watching the canary for 15 minutes"
      - run: python3 scripts/canary_check.py "$METRICS"
        env:
          METRICS: ${{ inputs.metrics }}
  promote:
    needs: analyze
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "shift 100% of traffic to v2"
  rollback:
    needs: analyze
    if: failure()
    runs-on: ubuntu-latest
    environment: production
    steps:
      - run: echo "send 100% of traffic back to v1"
```

```console
$ act workflow_dispatch -e in.json          # {"inputs": {"metrics": "metrics/good.json"}}
[Canary deploy/canary]   | deploy v2 to 10% of traffic
[Canary deploy/analyze]   | PROMOTE: canary 0.25% vs baseline 0.20%
[Canary deploy/analyze] 🏁  Job succeeded
[Canary deploy/promote ]   | shift 100% of traffic to v2
[Canary deploy/promote ] 🏁  Job succeeded

$ act workflow_dispatch -e in.json          # {"inputs": {"metrics": "metrics/bad.json"}}
[Canary deploy/canary]   | deploy v2 to 10% of traffic
[Canary deploy/analyze]   | ROLLBACK: canary 2.58% vs baseline 0.20%
[Canary deploy/analyze]   ❌  Failure - Main python3 scripts/canary_check.py "$METRICS"
[Canary deploy/analyze] 🏁  Job failed
[Canary deploy/rollback]   | send 100% of traffic back to v1
[Canary deploy/rollback] 🏁  Job succeeded
```

- `rollback` with `if: failure()` runs only if the previous job failed; on success it is skipped, and `promote` the other way round.
- `concurrency` without cancellation: two rollouts to production do not run in parallel, the second waits.
- `environment: production` on the jobs that change traffic: required reviewers are attached to the environment ([06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md)). Environment protection does not work in act.
- The `metrics` input is passed through `env` rather than substituted into the script.

## Feature flags

A flag is a condition in code that enables a feature without a new rollout. A percentage rollout must be **stable**: a user who got the feature at 10% does not lose it at 50%.

```python
# flags.py
"""Percentage rollout: a user stays in the same bucket as the percentage grows."""
import hashlib


def bucket(flag, user_id):
    digest = hashlib.sha256(f"{flag}:{user_id}".encode()).digest()
    return int.from_bytes(digest[:4], "big") % 100      # 0..99, stable per (flag, user)


def enabled(flag, user_id, percent):
    return bucket(flag, user_id) < percent


users = [f"user-{i}" for i in range(10_000)]
on_10 = {u for u in users if enabled("new-checkout", u, 10)}
on_50 = {u for u in users if enabled("new-checkout", u, 50)}
print(f"10%: {len(on_10)} users, 50%: {len(on_50)} users")
print(f"everyone from 10% still on at 50%: {on_10 <= on_50}")
print(f"user-42 -> bucket {bucket('new-checkout', 'user-42')}, other flag -> {bucket('dark-mode', 'user-42')}")
```

```console
$ python flags.py
10%: 1020 users, 50%: 4933 users
everyone from 10% still on at 50%: True
user-42 -> bucket 0, other flag -> 55
```

- A hash of `flag:user` gives a stable 0–99 bucket; increasing the percentage only adds users.
- The flag name in the hash separates the buckets of different flags: the same 10% of users do not get every experiment at once.
- Instead of home-grown code — a flag service (LaunchDarkly, Unleash, flagd) and the standard **OpenFeature** API (a CNCF incubating project): the application calls the API, a provider translates the call to a specific system.

## DB migrations: expand and contract

During a rolling update and a canary, the old and new versions work with **one** database. Renaming the column `name` → `full_name`:

```python
# migrations.py
"""Rename users.name -> users.full_name while old and new app versions run side by side."""
import sqlite3


def app_v1(db):  # old version: knows only `name`
    db.execute("INSERT INTO users (name) VALUES ('v1 user')")
    return db.execute("SELECT name FROM users ORDER BY id").fetchall()


def app_v2(db):  # new version: writes both columns until the contract step, reads the new one
    db.execute("INSERT INTO users (name, full_name) VALUES ('v2 user', 'v2 user')")
    return db.execute("SELECT full_name FROM users ORDER BY id").fetchall()


def app_v3(db):  # after the contract step: only `full_name`
    db.execute("INSERT INTO users (full_name) VALUES ('v3 user')")
    return db.execute("SELECT full_name FROM users ORDER BY id").fetchall()


def try_app(label, app, db):
    try:
        print(f"  {label}: {app(db)}")
    except sqlite3.Error as e:
        print(f"  {label}: ERROR {e}")


def fresh():
    db = sqlite3.connect(":memory:")
    db.execute("CREATE TABLE users (id INTEGER PRIMARY KEY, name TEXT)")
    db.execute("INSERT INTO users (name) VALUES ('alice')")
    return db


print("big-bang: rename in one step, v1 pods still running")
db = fresh()
db.execute("ALTER TABLE users RENAME COLUMN name TO full_name")
try_app("v1", app_v1, db)

print("expand: add the new column and backfill")
db = fresh()
db.execute("ALTER TABLE users ADD COLUMN full_name TEXT")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
try_app("v1", app_v1, db)
try_app("v2", app_v2, db)

print("migrate: v1 is gone; backfill rows v1 wrote during the rollout")
db.execute("UPDATE users SET full_name = name WHERE full_name IS NULL")
try_app("v2", app_v2, db)

print("contract: drop the old column")
db.execute("ALTER TABLE users DROP COLUMN name")
try_app("v2", app_v2, db)
try_app("v3", app_v3, db)
```

```console
$ python migrations.py
big-bang: rename in one step, v1 pods still running
  v1: ERROR table users has no column named name
expand: add the new column and backfill
  v1: [('alice',), ('v1 user',)]
  v2: [('alice',), (None,), ('v2 user',)]
migrate: v1 is gone; backfill rows v1 wrote during the rollout
  v2: [('alice',), ('v1 user',), ('v2 user',), ('v2 user',)]
contract: drop the old column
  v2: ERROR table users has no column named name
  v3: [('alice',), ('v1 user',), ('v2 user',), ('v2 user',), ('v3 user',)]
```

| Step | Schema | Code |
|---|---|---|
| Expand | add `full_name`, fill it from `name` | v1 (old) works as before |
| Migrate | — | v2 writes both columns, reads the new one; after the rollout — a repeated backfill |
| Contract | drop `name` | only after v3, which does not touch `name` |

Each step is a separate rollout, and after each one a code rollback by one version is possible.

## Promotion across environments

The same artifact (an image with a digest tag) goes through `staging → production`; it must not be rebuilt for production — otherwise production gets something other than what was checked.

```yaml
jobs:
  build: …                       # pushes ghcr.io/example/shop@sha256:…
  staging:
    needs: build
    environment:
      name: staging
      url: https://staging.example.com
  production:
    needs: staging
    environment:
      name: production           # required reviewers, branch policy
      url: https://example.com
```

The environment `url` is shown in the run graph and on the Deployments page. Protection rules (up to 6 reviewers, a wait timer, branches and tags) are in [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md).

## Argo Rollouts

In Kubernetes the Argo Rollouts controller does canary and blue-green: a `Rollout` resource instead of a `Deployment`, with strategy steps.

```yaml
apiVersion: argoproj.io/v1alpha1
kind: Rollout
metadata:
  name: shop
spec:
  replicas: 10
  selector:
    matchLabels:
      app: shop
  template:
    metadata:
      labels:
        app: shop
    spec:
      containers:
        - name: shop
          image: ghcr.io/example/shop:2.0.0
  strategy:
    canary:
      steps:
        - setWeight: 10
        - pause: {duration: 15m}
        - setWeight: 50
        - pause: {}            # wait for a manual promote
        - setWeight: 100
```

- `setWeight` — the new version's share; without configured traffic routing (ingress, service mesh) the share is approximate — through the replica ratio.
- `pause: {duration: 15m}` — a pause; `pause: {}` — until the manual `kubectl argo rollouts promote shop` command.
- `analysis` with an `AnalysisTemplate` does the same as `canary_check.py`, but inside the cluster: on a failed analysis the rollout is aborted.
- For blue-green — `strategy.blueGreen` with a mandatory `activeService` and an optional `previewService`.

The YAML above was not applied to a cluster (no free cluster with Argo Rollouts) — the fields were checked against the Argo Rollouts 1.10 documentation.

## Best practices

- Rollback is automated and tested just like the rollout.
- Canary metrics are a few key ones (errors, latency), plus absolute SLO thresholds.
- One rollout per environment at a time (`concurrency`).
- Migrations are backward compatible and rolled out separately from code.
- Release flags are removed a week or two after the full rollout.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [05 · Workflow syntax](../05-workflow-syntax/advanced.en.md) — `concurrency`, job conditions
- [Kubernetes: probes and resources](../../../kubernetes/modules/11-probes-and-resources/overview.en.md) — readiness before getting traffic
- [System design: observability and SLO](../../../system-design/modules/14-observability-and-slo/overview.en.md)

## Sources

- [Argo Rollouts: Canary](https://argo-rollouts.readthedocs.io/en/stable/features/canary/)
- [Argo Rollouts: BlueGreen](https://argo-rollouts.readthedocs.io/en/stable/features/bluegreen/)
- [Martin Fowler: ParallelChange](https://martinfowler.com/bliki/ParallelChange.html)
- [OpenFeature: Introduction](https://openfeature.dev/docs/reference/intro)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [Google SRE Workbook: Canarying releases](https://sre.google/workbook/canarying-releases/)
