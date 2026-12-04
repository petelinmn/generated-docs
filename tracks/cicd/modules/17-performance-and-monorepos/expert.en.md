---
title: "Performance and monorepos: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-04
---

# Performance and monorepos: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

The GitHub Actions cache:

| Parameter | Value |
|---|---|
| Limit | 10 GB per repository by default; administrators can raise it |
| Eviction | entries not accessed for more than 7 days; when full — from the least recently used |
| Lookup | exact `key` → `key` prefix → each `restore-keys` in order; with a prefix — the most recent |
| Branches | the current branch, the default branch; for `pull_request` also the base branch; sibling branches — no |
| Immutability | an entry under an existing key is not overwritten — a new key is needed |
| Key length | up to 512 characters |
| Rate | 200 uploads and 1500 downloads per minute per repository |
| `actions/cache@v6` | inputs `key`, `path`, `restore-keys`, `lookup-only`, `fail-on-cache-miss`, `enableCrossOsArchive`; output `cache-hit`; separately `actions/cache/restore` and `actions/cache/save` |

Path filters:

| Rule | Behavior |
|---|---|
| `paths` and `paths-ignore` | not together for one event; exclusions — `!` in `paths`, order matters |
| `branches` + `paths` | both conditions are needed |
| A skipped workflow | checks stay Pending, a required one blocks merging |
| More than 3000 files in the diff | if matching files are not among the first 3000, the workflow does not run |
| A push of more than 1000 commits | the workflow always runs |
| A tag push | path filters do not apply |

## Internals

- **PR changes** GitHub computes as a three-dot diff with the base branch, push — a two-dot diff between the old and new commit.
- **The cache** is stored in the GitHub service, bound to the key, the version (paths, compression method) and the branch. A PR entry is visible only to that PR (`refs/pull/N/merge`).
- **`concurrency`**: one running and one pending run per group; a new pending one replaces the old. `cancel-in-progress: true` cancels the running one too.
- **The job graph**: a job starts when all its `needs` have finished; a `skipped` result of `needs` without `always()` skips the dependent jobs too.

## Gotchas

### A cache that never hits

A cache saved in a PR branch is not available to other PRs. If main never saved a cache (for example, the workflow runs only on `pull_request`), every new PR starts with a miss. The solution is to run saving on push to main; the restore/save split:

```yaml
- uses: actions/cache/restore@v6
  id: cache
  with:
    path: ~/.cache/pip
    key: pip-${{ runner.os }}-${{ hashFiles('requirements*.txt') }}
    restore-keys: pip-${{ runner.os }}-
- run: pip install -r requirements.txt
- run: python -m pytest
- if: github.ref == 'refs/heads/main' && steps.cache.outputs.cache-hit != 'true'
  uses: actions/cache/save@v6
  with:
    path: ~/.cache/pip
    key: pip-${{ runner.os }}-${{ hashFiles('requirements*.txt') }}
```

### An empty matrix

`matrix: package: ${{ fromJSON('[]') }}` is a configuration error. A matrix job is skipped by a condition on the list.

### An aggregate job without always()

Without `if: always()`, when `test` fails the aggregate job gets the skipped status, and skipped counts as success of a required check — a PR with failed tests gets merged.

### A rerun hides the problem

Automatically rerunning failed tests makes the pipeline green, but the flakiness stays and grows; real races in the code become invisible. Reruns only temporarily and with tracking of rerun tests.

### Shallow clone and diff

`actions/checkout` fetches one commit by default: `git diff main...HEAD` fails without a common ancestor. You need `fetch-depth: 0` or sufficient depth.

### Shards and caching

Every shard is a separate job with its own cache restore. With 10 shards that is 10 downloads: the gain from shards must exceed the overhead of setting up the environment.

## Trade-offs and alternatives

