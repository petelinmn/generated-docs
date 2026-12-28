---
title: "Build and test in CI: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Build and test in CI: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Matrix: include and exclude

```yaml
name: Matrix
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: ["3.12", "3.13"]
        db: [sqlite, postgres]
        exclude:
          - python: "3.12"
            db: postgres
        include:
          - python: "3.13"
            db: postgres
            experimental: true
          - python: "3.14"
            db: sqlite
    continue-on-error: ${{ matrix.experimental == true }}
    steps:
      - run: echo "python=${{ matrix.python }} db=${{ matrix.db }} experimental=${{ matrix.experimental }}"
```

```console
$ act workflow_dispatch -W .github/workflows/matrix.yml
[Matrix/test-1]   | python=3.12 db=sqlite experimental=
[Matrix/test-2]   | python=3.13 db=sqlite experimental=
[Matrix/test-3]   | python=3.13 db=postgres experimental=true
[Matrix/test-4]   | python=3.14 db=sqlite experimental=
```

How the four jobs came about:

1. The product `python × db` — 4 combinations.
2. `exclude` removes `3.12 + postgres` — 3 remain.
3. The first `include` object matches `3.13 + postgres`, overwrites nothing and **adds** `experimental: true` to it.
4. The second `include` object (`3.14`) would overwrite the original `python` value in any combination, so it becomes a **new** combination.

`continue-on-error: ${{ matrix.experimental == true }}` allows only the experimental combination to fail. For the others `matrix.experimental` is empty, and the expression gives `false`.

## fail-fast, max-parallel, continue-on-error

| Key | Default | Action |
|---|---|---|
| `strategy.fail-fast` | `true` | when a matrix job fails, cancel the matrix's in-progress and queued jobs |
| `strategy.max-parallel` | no limit | how many matrix jobs run at once |
| `jobs.<id>.continue-on-error` | `false` | this job's failure does not make the run red |

```yaml
name: Fail fast
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        shard: [1, 2, 3]
    steps:
      - run: |
          if [ "${{ matrix.shard }}" = 2 ]; then echo "shard 2 fails"; exit 1; fi
          sleep 15
          echo "shard ${{ matrix.shard }} done"
```

```console
$ act workflow_dispatch -W .github/workflows/failfast.yml
[Fail fast/test-2]   | shard 2 fails
[Fail fast/test-2]   ❌  Failure - Main if [ "2" = 2 ]; then echo "shard 2 fails"; exit 1; fi
[Fail fast/test-3]   | shard 3 done
[Fail fast/test-1]   | shard 1 done
Error: Job 'test' failed
```

On GitHub with `fail-fast: true` (the default) the failure of shard 2 would cancel shards 1 and 3, which had not finished `sleep 15` yet. **act does not implement the cancellation**: shards 1 and 3 ran to the end. This is a difference between act and GitHub, not GitHub's behavior.

When to pick what:

- Tests on several versions — `fail-fast: false`: you need to know every version that fails.
- A long matrix where any failure is a reason to stop everything — `fail-fast: true` saves minutes.
- An experimental version (the next Python) — `continue-on-error` for its combination.

## actions/cache: key and restore-keys

When there is no built-in `setup-*` cache (your own tool, downloaded data, a build cache), `actions/cache@v6` is used:

```yaml
name: Cache
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: cache
        uses: actions/cache@v6
        with:
          path: ~/.cache/demo
          key: deps-${{ runner.os }}-${{ hashFiles('requirements-dev.txt') }}
          restore-keys: |
            deps-${{ runner.os }}-
      - run: echo "cache-hit=${{ steps.cache.outputs.cache-hit }}"
      - if: steps.cache.outputs.cache-hit != 'true'
        run: mkdir -p ~/.cache/demo && date -u +%s > ~/.cache/demo/stamp && echo "filled cache"
```

