---
title: "Performance and monorepos: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Performance and monorepos: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [04 · Build and test](../04-build-and-test/basics.en.md) and [05 · Workflow syntax](../05-workflow-syntax/basics.en.md). The scripts were run on Python 3.13.

## What this module is about

A slow pipeline is both lost developer time and a temptation to bypass checks. Time is made up of dependency installation, building, sequential jobs and tests of the whole project on any change. The module explains where time is lost, what a critical path is, how a cache, path filters and sharding work and how a monorepo runs only what is affected; the through scenario in Python computes affected packages, balances tests across shards and shows cancellation of stale runs. It builds on [module 04](../04-build-and-test/basics.en.md) (a dependency cache), [module 03](../03-github-actions-basics/basics.en.md) (parallel jobs and `needs`) and [module 16](../16-self-hosted-runners/basics.en.md) (runners on which parallel work goes).

By the end of the module the reader can:

- find sources of lost time in a pipeline;
- compute the affected packages of a monorepo by changed files;
- distribute tests across shards so that the slowest one is shorter;
- cancel stale runs through `concurrency`.

## Where time goes

| Source | What helps |
|---|---|
| Installing dependencies | caching (`cache:` in setup-*, `actions/cache`) |
| Building images | the BuildKit layer cache (`type=gha`) |
| Sequential jobs | parallel jobs, `needs` only where the result is needed |
| Tests of the whole project on any change | path filters, affected packages |
| One long test job | shards |
| Stale runs on old PR commits | `concurrency` with `cancel-in-progress` |
| Reruns because of flaky tests | fixing the tests |

## The critical path

Jobs without `needs` run in parallel, so the pipeline time is not the sum, but the longest dependency chain:

```python
# critical_path.py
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

Integration takes 14 minutes — the longest job, but it is not on the critical path: the `build → image → e2e` chain is a minute longer. Making integration twice as fast gains nothing. Making e2e 5 minutes faster gains only 1 minute: the `build → integration → deploy` path (23 minutes) becomes critical. On GitHub job durations are visible on the run graph.

## Caching

- `actions/setup-python` with `cache: pip` (and the equivalents in setup-node, setup-java, setup-go) — dependency caching in one line.
- `actions/cache` — for everything else; the key includes the lockfile hash ([04 · Build and test](../04-build-and-test/advanced.en.md#actionscache-key-and-restore-keys)).
- Docker layers — `cache-from/cache-to: type=gha` ([08 · Containers in CI](../08-containers-in-ci/advanced.en.md#the-typegha-build-cache)).
- The limit is 10 GB per repository by default; entries not accessed for more than 7 days are removed.

## Only what changed

- `on.push.paths` / `on.pull_request.paths` — the workflow runs only if matching files changed.
- But a skipped workflow creates no check, and a required check hangs in Pending ([05 · Workflow syntax](../05-workflow-syntax/advanced.en.md#path-filters-and-required-checks)). That is why large repositories filter at the job level — see the [advanced theory](advanced.en.md#affected-packages).
- `concurrency` with `cancel-in-progress: true` cancels the run for an old commit when a new one arrives in the PR.

## Common mistakes

- Speeding up the longest job rather than the critical path.
- A cache key without the lockfile hash — stale dependencies.
- `paths` on a workflow that is required in branch protection.
- Enabling automatic test reruns instead of looking for the cause.
- One "everything" job instead of parallel ones.

## An analogy: a traffic jam

Travel time is determined by the slowest section and not by the sum of all roads: extra lanes on a fast section give nothing (a critical path). There is no need to drive into the city if the cargo is for a neighboring district (only what is affected). One big parcel is divided among several couriers so that the busiest finishes earlier (shards). And an old trip is cancelled if a new one has left (concurrency).

```mermaid
flowchart LR
  C[changed files] --> A[affected packages]
  A --> T[tests only for them]
  T --> S1[shard 1]
  T --> S2[shard 2]
  T --> S3[shard 3]
  S1 --> R[result]
  S2 --> R
  S3 --> R
```

## A scenario: affected packages, shards and cancelled runs

`DEPS` sets dependencies of packages of a monorepo and `affected` by changed files finds the changed packages and everything that depends on them. `shard` divides tests into three groups by duration: a simple round-robin way and with balancing (the longest first, each next one into the shortest group). `concurrency` shows that a new run cancels stale ones. The computation of the critical path is shown above in the section "The critical path". The script `monorepo.py` uses only the standard library (Python 3.13):

```python
# A monorepo: package -> packages it depends on.
DEPS = {"core": [], "billing": ["core"], "orders": ["core", "billing"], "web": ["orders"], "docs": []}

def affected(changed_files):
    """Packages whose files changed, plus everything that depends on them (transitively)."""
    changed = {f.split("/")[0] for f in changed_files}
    result = set(changed)
    grew = True
    while grew:
        grew = False
        for pkg, deps in DEPS.items():
            if pkg not in result and result & set(deps):
                result.add(pkg); grew = True
    return sorted(result)

