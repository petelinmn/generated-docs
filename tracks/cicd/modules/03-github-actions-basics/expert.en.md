---
title: "GitHub Actions basics: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# GitHub Actions basics: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### Workflow top level

| Key | Purpose |
|---|---|
| `name`, `run-name` | the workflow name and the name of a particular run |
| `on` | events and filters |
| `permissions` | `GITHUB_TOKEN` permissions ([06 · Secrets and environments](../06-secrets-and-environments/overview.en.md)) |
| `env` | variables for all jobs |
| `defaults.run` | default `shell` and `working-directory` |
| `concurrency` | do not run runs of one group in parallel (module 05) |
| `jobs` | the jobs |

### Job keys

| Key | Purpose |
|---|---|
| `runs-on` | the runner label |
| `needs` | dependencies |
| `if` | a condition for running the job |
| `outputs` | values for dependent jobs |
| `strategy.matrix` | a matrix of variants (module 04), up to 256 jobs per run |
| `timeout-minutes` | a limit; default 360 |
| `continue-on-error` | a job failure does not fail the run |
| `env`, `defaults`, `permissions`, `environment`, `services`, `container` | environment, permissions, deployment environments, services |

### Step keys

| Key | Purpose |
|---|---|
| `uses` + `with` | a ready-made action and its parameters |
| `run` + `shell`, `working-directory` | commands |
| `id`, `name` | an identifier for `steps.<id>`, a label |
| `if`, `continue-on-error`, `timeout-minutes`, `env` | condition, error handling, limit, variables |

### `run` shells

| `shell` | The actual command |
|---|---|
| not set (Linux, macOS) | `bash -e {0}` |
| `bash` | `bash --noprofile --norc -eo pipefail {0}` |
| `sh` | `sh -e {0}` |
| not set (Windows) | `pwsh -command ". '{0}'"` |
| `python` | `python {0}` |

### Some default variables

| Variable | Value |
|---|---|
| `CI` | always `true` |
| `GITHUB_EVENT_NAME` | the event name |
| `GITHUB_SHA`, `GITHUB_REF`, `GITHUB_REF_NAME` | the commit, the full and short ref |
| `GITHUB_REPOSITORY`, `GITHUB_ACTOR` | `owner/repo`, who started it |
| `GITHUB_RUN_ID`, `GITHUB_RUN_NUMBER` | the run ID and its number (unchanged on re-run) |
| `GITHUB_WORKSPACE` | the working folder where `checkout` puts the code |
| `RUNNER_OS`, `RUNNER_TEMP` | `Linux`/`Windows`/`macOS`, the job temp folder |

### Limits (GitHub-hosted)

| What | Limit |
|---|---|
| Job time | 6 hours |
| Workflow run time | 35 days |
| Jobs in a matrix | 256 |
| `workflow_dispatch` inputs | 25 |
| `schedule` | no more often than every 5 minutes |
| Concurrent jobs (Free) | 20, of them macOS — 5 |

## Internals

