---
title: "Exercises: Deployment strategies"
lang: en
track: cicd
kind: module
doc: exercises
slug: 11-deployment-strategies
part: 2
tags: [cd,deployment-strategies,blue-green,canary,rolling-update,feature-flags,database-migrations,rollback]
versions: "GitHub Actions, nginx 1.27, Kubernetes Deployment, Argo Rollouts 1.10, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Exercises: Deployment strategies

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A blue-green switch

**Task:** build the setup from the basic theory and a `switch.sh <color>` script: a direct smoke test of the new color, a configuration check, an nginx reload. If the color is unavailable, the proxy does not change.

**Expected result:** a switch under load without `ERR`; with green stopped — `smoke test failed for green, proxy unchanged` and exit code 1.

<details><summary>Hint</summary>

`docker exec learn-proxy wget -qO-`, `sed -i -E`, `nginx -t`, `nginx -s reload`.

</details>

<details><summary>Solution</summary>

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

```console
$ ./switch.sh blue                       # rollback is the same switch
proxy -> blue
$ docker stop learn-app-green && ./switch.sh green; echo "exit=$?"
wget: bad address 'learn-app-green:8000'
smoke test failed for green, proxy unchanged
exit=1
$ curl -s localhost:18111
1.0
```

</details>

## 2. 🟡 Canary analysis

**Task:** a script that reads JSON with canary and baseline requests and errors and returns exit code 0 (promote) or 1 (roll back). Rules: at least 500 requests, at most 1% errors and no more than twice as bad as the baseline.

**Expected result:** `good.json` — `PROMOTE: canary 0.25% vs baseline 0.20%`; `bad.json` — `ROLLBACK: canary 2.58% …`; `quiet.json` — `ROLLBACK: not enough traffic`.

<details><summary>Hint</summary>

A zero baseline error rate — guard against multiplying by zero (`max(b, 0.001)`).

</details>

<details><summary>Solution</summary>

```python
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

```console
$ python scripts/canary_check.py metrics/quiet.json    # {"canary": {"requests": 140, "errors": 0}, …}
ROLLBACK: not enough traffic: 140 < 500
```

</details>

## 3. 🟡 A canary workflow

**Task:** a `workflow_dispatch` workflow: `canary` → `analyze` (the script from exercise 2) → `promote` on success or `rollback` on failure. One production rollout at a time, without cancelling the current one.

**Expected result:** in act with `bad.json` — `ROLLBACK…`, the `rollback` job ran, `promote` was skipped.

<details><summary>Hint</summary>

`if: failure()`, `concurrency` with `cancel-in-progress: false`, the input through `env`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 A rename without downtime

**Task:** plan the rollouts for renaming `users.name` → `users.full_name` during a rolling update and check them on SQLite: the old and new versions must work at every step.

**Expected result:** a one-command rename breaks v1; at every expand/contract step both live versions work.

<details><summary>Hint</summary>

Four rollouts; between migrate and contract you need a version that does not touch the old column.

</details>

<details><summary>Solution</summary>

1. Rollout A (expand): `ALTER TABLE users ADD COLUMN full_name TEXT` and `UPDATE users SET full_name = name WHERE full_name IS NULL`; the v1 code does not change.
2. Rollout B: v2 writes both columns and reads `full_name`; after v1 is gone — a repeated backfill.
3. Rollout C: v3 writes and reads only `full_name`.
4. Rollout D (contract): `ALTER TABLE users DROP COLUMN name`.

```python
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

</details>
