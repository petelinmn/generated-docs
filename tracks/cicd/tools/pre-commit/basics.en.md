---
title: "pre-commit: basics"
lang: en
track: cicd
kind: library
doc: basics
slug: pre-commit
part: 2
tags: [cicd, pre-commit, git-hooks, linting, quality-gates]
versions: "pre-commit 4.7.0, pre-commit-hooks 6.0.0"
status: draft
updated: 2026-12-08
---

# pre-commit: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install with `pip install pre-commit` (or a tool manager). The configuration lives in the repository root.

## First configuration

`.pre-commit-config.yaml`:

```yaml
repos:
  - repo: https://github.com/pre-commit/pre-commit-hooks
    rev: v6.0.0
    hooks:
      - id: trailing-whitespace
      - id: end-of-file-fixer
      - id: check-yaml
      - id: detect-private-key
```

`repo` is where the checks come from, `rev` a tag or hash, `hooks` the ones to enable.

## install and the first commit

```console
$ pre-commit install
pre-commit installed at .git/hooks/pre-commit
$ git commit -m "init"
trim trailing whitespace.................................................Failed
- hook id: trailing-whitespace
- exit code: 1
- files were modified by this hook

Fixing app.py

fix end of files.........................................................Failed
- hook id: end-of-file-fixer
- exit code: 1
- files were modified by this hook

Fixing app.py

check yaml...............................................................Passed
detect private key.......................................................Passed
```

The commit was aborted. Two hooks fixed the file, and the fixes stay in the working tree:

```console
$ git status --short
A  .pre-commit-config.yaml
AM app.py
A  conf.yml
```

Add them and retry:

```console
$ git add -A
$ git commit -m "init"
trim trailing whitespace.................................................Passed
fix end of files.........................................................Passed
check yaml...............................................................Passed
detect private key.......................................................Passed
[main (root-commit) 6f44ad4] init
 3 files changed, 11 insertions(+)
 create mode 100644 .pre-commit-config.yaml
 create mode 100644 app.py
 create mode 100644 conf.yml
```

## Running by hand

```console
$ pre-commit run --all-files
trim trailing whitespace.................................................Passed
fix end of files.........................................................Passed
check yaml...............................................................Passed
detect private key.......................................................Passed
```

```console
$ pre-commit run check-yaml --all-files
check yaml...............................................................Passed
```

Run `--all-files` after adding a new hook: a normal run does not see older files.

## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [15 · Supply chain](../../modules/15-supply-chain/overview.en.md)
- [actionlint](../../tools/actionlint/overview.en.md)
- [Linux shell basics](../../../linux/modules/03-shell-basics/overview.en.md)

## Sources

- [pre-commit documentation](https://pre-commit.com/)
- [pre-commit-hooks](https://github.com/pre-commit/pre-commit-hooks/blob/v6.0.0/README.md)
- [Git hooks](https://git-scm.com/docs/githooks)