```console
$ act workflow_dispatch -W .github/workflows/cache.yml      # run 1: no cache yet
[Cache/build]   | Cache not found for input keys: deps-Linux-5529…, deps-Linux-
[Cache/build]   | cache-hit=
[Cache/build]   | filled cache
[Cache/build]   | Cache saved with key: deps-Linux-5529…
$ act workflow_dispatch -W .github/workflows/cache.yml      # run 2: nothing changed
[Cache/build]   | Cache restored from key: deps-linux-5529…
[Cache/build]   | cache-hit=true
[Cache/build]   | Cache hit occurred on the primary key deps-Linux-5529…, not saving cache.
$ echo "# bump" >> requirements-dev.txt                    # run 3: dependencies changed
$ act workflow_dispatch -W .github/workflows/cache.yml
[Cache/build]   | Cache restored from key: deps-linux-6ca4…
[Cache/build]   | cache-hit=false
[Cache/build]   | filled cache
[Cache/build]   | Cache saved with key: deps-Linux-bc68…
```

| Run | What happened | `cache-hit` |
|---|---|---|
| 1 | no key, no prefix — a miss; the cache is saved at the end of the job | empty |
| 2 | an exact key match; saving is skipped | `true` |
| 3 | a new key, the latest entry for the prefix `deps-Linux-` was restored; the new key was saved at the end | `false` |

Rules:

- An entry with an existing key is **not overwritten** — that is why the key contains a hash of what defines the contents.
- `restore-keys` are checked in order; with several matches the most recent entry is taken.
- A prefix restore is an "almost fitting" cache: dependencies are still topped up, and the condition is written as `cache-hit != 'true'`.
- In act the key of a restored entry is printed in lower case (`deps-linux-…`) — a quirk of act's cache server.

Extra `actions/cache` options: `actions/cache/restore` and `actions/cache/save` — separate steps (for example, saving the cache only on `main`), the `lookup-only` parameter — check for presence without downloading, `fail-on-cache-miss` — fail on a miss.

## Artifacts between jobs

```yaml
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: mkdir -p dist && echo "app v1" > dist/app.txt
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  verify:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - run: cat dist/app.txt
```

```console
$ act workflow_dispatch -W .github/workflows/pass.yml --artifact-server-path ../artifacts   # actions @v4 for act
[Pass/build]   | Artifact dist has been successfully uploaded! Final size is 137 bytes. …
[Pass/build] 🏁  Job succeeded
[Pass/verify]   | app v1
[Pass/verify] 🏁  Job succeeded
```

- `download-artifact@v8` without `name` downloads all of the run's artifacts, each into its own folder.
- Since v4 artifacts are **immutable**: uploading again with the same name is an error. `overwrite: true` exists for replacing.
- An artifact from another run or repository is downloaded with `run-id` and `github-token`.
- A short string (a version, a tag) does not need an artifact — `outputs` are enough.

## Test reports

- **JUnit XML** (`pytest --junitxml`, `dotnet test --logger trx` with conversion, `jest-junit`) — a standard format that third-party actions understand for PR annotations.
- **Run summary:** markdown written to the `$GITHUB_STEP_SUMMARY` file is shown on the run page:

```yaml
- if: always()
  run: |
    echo "## Tests (${{ matrix.python }})" >> "$GITHUB_STEP_SUMMARY"
    echo "Report: report-${{ matrix.python }}.xml" >> "$GITHUB_STEP_SUMMARY"
```

- **Annotations:** `::error file=…,line=…::text` highlights a line in the PR diff ([03 · GitHub Actions basics](../03-github-actions-basics/advanced.en.md#workflow-commands)).
- **Coverage:** compute it in one matrix combination, publish it as an artifact or in the summary; a coverage threshold is the topic of [09 · Quality gates](../09-quality-gates/overview.en.md).

## Related materials

- Next: [expert theory](expert.en.md)
- Expressions in `continue-on-error` and `if`: [05 · Workflow syntax](../05-workflow-syntax/overview.en.md)
- Docker layer cache in CI: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)

## Sources

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.strategy`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idstrategy)
- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
- [actions/cache](https://github.com/actions/cache)
- [actions/download-artifact](https://github.com/actions/download-artifact)
- [GitHub Docs: Adding a job summary](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands#adding-a-job-summary)
