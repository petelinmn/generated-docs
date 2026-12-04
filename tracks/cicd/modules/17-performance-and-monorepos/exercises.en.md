---
title: "Exercises: Performance and monorepos"
lang: en
track: cicd
kind: module
doc: exercises
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-04
---

# Exercises: Performance and monorepos

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 The critical path

**Task:** from a dictionary of jobs with durations and `needs`, compute the pipeline time and the critical path.

**Expected result:** `sum of all jobs: 48 min`, `wall-clock: 24 min via build -> image -> e2e -> deploy`.

<details><summary>Hint</summary>

A job's finish time = its duration + the maximum over `needs`; `functools.cache`.

</details>

<details><summary>Solution</summary>

```python
"""The pipeline's wall-clock time is its longest dependency chain, not the sum of jobs."""
from functools import cache

JOBS = {  # name: (minutes, needs)
    "lint": (2, []),
    "build": (6, []),
    "unit": (8, ["build"]),
    "integration": (14, ["build"]),
    "image": (5, ["build"]),
    "e2e": (10, ["image"]),
    "deploy": (3, ["lint", "unit", "integration", "e2e"]),
}


@cache
def finish(job: str) -> int:
    minutes, needs = JOBS[job]
    return minutes + max((finish(n) for n in needs), default=0)


def path(job: str) -> list[str]:
    needs = JOBS[job][1]
    return (path(max(needs, key=finish)) if needs else []) + [job]


print("sum of all jobs:", sum(m for m, _ in JOBS.values()), "min")
print("wall-clock:", finish("deploy"), "min via", " -> ".join(path("deploy")))
```

```console
$ python critical_path.py
sum of all jobs: 48 min
wall-clock: 24 min via build -> image -> e2e -> deploy
```

</details>

## 2. 🟡 Affected packages

**Task:** a script that prints a JSON list of affected packages from `git diff` and a dependency graph; changes outside `packages/` affect everything.

**Expected result:** core → `["api", "core", "web"]`; web → `["web"]`; CI → all four.

<details><summary>Hint</summary>

Add dependents in a loop while the set grows.

</details>

<details><summary>Solution</summary>

```python
"""Packages affected by a change: changed packages plus everything that depends on them."""
import json
import subprocess
import sys

base = sys.argv[1] if len(sys.argv) > 1 else "origin/main"
deps = json.load(open("deps.json", encoding="utf-8"))
files = subprocess.run(["git", "diff", "--name-only", f"{base}...HEAD"],
                       capture_output=True, text=True, check=True).stdout.split()

changed = {f.split("/")[1] for f in files if f.startswith("packages/")}
if any(not f.startswith("packages/") for f in files):
    changed = set(deps)          # root files (CI config, lockfile) affect everything

affected = set(changed)
while True:                      # add dependents until nothing new appears
    more = {p for p, ds in deps.items() if affected & set(ds)} - affected
    if not more:
        break
    affected |= more

print(json.dumps(sorted(affected)))
```

```console
$ git checkout feature-core     # changed packages/core/README.md
$ python scripts/affected.py main
["api", "core", "web"]
$ git checkout feature-web      # changed packages/web/README.md
$ python scripts/affected.py main
["web"]
$ git checkout feature-docs     # changed packages/docs/README.md
$ python scripts/affected.py main
["docs"]
$ git checkout feature-ci       # changed .github/workflows/ci.yml
$ python scripts/affected.py main
["api", "core", "docs", "web"]
```

</details>

## 3. 🟡 An aggregate check

**Task:** a workflow: job `changes` → a dynamic `test` matrix → `ci-ok`, which passes when tests are success or skipped; check it in act with and without changes.

**Expected result:** with a core change — three tests and `test=success`; an empty commit — `test=skipped`, `ci-ok` succeeds.

<details><summary>Hint</summary>

`if: needs.changes.outputs.packages != '[]'` and `if: always()`.

</details>

<details><summary>Solution</summary>