- **Your own affected-packages script** — simple and transparent; you maintain the dependency graph yourself.
- **`dorny/paths-filter`** — filters in YAML without code; dependencies between packages are described manually.
- **Nx, Turborepo** — a project graph from manifests, `nx affected`, `turbo run --affected`, caching task results, including remotely.
- **Bazel, Pants** — precise graphs and remote execution; a high entry cost.
- **Merge queue** (`merge_group`) — checking a PR on top of the current main branch; fewer broken mains, but more runs.
- **More hardware** (larger runners, your own runners) — fast, but paid.

## Interview questions

<details><summary>1. How do you find what to speed up in a pipeline?</summary>

Look at the critical path — the longest chain of dependent jobs. Speeding up a job outside that path does not reduce the pipeline time.

→ [basics](basics.en.md#the-critical-path)

</details>

<details><summary>2. What are the main ways to speed up CI?</summary>

Parallel jobs instead of sequential ones, caching dependencies and layers, running only what is needed (path filters, affected packages), test splitting, canceling stale runs with `concurrency`.

→ [basics](basics.en.md#where-time-goes)

</details>

<details><summary>3. What are affected packages in a monorepo?</summary>

Changed packages plus everyone who depends on them (transitively). A change to root files (CI, a lockfile) affects everything.

→ [advanced](advanced.en.md#affected-packages)

</details>

<details><summary>4. Why does a workflow-level `paths` filter combine badly with a required check?</summary>

A skipped workflow creates no check, it hangs in Pending and blocks merging. The solution is to filter at the job level and have an aggregate job that always runs.

→ [advanced](advanced.en.md#an-aggregate-check)

</details>

<details><summary>5. How is an aggregate job built?</summary>

`needs` on all jobs, `if: always()`, checking `needs.*.result`: success or skipped passes, failure or cancelled fails. Only it is required in branch protection.

→ [advanced](advanced.en.md#an-aggregate-check)

</details>

<details><summary>6. Why split tests by time rather than by number of files?</summary>

Files differ greatly in duration; splitting by count gives a skew, and the pipeline time is set by the slowest shard. Greedy distribution by time evens out the shards.

→ [advanced](advanced.en.md#test-splitting)

</details>

<details><summary>7. Where do you get test durations from?</summary>

From reports of previous runs (JUnit XML) — store them as an artifact or in a cache; new files get a default estimate.

→ [advanced](advanced.en.md#test-splitting)

</details>

<details><summary>8. What is a flaky test and where does it come from?</summary>

A test that passes and fails without code changes. Causes: shared state and order, time and timeouts, the network, randomness, races.

→ [advanced](advanced.en.md#flaky-tests)

</details>

<details><summary>9. Why is automatically rerunning failed tests dangerous?</summary>

It hides both flakiness and real races in the code; the number of flaky tests grows. A rerun is acceptable temporarily, with tracking and a task to fix it.

→ [expert](expert.en.md#a-rerun-hides-the-problem)

</details>

<details><summary>10. How does the cache lookup in `actions/cache` work?</summary>

An exact `key` match, then a prefix match on `key`, then each `restore-keys` in order; with a prefix match — the most recent one. Caches of the current branch, the default branch and the PR base branch are available.

→ [expert](expert.en.md#reference)

</details>

<details><summary>11. Why split `actions/cache` into restore and save?</summary>

To save the cache only where needed (for example, only from main) and only on a miss: PRs do not clutter the 10 GB quota, and there is no write on every run.

→ [expert](expert.en.md#a-cache-that-never-hits)

</details>

<details><summary>12. How do Nx, Turborepo, Bazel help?</summary>

They build a project graph, run tasks only for affected packages and cache task results (including remotely) by the hash of the inputs.

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Build and test](../04-build-and-test/expert.en.md)
- [02 · Git workflows](../02-git-workflows/expert.en.md)

## Sources

- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/cache](https://github.com/actions/cache)
- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [dorny/paths-filter](https://github.com/dorny/paths-filter)
