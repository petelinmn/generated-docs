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
updated: 2026-12-04
---

# Performance and monorepos: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [04 · Build and test](../04-build-and-test/basics.en.md) and [05 · Workflow syntax](../05-workflow-syntax/basics.en.md). The scripts were run on Python 3.13.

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

## Related materials

- [Advanced theory](advanced.en.md): a monorepo, an aggregate check, shards, flaky tests
- [16 · Self-hosted runners](../16-self-hosted-runners/basics.en.md) — more hardware

## Sources

- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/setup-python: caching packages](https://github.com/actions/setup-python#caching-packages-dependencies)
- [GitHub Docs: Workflow syntax — paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