```yaml
name: CI
on:
  pull_request:
permissions:
  contents: read
concurrency:
  group: ci-${{ github.event.pull_request.number }}
  cancel-in-progress: true
jobs:
  changes:
    runs-on: ubuntu-latest
    outputs:
      packages: ${{ steps.affected.outputs.packages }}
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0
          persist-credentials: false
      - id: affected
        env:
          BASE: ${{ github.event.pull_request.base.sha }}
        run: echo "packages=$(python3 scripts/affected.py "$BASE")" >> "$GITHUB_OUTPUT"

  test:
    needs: changes
    if: needs.changes.outputs.packages != '[]'
    strategy:
      fail-fast: false
      matrix:
        package: ${{ fromJSON(needs.changes.outputs.packages) }}
    runs-on: ubuntu-latest
    steps:
      - env:
          PACKAGE: ${{ matrix.package }}
        run: echo "testing packages/$PACKAGE"

  ci-ok:                       # the only required check: it always runs
    needs: [changes, test]
    if: always()
    runs-on: ubuntu-latest
    steps:
      - env:
          CHANGES: ${{ needs.changes.result }}
          TEST: ${{ needs.test.result }}
        run: |
          echo "changes=$CHANGES test=$TEST"
          [[ "$CHANGES" == success && "$TEST" =~ ^(success|skipped)$ ]]
```

```console
$ act pull_request -e event.json      # branch feature-core
[CI/changes]   ⚙  ::set-output:: packages=["api", "core", "web"]
[CI/test-1 ]   | testing packages/api
[CI/test-2 ]   | testing packages/core
[CI/test-3 ]   | testing packages/web
[CI/ci-ok  ]   | changes=success test=success
[CI/ci-ok  ] 🏁  Job succeeded

$ act pull_request -e event.json      # a branch with an empty commit
[CI/changes]   ⚙  ::set-output:: packages=[]
[CI/ci-ok  ]   | changes=success test=skipped
[CI/ci-ok  ] 🏁  Job succeeded
```

</details>

## 4. 🔴 Shards and flakiness

**Task:** split tests into shards by duration and compare with splitting by count; find an order-dependent test by shuffling with a seed and fix it.

**Expected result:** 3 shards: 240 s versus 295; after the fix no seed produces failures.

<details><summary>Hint</summary>

A heap of shard totals; `random.Random(seed).shuffle`; `setUp` with clearing.

</details>

<details><summary>Solution</summary>

```python
"""Split test files into N shards by their recorded duration (greedy: longest first)."""
import heapq
import sys

DURATIONS = {  # seconds, e.g. from the JUnit XML of the previous run
    "test_api.py": 210, "test_db.py": 180, "test_auth.py": 95, "test_billing.py": 90,
    "test_search.py": 60, "test_utils.py": 20, "test_models.py": 15, "test_cli.py": 10,
}


def by_count(n: int) -> list[list[str]]:
    files = sorted(DURATIONS)                     # naive: same number of files per shard
    return [files[i::n] for i in range(n)]


def by_time(n: int) -> list[list[str]]:
    heap = [(0, i) for i in range(n)]             # (total seconds, shard index)
    shards: list[list[str]] = [[] for _ in range(n)]
    for name in sorted(DURATIONS, key=DURATIONS.get, reverse=True):
        total, i = heapq.heappop(heap)
        shards[i].append(name)
        heapq.heappush(heap, (total + DURATIONS[name], i))
    return shards


n = int(sys.argv[1]) if len(sys.argv) > 1 else 3
if len(sys.argv) > 2:                              # CI mode: print one shard's files
    print(" ".join(by_time(n)[int(sys.argv[2]) - 1]))
    sys.exit()
for title, split in (("by count", by_count(n)), ("by time", by_time(n))):
    totals = [sum(DURATIONS[f] for f in shard) for shard in split]
    print(f"{title:9} shards={totals} wall-clock={max(totals)}s")
print(f"serial: {sum(DURATIONS.values())}s")
```

```console
$ python shard.py 3
by count  shards=[280, 295, 105] wall-clock=295s
by time   shards=[220, 240, 220] wall-clock=240s
serial: 680s
$ python shard.py 4
by count  shards=[390, 110, 150, 30] wall-clock=390s
by time   shards=[210, 180, 140, 150] wall-clock=210s
serial: 680s
$ for i in 1 2 3; do echo "shard $i: $(python shard.py 3 $i)"; done
shard 1: test_api.py test_cli.py
shard 2: test_db.py test_search.py
shard 3: test_auth.py test_billing.py test_utils.py test_models.py
```

```python
class CartTests(unittest.TestCase):
    def setUp(self):
        CART.clear()            # the fix: every test starts from a known state
```

```console
$ for s in 1 4 5 6; do python shuffle_fixed.py $s; done
seed=1 order=['test_one_item', 'test_pens', 'test_empty'] failed=[]
seed=4 order=['test_pens', 'test_one_item', 'test_empty'] failed=[]
seed=5 order=['test_empty', 'test_one_item', 'test_pens'] failed=[]
seed=6 order=['test_one_item', 'test_empty', 'test_pens'] failed=[]
```

</details>
