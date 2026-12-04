---
title: "Build and test in CI: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Build and test in CI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### `strategy`

| Key | Value | Default |
|---|---|---|
| `matrix.<key>` | a list of values (strings, numbers, objects) | — |
| `matrix.include` | a list of objects: extend or add combinations | — |
| `matrix.exclude` | a list of objects: remove combinations, applied before `include` | — |
| the whole `matrix` | an expression `${{ fromJSON(…) }}` — a dynamic matrix ([05 · Workflow syntax](../05-workflow-syntax/advanced.en.md)) | — |
| `fail-fast` | `true`/`false` or an expression | `true` |
| `max-parallel` | the number of simultaneous jobs | no limit |
| Limit | 256 jobs per workflow run | — |

### `actions/cache@v6`

| Input / output | Meaning |
|---|---|
| `path` | files and folders, globs, several lines |
| `key` | the exact entry key |
| `restore-keys` | prefixes for a partial match, in order |
| `enableCrossOsArchive` | allow restoring an entry saved on another OS |
| `fail-on-cache-miss` | fail if there is neither an exact nor a partial match |
| `lookup-only` | only check for presence, do not download |
| output `cache-hit` | `'true'` — an exact match, `'false'` — via `restore-keys`, empty — a miss |

### Cache policy on GitHub

| What | Value |
|---|---|
| Size per repository | 10 GB by default (can be increased; extra is billed) |
| Eviction | entries not accessed for 7 days are removed; when full — the least recently used first |
| Access | the current branch and the default branch; for a PR — also the base branch |
| Not available | child and sibling branches, other tags |
| Changing | an entry with an existing key is not overwritten |
| Untrusted triggers | `pull_request_target`, `issue_comment`, `workflow_run` and other events with outside-influenced payloads only **read** the default branch cache by default: saving is not performed, a warning is written to the log |
| `cache-mode` | a workflow- or job-level key: `write`, `write-only`, `read`, `none`; the job value overrides the workflow value |

### Artifacts

| What | Value |
|---|---|
| `upload-artifact@v7`: `name`, `path`, `retention-days`, `if-no-files-found`, `compression-level`, `overwrite`, `include-hidden-files` | main inputs |
| `download-artifact@v8`: `name`, `pattern`, `merge-multiple`, `path`, `run-id`, `github-token` | main inputs |
| Retention | 90 days by default, 1–90 via `retention-days` (for private repositories the maximum is configurable) |
| Immutability | since v4: the name is unique within a run, replacing only with `overwrite: true` |
| Hidden files | since v4.4 not uploaded by default (`include-hidden-files: true`) |

## Internals

1. **Matrix expansion** happens before jobs start: the Cartesian product of the keys is built, combinations matching `exclude` objects are removed, then `include` is applied.
2. **The `include` algorithm:** an object's pairs are added to every combination where they do not overwrite the **original** matrix values (values added by `include` may be overwritten). If they cannot be added to any combination, the object becomes a new combination.
3. **The cache key** is evaluated as an expression before the step; `hashFiles()` computes SHA-256 over the matched files in `GITHUB_WORKSPACE` (an empty string if none match).
4. **`actions/cache`** is a JavaScript action with a post step: restoring in the main step, saving in the post step at the end of the job, and only if there was no exact hit and the job succeeded.
5. **Cache permissions** are granted to the job through a scoped token: the runner passes the effective mode (`cache-mode` or the default for the trigger) to JavaScript and Docker actions in the `ACTIONS_CACHE_MODE` variable, and `actions/cache` skips a forbidden restore or save. An explicit `cache-mode: write` on an untrusted trigger brings back the risk of cache poisoning.
6. **Artifacts** are uploaded as a zip archive through the artifact service; `download-artifact` unpacks them. act runs its own artifact server only with `--artifact-server-path` and does not support the newer action versions.

## Gotchas

### `cache-hit` can be empty