print("docs only  :", affected(["docs/index.md"]))
print("billing    :", affected(["billing/tax.py"]))
print("core       :", affected(["core/db.py"]))

# Sharding: split tests into N groups so that the slowest shard is as short as possible.
tests = {"t1": 9, "t2": 8, "t3": 7, "t4": 3, "t5": 2, "t6": 1}      # minutes
def shard(tests, n, balanced):
    order = sorted(tests, key=tests.get, reverse=True) if balanced else list(tests)
    shards = [[] for _ in range(n)]
    for i, t in enumerate(order):
        target = min(shards, key=lambda s: sum(tests[x] for x in s)) if balanced else shards[i % n]
        target.append(t)
    return shards
for balanced in (False, True):
    sh = shard(tests, 3, balanced)
    print("balanced" if balanced else "round-robin", [sum(tests[t] for t in s) for s in sh], "-> wall clock", max(sum(tests[t] for t in s) for s in sh), "min")
print("no sharding:", sum(tests.values()), "min")

# concurrency: a newer push to the same ref cancels the older run.
def concurrency(pushes, cancel_in_progress):
    running, cancelled, finished = {}, [], []
    for ref, sha in pushes:
        if ref in running and cancel_in_progress:
            cancelled.append(running[ref])
        elif ref in running:
            finished.append(running[ref])
        running[ref] = sha
    return cancelled, finished
pushes = [("pr-7", "a1"), ("pr-7", "b2"), ("pr-7", "c3")]
print("cancel-in-progress:", concurrency(pushes, True))
print("without it, stale runs still consume runners:", concurrency(pushes, False))
```

```text
docs only  : ['docs']
billing    : ['billing', 'orders', 'web']
core       : ['billing', 'core', 'orders', 'web']
round-robin [12, 10, 8] -> wall clock 12 min
balanced [10, 10, 10] -> wall clock 10 min
no sharding: 30 min
cancel-in-progress: (['a1', 'b2'], [])
without it, stale runs still consume runners: ([], ['a1', 'b2'])
```

### Walkthrough

- Affected: editing only `docs/` does not touch code (`['docs']`), editing `billing` pulls `orders` and `web` that depend on it and editing `core` affects almost everything. The dependency graph must be known so as not to miss dependent packages and not to run extra ones.
- Shards: sequentially tests take 30 minutes. Round-robin splitting gives groups of 12, 10 and 8 minutes — the pipeline waits for the longest (12). Balancing by descending duration gives `10, 10, 10`, i.e. 10 minutes. The time is determined by the slowest shard.
- Cancellation: with three pushes to one PR two stale runs (`a1`, `b2`) are cancelled and runners are busy only with the current check. Without cancellation all runs go to the end and occupy runners.

## When to use what

| Technique | Suits | Does not suit, better |
|---|---|---|
| a dependency and layer cache | a long installation, rare dependency changes | quick installations: a cache complicates |
| running what is affected | a monorepo with a dependency graph | a small project: a full run is simpler and more reliable |
| sharding | one long test job | quick tests: the overhead of shards is higher than the gain |
| `concurrency` + cancel | a PR with frequent pushes | release and deployment: cancellation may interrupt them halfway |

Comparison: monorepo tools (Bazel, Nx, Turborepo) build a dependency graph and cache the results of tasks; built-in `paths` filters are simpler but do not know about dependent packages. Metrics of pipeline time and reruns are in [module 18](../18-metrics-and-troubleshooting/basics.en.md).

## Try it yourself

1. Change `changed_files` to `["web/app.py"]`. Which packages are affected?
2. Increase the number of shards to 6. Will the time equal 30/6 = 5 minutes?
3. Why is it dangerous to cancel release runs?

<details>
<summary>Answers</summary>

1. Only `['web']`: nobody depends on `web`.
2. No: the longest test `t1` takes 9 minutes and the time will not drop below it. Further splitting will not help until the long test itself is split.
3. Cancellation halfway can leave a release or deployment half done (some artifacts published, some not); a queue without cancellation is safer for them.

</details>

## Summary

- Pipeline time is the longest chain of dependent jobs and not the sum of all.
- A cache, affected packages and shards reduce work and divide it into parts.
- The time of sharding is determined by the slowest shard so it is balanced.
- `concurrency` with cancellation frees runners from stale runs.

**Next:** optimization needs measurements: how to compute delivery speed, reliability and failure frequency and how to investigate failed runs is in the module [Metrics and troubleshooting](../18-metrics-and-troubleshooting/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md): a monorepo, an aggregate check, shards, flaky tests
- [16 · Self-hosted runners](../16-self-hosted-runners/basics.en.md) — more hardware

## Sources

- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [GitHub Docs: Workflow syntax — paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
