---
title: "Practicum: workflow syntax"
lang: en
track: cicd
kind: module
doc: practice
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: workflow syntax

🌐 [Русский](practice.ru.md) · **English**

Expressions and functions, `env` precedence, boolean inputs, job outputs and trigger filters. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci05 && cd learn-ci05
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig05" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. Expressions, env and inputs

```bash
mkdir -p .github/workflows
cat > .github/workflows/expr.yml <<'EOF'
name: Expressions
on:
  workflow_dispatch:
    inputs:
      target:
        type: choice
        options: [staging, production]
        default: staging
      dry-run:
        type: boolean
        default: true
env:
  APP: shop
  LEVEL: workflow
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      LEVEL: job
    steps:
      - name: Env precedence
        env:
          LEVEL: step
        run: echo "LEVEL=$LEVEL APP=$APP"
      - run: echo "LEVEL=$LEVEL"
      - name: Functions
        run: |
          echo "${{ format('{0}-{1}', env.APP, inputs.target) }}"
          echo "${{ contains(fromJSON('["staging", "production"]'), inputs.target) }}"
          echo "${{ join(fromJSON('[1, 2, 3]'), '+') }}"
      - name: Ternary idiom
        run: echo "${{ inputs.dry-run && 'dry run' || 'real run' }}"
      - name: Boolean input
        if: inputs.dry-run
        run: echo "inputs.dry-run is true"
      - name: String input
        if: github.event.inputs.dry-run
        run: echo "github.event.inputs.dry-run is the string '${{ github.event.inputs.dry-run }}'"
      - name: Loose equality
        run: echo "${{ 1 == '1' }} ${{ 'abc' == 'ABC' }} ${{ null == 0 }}"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add expressions"
act workflow_dispatch -W .github/workflows/expr.yml 2>&1 | grep -E 'Job |\| '
act workflow_dispatch -W .github/workflows/expr.yml --input dry-run=false --input target=production 2>&1 | grep -E 'Job |\| '
```

```text
workflow is valid
[Expressions/demo]   | LEVEL=step APP=shop
[Expressions/demo]   | LEVEL=job
[Expressions/demo]   | shop-staging
[Expressions/demo]   | true
[Expressions/demo]   | 1+2+3
[Expressions/demo]   | dry run
[Expressions/demo]   | inputs.dry-run is true
[Expressions/demo]   | true true true
[Expressions/demo] 🏁  Job succeeded
[Expressions/demo]   | LEVEL=step APP=shop
[Expressions/demo]   | LEVEL=job
[Expressions/demo]   | shop-production
[Expressions/demo]   | true
[Expressions/demo]   | 1+2+3
[Expressions/demo]   | real run
[Expressions/demo]   | github.event.inputs.dry-run is the string 'false'
[Expressions/demo]   | true true true
[Expressions/demo] 🏁  Job succeeded
```

**Check:** with `dry-run=false` the step with `inputs.dry-run` is skipped, while the step with the string `github.event.inputs.dry-run` runs: the non-empty string `'false'` is truthy.

## Part 2. Outputs, needs and conditions

```bash
cat > .github/workflows/outputs.yml <<'EOF'
name: Outputs
on:
  workflow_dispatch:
    inputs:
      fail:
        type: boolean
        default: false
jobs:
  build:
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.meta.outputs.version }}
    steps:
      - id: meta
        run: echo "version=1.4.0" >> "$GITHUB_OUTPUT"
      - run: exit 1
        if: inputs.fail
  release:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "release ${{ needs.build.outputs.version }}"
  notify:
    needs: build
    if: always()
    runs-on: ubuntu-latest
    steps:
      - run: echo "build result is ${{ needs.build.result }}"
EOF
actionlint && echo "valid"
git add . && git commit -qm "Add outputs"
act workflow_dispatch -W .github/workflows/outputs.yml 2>&1 | grep -E 'Job |\| '
act workflow_dispatch -W .github/workflows/outputs.yml --input fail=true 2>&1 | grep -E 'Job |\| |Failure'
```

```text
valid
[Outputs/build] 🏁  Job succeeded
[Outputs/notify ]   | build result is success
[Outputs/notify ] 🏁  Job succeeded
[Outputs/release]   | release 1.4.0
[Outputs/release] 🏁  Job succeeded
[Outputs/build]   ❌  Failure - Main exit 1 [397.1367ms]
[Outputs/build] 🏁  Job failed
[Outputs/notify ]   | build result is failure
[Outputs/notify ] 🏁  Job succeeded
Error: Job 'build' failed
```

**Check:** with `fail=true` the job `release` does not start, while `notify` with `always()` runs.

## Part 3. Branch and path filters

```bash
cat > .github/workflows/filters.yml <<'EOF'
name: Filters
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    paths-ignore: ["docs/**", "**.md"]
jobs:
  run:
    runs-on: ubuntu-latest
    steps:
      - run: echo "triggered"
EOF
actionlint && echo "valid"
```

```text
valid
```

act does not apply path filters as strictly as GitHub does: check filter behaviour in a test repository.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci05 gitconfig05
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
