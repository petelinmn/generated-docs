---
title: "actionlint: basics"
lang: en
track: cicd
kind: library
doc: basics
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# actionlint: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Install with `go install`, a package manager or a release binary. Without arguments it checks every file in `.github/workflows` of the current repository.

## A clean run

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo done
```

```console
$ actionlint
```

No output and exit code 0 mean no findings.

## Typos

`.github/workflows/ci.yml`:

```yaml
on:
  push:
    branch: [main]
jobs:
  build:
    runs-on: ubuntu-latst
    steps:
      - uses: actions/checkout
      - run: echo done
        shell: bsh
```

```console
$ actionlint
.github/workflows/ci.yml:3:5: unexpected key "branch" for "push" section. expected one of "branches", "branches-ignore", "paths", "paths-ignore", "tags", "tags-ignore", "types", "workflows" [syntax-check]
  |
3 |     branch: [main]
  |     ^~~~~~~
.github/workflows/ci.yml:6:14: label "ubuntu-latst" is unknown. available labels are "windows-latest", "windows-latest-8-cores", "windows-2025", "windows-2025-vs2026", "windows-2022", "windows-11-arm", "ubuntu-slim", "ubuntu-latest", "ubuntu-latest-4-cores", "ubuntu-latest-8-cores", "ubuntu-latest-16-cores", "ubuntu-24.04", "ubuntu-24.04-arm", "ubuntu-22.04", "ubuntu-22.04-arm", "macos-latest", "macos-latest-xlarge", "macos-latest-large", "macos-26-intel", "macos-26-xlarge", "macos-26-large", "macos-26", "macos-15-intel", "macos-15-xlarge", "macos-15-large", "macos-15", "macos-14-xlarge", "macos-14-large", "macos-14", "self-hosted", "x64", "arm", "arm64", "linux", "macos", "windows". if it is a custom label for self-hosted runner, set list of labels in actionlint.yaml config file [runner-label]
  |
6 |     runs-on: ubuntu-latst
  |              ^~~~~~~~~~~~
.github/workflows/ci.yml:8:15: specifying action "actions/checkout" in invalid format because ref is missing. available formats are "{owner}/{repo}@{ref}" or "{owner}/{repo}/{path}@{ref}" [action]
  |
8 |       - uses: actions/checkout
  |               ^~~~~~~~~~~~~~~~
.github/workflows/ci.yml:10:16: shell name "bsh" is invalid. available names are "bash", "pwsh", "python", "sh" [shell-name]
   |
10 |         shell: bsh
   |                ^~~
```

A message reads `file:line:column: text [check kind]`, followed by the snippet with a caret. The exit code is 1.

## Mistakes in expressions

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        node: [20, 22]
    steps:
      - run: echo "${{ matrix.nodee }} ${{ github.repo }}"
      - run: echo "${{ startWith(github.ref, 'refs/') }}"
```

```console
$ actionlint
.github/workflows/ci.yml:9:24: property "nodee" is not defined in object type {node: number} [expression]
  |
9 |       - run: echo "${{ matrix.nodee }} ${{ github.repo }}"
  |                        ^~~~~~~~~~~~
.github/workflows/ci.yml:10:24: undefined function "startWith". available functions are "always", "cancelled", "case", "contains", "endswith", "failure", "format", "fromjson", "hashfiles", "join", "startswith", "success", "tojson" [expression]
   |
10 |       - run: echo "${{ startWith(github.ref, 'refs/') }}"
   |                        ^~~~~~~~~~~~~~~~~~~~~
```

The checker knows the contexts, the matrix properties and function signatures. At run time GitHub would silently substitute an empty string for a missing property.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Workflow syntax](../../modules/05-workflow-syntax/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)

## Sources

- [actionlint checks](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/checks.md)
- [actionlint usage](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/usage.md)
- [actionlint configuration](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/config.md)
