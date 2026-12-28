---
title: "Practicum: GitHub Actions basics"
lang: en
track: cicd
kind: module
doc: practice
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Practicum: GitHub Actions basics

🌐 [Русский](practice.ru.md) · **English**

Events, inputs, the run context, several jobs with `needs` and the logs. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci03 && cd learn-ci03
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig03" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A workflow with two events

```bash
mkdir -p .github/workflows
cat > .github/workflows/hello.yml <<'EOF'
name: Hello
on:
  push:
    branches: [main]
  workflow_dispatch:
    inputs:
      who:
        description: Who to greet
        type: string
        default: world
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - name: Greet
        env:
          WHO: ${{ inputs.who }}
        run: echo "Hello, ${WHO:-push}!"
      - name: Show context
        run: echo "event=$GITHUB_EVENT_NAME ref=$GITHUB_REF_NAME os=$RUNNER_OS ci=$CI"
EOF
actionlint && echo "workflow is valid"
git add . && git commit -qm "Add hello workflow"
act -l 2>&1 | grep -v '^time='                  # what would run
```

```text
workflow is valid
Stage  Job ID  Job name  Workflow name  Workflow file  Events
0      greet   greet     Hello          hello.yml      push,workflow_dispatch
```

## Part 2. Running by event

```bash
act push -W .github/workflows/hello.yml 2>&1 | grep -E 'Job |\| '
act workflow_dispatch -W .github/workflows/hello.yml --input who=Ann 2>&1 | grep -E 'Job |\| '
```

```text
[Hello/greet]   | Hello, push!
[Hello/greet]   | event=push ref=main os=Linux ci=true
[Hello/greet] 🏁  Job succeeded
[Hello/greet]   | Hello, Ann!
[Hello/greet]   | event=workflow_dispatch ref=main os=Linux ci=true
[Hello/greet] 🏁  Job succeeded
```

## Part 3. Jobs and their order

```bash
cat > .github/workflows/order.yml <<'EOF'
name: Order
on: push
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo "test"
  lint:
    runs-on: ubuntu-latest
    steps:
      - run: echo "lint"
  deploy:
    needs: [test, lint]
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploy"
EOF
actionlint && echo "valid"
act push -W .github/workflows/order.yml 2>&1 | grep -E 'Job |\| '
sed -i 's/run: echo "test"/run: exit 1/' .github/workflows/order.yml
act push -W .github/workflows/order.yml 2>&1 | grep -E 'Job |Failure|\| '    # deploy does not start
```

```text
valid
[Order/test]   | test
[Order/lint]   | lint
[Order/test] 🏁  Job succeeded
[Order/lint] 🏁  Job succeeded
[Order/deploy]   | deploy
[Order/deploy] 🏁  Job succeeded
[Order/lint]   | lint
[Order/test]   ❌  Failure - Main exit 1 [386.0055ms]
[Order/test] 🏁  Job failed
[Order/lint] 🏁  Job succeeded
Error: Job 'test' failed
```

## Part 4. A mistake in the YAML

```bash
printf 'name: Broken\non: push\njobs:\n  a:\n    step:\n      - run: echo hi\n' > .github/workflows/broken.yml
actionlint .github/workflows/broken.yml; echo "exit=$?"
rm .github/workflows/broken.yml
```

```text
.github/workflows/broken.yml:4:3: "runs-on" section is missing in job "a" [syntax-check]
  |
4 |   a:
  |   ^~
.github/workflows/broken.yml:4:3: "steps" section is missing in job "a" [syntax-check]
  |
4 |   a:
  |   ^~
.github/workflows/broken.yml:5:5: unexpected key "step" for "job" section. expected one of "concurrency", "container", "continue-on-error", "defaults", "env"...
  |
5 |     step:
  |     ^~~~~
exit=1
```

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci03 gitconfig03
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