1. An event (push, PR, cron) arrives at GitHub Actions; workflows from the event's commit that subscribe to it and pass the filters are taken.
2. For each job a **`GITHUB_TOKEN`** is created with the permissions from `permissions`; in PRs from forks it is read-only and secrets are not passed.
3. `${{ }}` expressions in `runs-on`, `if`, `with`, `env`, `run` are evaluated **before** the step runs: in `run` they are substituted into the script text.
4. The job goes to a runner — a fresh VM (GitHub-hosted) or your machine. The runner agent downloads the actions, creates the environment files and runs the steps.
5. **Actions come in three kinds:** JavaScript (run on the runner's Node.js), Docker (run in a container) and composite (a set of steps).
6. After a step the agent reads `GITHUB_OUTPUT`/`GITHUB_ENV`/`GITHUB_PATH` and applies them to the next steps; `::command::` lines are processed as they are printed.

## Gotchas

### A pipe without `pipefail` in the default shell

```yaml
name: Shell
on: workflow_dispatch
jobs:
  default-shell:
    runs-on: ubuntu-latest
    steps:
      - run: |
          false | echo "pipe hides the failure"
          echo "still running"
  explicit-bash:
    runs-on: ubuntu-latest
    steps:
      - shell: bash
        run: |
          false | echo "pipe hides the failure?"
          echo "still running"
```

```console
$ act workflow_dispatch -W .github/workflows/shell.yml
[Shell/explicit-bash]   | pipe hides the failure?
[Shell/explicit-bash]   ❌  Failure - Main false | echo "pipe hides the failure?"
[Shell/default-shell]   | pipe hides the failure
[Shell/default-shell]   | still running
[Shell/default-shell]   ✅  Success - Main false | echo "pipe hides the failure"
[Shell/explicit-bash] 🏁  Job failed
[Shell/default-shell] 🏁  Job succeeded
```

Without `shell` a step runs as `bash -e {0}`: the exit code of a pipe is the code of its last command, so `false | echo` "succeeds". An explicit `shell: bash` adds `-o pipefail`, and the step fails. A workflow-level fix:

```yaml
name: Shell fixed
on: workflow_dispatch
defaults:
  run:
    shell: bash
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: |
          false | tee build.log
          echo "not reached"
```

```console
$ act workflow_dispatch -W .github/workflows/shell2.yml
[Shell fixed/build]   ❌  Failure - Main false | tee build.log
[Shell fixed/build] 🏁  Job failed
```

### `3.10` becomes `3.1`

```yaml
name: YAML numbers
on: workflow_dispatch
jobs:
  show:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: [3.9, 3.10, "3.11"]
    steps:
      - run: echo "python=${{ matrix.python }}"
```

```console
$ act workflow_dispatch -W .github/workflows/yamlnum.yml
[YAML numbers/show-1]   | python=3.9
[YAML numbers/show-3]   | python=3.11
[YAML numbers/show-2]   | python=3.1
```

YAML reads `3.10` as the number 3.1. `setup-python` with such a "version" installs the wrong Python. Versions are always written as strings: `"3.10"`. actionlint, by the way, treats `3.10` and `"3.10"` as the same value and complains about a duplicate.

### Manual runs and schedules come only from the default branch

`workflow_dispatch` and `schedule` take the workflow from the default branch. Added `workflow_dispatch` in a feature branch — there is no button until you merge. A schedule in a public repository is disabled after 60 days without activity and may start late (especially at the start of an hour).

### `GITHUB_ENV` applies from the next step

In the [environment files](advanced.en.md#environment-files) example the first step prints `mode in same step: unset`, the next one — `release`.

### act ≠ GitHub

act runs the same steps but differs: other values of `GITHUB_RUN_NUMBER` and paths, checkout copies the working folder with uncommitted files, `upload-artifact@v7` does not work (see [01 · What is CI/CD](../01-what-is-cicd/expert.en.md#gotchas)).

## Trade-offs and alternatives

- **actionlint + act or just pushing to a test branch:** a local check is faster but does not reproduce GitHub 100%; the final check is a run on GitHub.
- **One big job or many small ones:** one starts faster (no repeated checkout), many give parallelism and clear checks in the PR.
- **A ready-made action or a script in `run`:** an action is shorter and reusable, but it is someone else's code — pin versions (module 14).
- **GitHub-hosted or self-hosted runners:** no maintenance versus access to the internal network and your own hardware (module 16).

## Interview questions

<details><summary>1. How do workflow jobs run by default and how is order set?</summary>

In parallel, each on its own machine; order is set with `needs`.

→ [Basics](basics.en.md#jobs-steps-and-runners)

</details>

<details><summary>2. How to pass a value from one job to another?</summary>

A step writes to `$GITHUB_OUTPUT`, the job declares `outputs`, the dependent job reads `needs.<id>.outputs.<name>`; files go through artifacts.

→ [Advanced](advanced.en.md#the-job-graph-and-outputs)

</details>

<details><summary>3. Why is a variable from `GITHUB_ENV` empty in the same step?</summary>

The environment file applies from the next step of the job.

→ [Advanced](advanced.en.md#environment-files)

</details>

<details><summary>4. How does `bash -e {0}` differ from `bash --noprofile --norc -eo pipefail {0}`?</summary>

The first is the default shell without `pipefail`: an error at the start of a pipe does not fail the step. The second is used with an explicit `shell: bash`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>5. Why does a matrix `python: [3.10]` install Python 3.1?</summary>

YAML reads `3.10` as the number 3.1; versions are written as strings `"3.10"`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>6. What do `if: failure()` and `if: always()` do?</summary>

`failure()` — the step runs if a previous step or a job from `needs` failed; `always()` — always, even on cancellation.

→ [Advanced](advanced.en.md#conditions-and-error-handling)

</details>

<details><summary>7. Why did the Run workflow button not appear?</summary>

`workflow_dispatch` works only when the workflow file is in the default branch.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>8. How to hide a secret obtained at run time?</summary>

`echo "::add-mask::$VALUE"` — from then on the value is replaced with `***` in the job log.

→ [Advanced](advanced.en.md#workflow-commands)

</details>

<details><summary>9. What are the limits of `schedule`?</summary>

No more often than every 5 minutes, default branch only, UTC (a `timezone` is possible), delays are possible; in public repositories it is disabled after 60 days without activity.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>10. How long can a job run on a GitHub runner?</summary>

Up to 6 hours; the default `timeout-minutes` is 360.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>11. What permissions does `GITHUB_TOKEN` have in a PR from a fork?</summary>

Read-only; repository secrets are not passed to such runs.

→ [Expert](expert.en.md#internals)

</details>

<details><summary>12. Why pass `inputs` into a script through `env`?</summary>

Direct `${{ }}` substitution inserts text into the script before it runs — a path to command injection; `env` passes the value as data.

→ [Basics](basics.en.md#workflow-structure)

</details>

<details><summary>13. How does `uses` differ from `run`?</summary>

`uses` plugs in a ready-made action (JavaScript, Docker or composite), `run` executes commands in a shell.

→ [Basics](basics.en.md#ready-made-actions)

</details>

<details><summary>14. How to check a workflow before pushing?</summary>

actionlint (statically) and act (a local run in Docker, with caveats).

→ [Expert](expert.en.md#trade-offs-and-alternatives)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Pipeline gotchas in general: [01 · What is CI/CD](../01-what-is-cicd/expert.en.md)
- Pipes and exit codes: [Linux: Bash scripting](../../../linux/modules/09-bash-scripting/overview.en.md)

## Sources

- [GitHub Docs: Workflow syntax — defaults.run.shell](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#defaultsrunshell)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
- [GitHub Docs: Events — schedule](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#schedule)
- [actionlint](https://github.com/rhysd/actionlint), [act](https://nektosact.com/)
