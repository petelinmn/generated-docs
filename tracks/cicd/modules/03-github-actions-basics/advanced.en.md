---
title: "GitHub Actions basics: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitHub Actions basics: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## The job graph and outputs

```yaml
name: Graph
on: workflow_dispatch
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - run: echo lint
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo test
  build:
    needs: [lint, test]
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.ver.outputs.version }}
    steps:
      - id: ver
        run: echo "version=1.4.$GITHUB_RUN_NUMBER" >> "$GITHUB_OUTPUT"
      - run: echo "built ${{ steps.ver.outputs.version }}"
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying ${{ needs.build.outputs.version }}"
```

```console
$ act -l -W .github/workflows/graph.yml
Stage  Job ID  Job name  Workflow name  Workflow file  Events
0      lint    lint      Graph          graph.yml      workflow_dispatch
0      test    test      Graph          graph.yml      workflow_dispatch
1      build   build     Graph          graph.yml      workflow_dispatch
2      deploy  deploy    Graph          graph.yml      workflow_dispatch
$ act workflow_dispatch -W .github/workflows/graph.yml
[Graph/lint]   | lint
[Graph/test]   | test
[Graph/test] 🏁  Job succeeded
[Graph/lint] 🏁  Job succeeded
[Graph/build]   ⚙  ::set-output:: version=1.4.1
[Graph/build]   | built 1.4.1
[Graph/build] 🏁  Job succeeded
[Graph/deploy]   | deploying 1.4.1
[Graph/deploy] 🏁  Job succeeded
```

- `lint` and `test` are stage 0 and run in parallel; `build` waits for both (`needs: [lint, test]`), `deploy` waits for `build`.
- A step writes `name=value` into the `$GITHUB_OUTPUT` file; the step must have an `id`, then the value is available as `steps.<id>.outputs.<name>`.
- To pass a value to another job, it is declared in `jobs.<id>.outputs` and read through `needs.<id>.outputs.<name>`.
- If a job from `needs` failed, the dependent jobs are skipped.

## Environment files

```yaml
name: Env files
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "BUILD_MODE=release" >> "$GITHUB_ENV"
          mkdir -p "$HOME/tools" && printf '#!/bin/sh\necho mytool ok\n' > "$HOME/tools/mytool" && chmod +x "$HOME/tools/mytool"
          echo "$HOME/tools" >> "$GITHUB_PATH"
          echo "mode in same step: ${BUILD_MODE:-unset}"
      - run: |
          echo "mode in next step: $BUILD_MODE"
          mytool
      - run: |
          echo "::group::Install details"
          echo "line 1"
          echo "::endgroup::"
          echo "::warning file=app.py,line=3::Deprecated call"
          TOKEN=s3cr3t-value
          echo "::add-mask::$TOKEN"
          echo "token is $TOKEN"
```

```console
$ act workflow_dispatch -W .github/workflows/envfiles.yml
[Env files/demo]   | mode in same step: unset
[Env files/demo]   ⚙  ::set-env:: BUILD_MODE=release
[Env files/demo]   ⚙  ::add-path:: /root/tools
[Env files/demo]   | mode in next step: release
[Env files/demo]   | mytool ok
[Env files/demo]   ❓  ::group::Install details
[Env files/demo]   | line 1
[Env files/demo]   ❓  ::endgroup::
[Env files/demo]   🚧  ::warning file=app.py,line=3::Deprecated call
[Env files/demo]   | token is ***
[Env files/demo] 🏁  Job succeeded
```

| File | What it does | When it is visible |
|---|---|---|
| `GITHUB_OUTPUT` | a step output `name=value` | in later steps via `steps.<id>.outputs` |
| `GITHUB_ENV` | an environment variable | from the **next** step of the job |
| `GITHUB_PATH` | a directory prepended to `PATH` | from the next step |
| `GITHUB_STEP_SUMMARY` | a Markdown run summary | on the run page (up to 1 MiB per step) |

Variables `GITHUB_*` and `RUNNER_*` cannot be overwritten.

## Workflow commands

Special lines in a step's output:

| Command | Effect |
|---|---|
| `::group::Title` … `::endgroup::` | a collapsible log block |
| `::error file=f,line=N::text`, `::warning …`, `::notice …` | annotations, shown in the PR next to the file line |
| `::add-mask::value` | replace the value with `***` in the log until the end of the job |
| `::debug::text` | visible when debug logging is enabled |

## Conditions and error handling

```yaml
name: Conditions
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - run: echo "step 1"
      - run: exit 1
        continue-on-error: true
      - run: echo "step 3 runs, continue-on-error kept the job green"
      - run: exit 2
      - run: echo "skipped after failure"
      - if: failure()
        run: echo "failure() step runs"
      - if: always()
        run: echo "always() step runs"
```

```console
$ act workflow_dispatch -W .github/workflows/conditions.yml
[Conditions/demo]   | step 1
[Conditions/demo]   ❌  Failure - Main exit 1
[Conditions/demo]   | step 3 runs, continue-on-error kept the job green
[Conditions/demo]   ❌  Failure - Main exit 2
[Conditions/demo]   | failure() step runs
[Conditions/demo]   | always() step runs
[Conditions/demo] 🏁  Job failed
```

- By default a step has an implicit `success()` condition: after the first failed step the rest are skipped (`skipped after failure` did not run).
- `continue-on-error: true` — a step failure does not fail the job.
- `failure()` — true if a previous step failed (or a job in the `needs` chain); `always()` — runs always, even on cancellation; `cancelled()` — on cancellation.
- A condition can also be set on a whole job: `if: github.ref == 'refs/heads/main'`.

## Shell and working directory

| Setting | Example |
|---|---|
| `shell` on a step | `shell: bash`, `pwsh`, `python`, `sh` |
| `defaults.run.shell` | the shell for all steps of a workflow or job |
| `working-directory` | the folder for `run` |
| `timeout-minutes` | a job or step limit; the job default is 360 minutes |

The difference between the default shell and an explicit `shell: bash` is the main gotcha of the module, see the [expert theory](expert.en.md#gotchas).

## Best practices

- `defaults.run.shell: bash` in every workflow — so that `pipefail` works.
- `timeout-minutes` on jobs: a hung test will not eat 6 hours.
- Expensive jobs come after cheap ones via `needs`.
- Inputs (`inputs`, PR titles) go into steps through `env`, not by direct substitution.
- `name` on steps: the log reads without decoding commands.

## Common mistakes

- ❌ Reading `GITHUB_ENV` in the same step → ✅ the value is visible from the next one.
- ❌ `steps.ver.outputs.version` without `id: ver` → ✅ an empty string with no error.
- ❌ A notification step without `if: failure()` → ✅ otherwise it does not run after a failure.
- ❌ `continue-on-error` on tests → ✅ red must stay red.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Why the graph and artifacts: [01 · What is CI/CD](../01-what-is-cicd/advanced.en.md#build-once)

## Sources

- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Expressions — status check functions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions#status-check-functions)
- [GitHub Docs: Passing information between jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/pass-job-outputs)
- [GitHub Docs: Workflow syntax — defaults.run](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#defaultsrun)