The condition `if: steps.cache.outputs.cache-hit == 'false'` does not fire on a **full miss**: in the first run `cache-hit=` is an empty string. The correct form is `!= 'true'` (see the table of runs in the [advanced theory](advanced.en.md#actionscache-key-and-restore-keys)).

### A key without a hash is a cache forever

`key: deps-${{ runner.os }}` is created once and never updated: an entry with an existing key is not overwritten. Dependencies change, the cache stays old, and the difference is installed every time.

### One artifact name in a matrix

```yaml
- uses: actions/upload-artifact@v7
  with:
    name: report          # the same in every matrix job
    path: report.xml
```

Since v4 the second matrix job fails: the artifact `report` already exists. The fix is a matrix value in the name (`report-${{ matrix.python }}`), and for downloading — `pattern: report-*` and `merge-multiple: true`.

### fail-fast hides failures

With `fail-fast: true` (the default) cancelled jobs are shown as **cancelled**, not failed: only the first broken version is visible. act has no cancellation at all (see the [advanced theory](advanced.en.md#fail-fast-max-parallel-continue-on-error)).

### A step's `continue-on-error` hides red tests

A test step with `continue-on-error: true` gives a green job with failed tests. If you need to continue for the sake of a report, use `if: always()` on the following steps, not `continue-on-error` on the tests.

### Cache across branches

A cache saved in a feature branch is not visible to sibling branches. If `main` never saves a cache (for example, the workflow runs only on PRs), every PR starts with a miss. The fix is to run the workflow on `push` to `main` as well.

## Trade-offs and alternatives

- **A wide or a minimal matrix:** all supported versions catch incompatibilities but multiply minutes. A common compromise is the full matrix nightly on `schedule`, and the edge versions on PRs.
- **The `setup-*` cache or `actions/cache`:** the built-in one is simpler and builds the key correctly; `actions/cache` is more flexible (custom paths, separate restore/save).
- **Caching downloads or an installed environment:** a download cache (`~/.cache/pip`) is portable across versions; a ready `.venv` is faster but tied to the interpreter version and OS — the key must account for that.
- **An artifact or a package registry:** an artifact is for the run and debugging, a registry is for releases ([10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)).

## Interview questions

<details><summary>1. How is a matrix different from several identical jobs?</summary>

A matrix is one job multiplied over value combinations: the steps are written once, values are available via `matrix.*`, combinations are added with one line of YAML. Up to 256 jobs per run.

→ [advanced](advanced.en.md#matrix-include-and-exclude)

</details>

<details><summary>2. How does `include` work in a matrix?</summary>

For each `include` object, its pairs are added to every combination where they do not overwrite the original matrix values. If there is no such combination, a new one is created. `exclude` is applied before `include`.

→ [expert](expert.en.md#internals)

</details>

<details><summary>3. What does `fail-fast` do and what is its default?</summary>

`true`: when any matrix job fails, GitHub cancels the matrix's in-progress and queued jobs. For tests across versions it is usually set to `false` to see all failures at once.

→ [advanced](advanced.en.md#fail-fast-max-parallel-continue-on-error)

</details>

<details><summary>4. How do a job's `continue-on-error` and `fail-fast: false` differ?</summary>

`fail-fast: false` does not cancel the other matrix jobs, but a failed job still makes the run red. `continue-on-error: true` makes this job's failure acceptable for the overall status.

→ [advanced](advanced.en.md#fail-fast-max-parallel-continue-on-error)

</details>

<details><summary>5. Why does a cache key usually include `hashFiles` of the lock file?</summary>

A cache entry with an existing key is not overwritten. The lock-file hash gives a new key on every dependency change, and an exact hit when nothing changed.

→ [advanced](advanced.en.md#actionscache-key-and-restore-keys)

</details>

<details><summary>6. What are `restore-keys` and what is the risk?</summary>

Prefixes for a partial match: the most recent entry with that prefix is restored. The cache may be stale, so dependencies are still installed, and `cache-hit` is `false`.

→ [advanced](advanced.en.md#actionscache-key-and-restore-keys)

</details>

<details><summary>7. What values does `cache-hit` take?</summary>

`'true'` — an exact key match, `'false'` — restored via `restore-keys`, an empty string — a miss. That is why the condition is written `cache-hit != 'true'`.

→ [expert](expert.en.md#cache-hit-can-be-empty)

</details>

<details><summary>8. From which branches can a run restore a cache?</summary>

From the current branch and the default branch; a PR run also from the base branch. Caches of child and sibling branches and of other tags are not available.

→ [expert](expert.en.md#reference)

</details>

<details><summary>9. How is a cache different from an artifact?</summary>

A cache speeds up future runs (dependencies), may be evicted and is not guaranteed. An artifact is the result of a particular run (a build, a report); it is downloaded and passed between jobs and kept for 90 days by default.

→ [basics](basics.en.md#artifacts)

</details>

<details><summary>10. Why does `upload-artifact` in a matrix with a single artifact name fail?</summary>

Since v4 artifacts are immutable and the name is unique within a run: a second job cannot upload an artifact with the same name. A matrix value is added to the name, for example `report-${{ matrix.python }}`.

→ [expert](expert.en.md#one-artifact-name-in-a-matrix)

</details>

<details><summary>11. Why is the report upload step given `if: always()`?</summary>

The report is needed exactly when the tests failed, and without the condition a step after a failed one is skipped.

→ [basics](basics.en.md#a-typical-ci-job)

</details>

<details><summary>12. Why `timeout-minutes` on a job if there is a 6-hour limit?</summary>

Otherwise a hung test burns up to 360 runner minutes. A limit close to the real time gives faster feedback and saves minutes.

→ [basics](basics.en.md#a-typical-ci-job)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- act and artifact gotchas: [01 · What is CI/CD](../01-what-is-cicd/expert.en.md#gotchas)

## Sources

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.strategy.matrix.include`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idstrategymatrixinclude)
- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [GitHub Docs: Workflow artifacts](https://docs.github.com/en/actions/concepts/workflows-and-actions/workflow-artifacts)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
- [actions/cache](https://github.com/actions/cache), [actions/upload-artifact](https://github.com/actions/upload-artifact), [actions/download-artifact](https://github.com/actions/download-artifact)
