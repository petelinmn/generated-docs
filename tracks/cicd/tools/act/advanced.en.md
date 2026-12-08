---
title: "act: advanced"
lang: en
track: cicd
kind: library
doc: advanced
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Feeding data to a run and handling failures.

## Secrets, variables and ACT

`.github/workflows/deploy.yml`:

```yaml
on: push
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - run: echo "token=$TOKEN region=$REGION var=${{ vars.STAGE }}"
        env:
          TOKEN: ${{ secrets.API_TOKEN }}
      - name: Publish
        if: ${{ !env.ACT }}
        run: echo "publishing"
      - name: Local only
        if: ${{ env.ACT }}
        run: echo "ACT=$ACT, publishing skipped"
```

```console
$ act push -s API_TOKEN=demo-not-a-secret --env REGION=eu --var STAGE=dev
[deploy.yml/deploy] ⭐ Run Set up job
[deploy.yml/deploy]   ✅  Success - Set up job
[deploy.yml/deploy] ⭐ Run Main echo "token=$TOKEN region=$REGION var=dev"
[deploy.yml/deploy]   | token=*** region=eu var=dev
[deploy.yml/deploy]   ✅  Success - Main echo "token=$TOKEN region=$REGION var=dev" [133.6067ms]
[deploy.yml/deploy] ⭐ Run Main Local only
[deploy.yml/deploy]   | ACT=true, publishing skipped
[deploy.yml/deploy]   ✅  Success - Main Local only [144.2693ms]
[deploy.yml/deploy] ⭐ Run Complete job
[deploy.yml/deploy]   ✅  Success - Complete job
[deploy.yml/deploy] 🏁  Job succeeded
```

The secret value is replaced with `***` in the log. The publishing step is skipped thanks to `if: ${{ !env.ACT }}`. Instead of flags you can use the `.secrets`, `.vars` and `.env` files — add them to `.gitignore`. `-s NAME` without a value takes it from the environment or prompts for it, keeping it out of shell history.

## Events and inputs

`.github/workflows/event.yml`:

```yaml
on:
  pull_request:
  workflow_dispatch:
    inputs:
      name:
        type: string
        default: world
jobs:
  pr:
    if: github.event_name == 'pull_request'
    runs-on: ubuntu-latest
    steps:
      - run: echo "PR $NUMBER from $HEAD"
        env:
          NUMBER: ${{ github.event.pull_request.number }}
          HEAD: ${{ github.head_ref }}
  hello:
    if: github.event_name == 'workflow_dispatch'
    runs-on: ubuntu-latest
    steps:
      - run: echo "hello $WHO"
        env:
          WHO: ${{ inputs.name }}
```

`event.json`:

```json
{"pull_request": {"number": 7, "head": {"ref": "feature/x"}, "base": {"ref": "main"}}}
```

```console
$ act pull_request -e event.json
[event.yml/pr   ] ⭐ Run Set up job
[event.yml/pr   ]   ✅  Success - Set up job
[event.yml/pr   ] ⭐ Run Main echo "PR $NUMBER from $HEAD"
[event.yml/pr   ]   | PR 7 from feature/x
[event.yml/pr   ]   ✅  Success - Main echo "PR $NUMBER from $HEAD" [110.6347ms]
[event.yml/pr   ] ⭐ Run Complete job
[event.yml/pr   ]   ✅  Success - Complete job
[event.yml/pr   ] 🏁  Job succeeded
```

`github.head_ref` and the number come from the JSON you pass. A manual run with an input:

```console
$ act workflow_dispatch --input name=act
[event.yml/hello] ⭐ Run Set up job
[event.yml/hello]   ✅  Success - Set up job
[event.yml/hello] ⭐ Run Main echo "hello $WHO"
[event.yml/hello]   | hello act
[event.yml/hello]   ✅  Success - Main echo "hello $WHO" [138.1177ms]
[event.yml/hello] ⭐ Run Complete job
[event.yml/hello]   ✅  Success - Complete job
[event.yml/hello] 🏁  Job succeeded
```

## A failing step

`.github/workflows/fail.yml`:

```yaml
on: push
jobs:
  t:
    runs-on: ubuntu-latest
    steps:
      - run: echo "before"
      - run: exit 3
      - run: echo "skipped"
      - if: failure()
        run: echo "collect logs"
```

```console
$ act push
[fail.yml/t] ⭐ Run Set up job
[fail.yml/t]   ✅  Success - Set up job
[fail.yml/t] ⭐ Run Main echo "before"
[fail.yml/t]   | before
[fail.yml/t]   ✅  Success - Main echo "before" [123.1699ms]
[fail.yml/t] ⭐ Run Main exit 3
[fail.yml/t]   ❌  Failure - Main exit 3 [125.2293ms]
[fail.yml/t] ⭐ Run Main echo "collect logs"
[fail.yml/t]   | collect logs
[fail.yml/t]   ✅  Success - Main echo "collect logs" [135.4307ms]
[fail.yml/t] ⭐ Run Complete job
[fail.yml/t]   ✅  Success - Complete job
[fail.yml/t] 🏁  Job failed
Error: Job 't' failed
```

Later steps are skipped except those with `failure()` or `always()`; act exits with 1. `--rm` removes containers after a failure too; without it they stay for inspection.

## Related materials

- [Expert theory](expert.en.md)
- [03 · GitHub Actions basics](../../modules/03-github-actions-basics/overview.en.md)
- [06 · Secrets and environments](../../modules/06-secrets-and-environments/overview.en.md)
- [18 · Metrics and troubleshooting](../../modules/18-metrics-and-troubleshooting/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Containers and Docker](../../../docker/modules/01-containers-and-docker/overview.en.md)

## Sources

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
