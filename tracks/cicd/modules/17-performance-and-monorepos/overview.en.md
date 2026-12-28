---
title: "Performance and monorepos"
lang: en
track: cicd
kind: module
doc: overview
slug: 17-performance-and-monorepos
part: 3
levels: [1, 2, 3, 4]
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Performance and monorepos

🌐 [Русский](overview.ru.md) · **English**

> How to make a pipeline fast: find the critical path, cache, run only what a change affects, split tests into shards and fight flaky tests.

## In short

A pipeline's time is its **critical path**: the longest chain of dependent jobs. You speed it up with parallelism, caching and by not doing unnecessary work. In a **monorepo** the key is to build and test only **affected** packages and make one **aggregate check** required. Long tests are split into **shards** by time. **Flaky tests** are fixed, not rerun.

## Key ideas

- Only what is on the critical path is worth speeding up.
- Caching dependencies and layers is the first and cheapest speedup.
- Affected packages = changed + their dependents; root files affect everything.
- Filter at the job level; one aggregate check with `if: always()` is required.
- Shards are split by duration, not by number of files.
- A flaky test often depends on order and shared state.

## Minimal example

```yaml
ci-ok:
  needs: [changes, test]
  if: always()
  runs-on: ubuntu-latest
  steps:
    - env:
        TEST: ${{ needs.test.result }}
      run: '[[ "$TEST" =~ ^(success|skipped)$ ]]'
```

The aggregate job passes if the tests succeeded or were not needed. Details are in the [advanced theory](advanced.en.md#an-aggregate-check).

## When it is needed and when not

| Situation | What to do |
|---|---|
| A pipeline under 5 minutes | dependency caching, nothing else |
| Long tests | shards by time |
| A monorepo of many packages | affected packages + an aggregate check |
| Hundreds of packages, long builds | Nx, Turborepo, Bazel with a remote cache |
| Tests "sometimes fail" | look for shared state rather than enabling reruns |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | where time goes, the critical path, caching, building only what changed |
| [2. Advanced theory](advanced.en.md) | a monorepo and affected packages, an aggregate check, test splitting, flaky tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 17-performance-and-monorepos level 5` |
| 6. Tests | not created yet — `/learn cicd 17-performance-and-monorepos level 6` |

## Related materials

- Before: [04 · Build and test](../04-build-and-test/overview.en.md), [05 · Workflow syntax](../05-workflow-syntax/overview.en.md), [16 · Self-hosted runners](../16-self-hosted-runners/overview.en.md)
- Git: [02 · Git workflows](../02-git-workflows/overview.en.md) — a monorepo or many repositories
- Next: [18 · Metrics and troubleshooting](../18-metrics-and-troubleshooting/overview.en.md)
