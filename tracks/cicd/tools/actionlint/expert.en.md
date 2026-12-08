---
title: "actionlint: expert"
lang: en
track: cicd
kind: library
doc: expert
slug: actionlint
part: 2
tags: [cicd, actionlint, github-actions, static-analysis, linting]
versions: "actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# actionlint: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Configuration, reusable workflows and wiring into a project.

## Custom runners and configuration

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  gpu:
    runs-on: [self-hosted, gpu-large]
    steps:
      - run: echo
```

```console
$ actionlint
.github/workflows/ci.yml:4:28: label "gpu-large" is unknown. available labels are "windows-latest", "windows-latest-8-cores", "windows-2025", "windows-2025-vs2026", "windows-2022", "windows-11-arm", "ubuntu-slim", "ubuntu-latest", "ubuntu-latest-4-cores", "ubuntu-latest-8-cores", "ubuntu-latest-16-cores", "ubuntu-24.04", "ubuntu-24.04-arm", "ubuntu-22.04", "ubuntu-22.04-arm", "macos-latest", "macos-latest-xlarge", "macos-latest-large", "macos-26-intel", "macos-26-xlarge", "macos-26-large", "macos-26", "macos-15-intel", "macos-15-xlarge", "macos-15-large", "macos-15", "macos-14-xlarge", "macos-14-large", "macos-14", "self-hosted", "x64", "arm", "arm64", "linux", "macos", "windows". if it is a custom label for self-hosted runner, set list of labels in actionlint.yaml config file [runner-label]
  |
4 |     runs-on: [self-hosted, gpu-large]
  |                            ^~~~~~~~~~
```

`.github/actionlint.yaml`:

```yaml
self-hosted-runner:
  labels:
    - gpu-large
```

```console
$ actionlint
```

`actionlint -init-config` writes a starter file. It is also where `config-variables` and per-path ignore rules are declared.

## Reusable workflows

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  call:
    uses: ./.github/workflows/build.yml
    with:
      versin: "10"
```

```console
$ actionlint .github/workflows/ci.yml
.github/workflows/ci.yml:4:11: input "version" is required by "./.github/workflows/build.yml" reusable workflow [workflow-call]
  |
4 |     uses: ./.github/workflows/build.yml
  |           ^~~~~~~~~~~~~~~~~~~~~~~~~~~~~
.github/workflows/ci.yml:6:7: input "versin" is not defined in "./.github/workflows/build.yml" reusable workflow. defined input is "version" [workflow-call]
  |
6 |       versin: "10"
  |       ^~~~~~~
```

For local `uses: ./…` calls input names and requiredness are checked. For other repositories actionlint downloads nothing; it knows the inputs of popular actions from bundled metadata.

## The if trap

`.github/workflows/ci.yml`:

```yaml
on: push
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: echo release
        if: ${{ github.ref == 'refs/heads/main' }} && success()
```

```console
$ actionlint
.github/workflows/ci.yml:7:13: if: condition "${{ github.ref == 'refs/heads/main' }} && success()" is always evaluated to true because extra characters are around ${{ }} [if-cond]
  |
7 |         if: ${{ github.ref == 'refs/heads/main' }} && success()
  |             ^~~
```

Text outside `${{ }}` turns the whole condition into a non-empty string, which is always true: the step would run on every branch. Write `if: github.ref == 'refs/heads/main' && success()` entirely without the braces or entirely inside them.

## Wiring into a project

```yaml
- name: Lint workflows
  run: |
    go install github.com/rhysd/actionlint/cmd/actionlint@v1.7.12
    "$(go env GOPATH)/bin/actionlint" -color
```

- Pin the version: newer releases add checks.
- Locally hook it up with [pre-commit](../pre-commit/overview.en.md) (the repository ships a hook).
- When `shellcheck` and `pyflakes` are installed, scripts in `run` are checked too; disable with `-shellcheck=` and `-pyflakes=`.
- Editor extensions show the same messages while typing.

> ⚠️ Check: the CI step, the pre-commit hook, the shellcheck/pyflakes integrations and editor extensions were not run.

## Interview questions

<details><summary>1. What does empty output mean?</summary>

No findings, exit code 0.

→ [basics](basics.en.md#a-clean-run)

</details>

<details><summary>2. What does GitHub substitute for a missing property?</summary>

An empty string.

→ [basics](basics.en.md#mistakes-in-expressions)

</details>

<details><summary>3. What is needed to see another job's outputs?</summary>

`needs`.

→ [advanced](advanced.en.md#needs-and-outputs)

</details>

<details><summary>4. How to use an issue title in a script safely?</summary>

Through `env`.

→ [advanced](advanced.en.md#script-injection)

</details>

<details><summary>5. How to suppress one message?</summary>

`-ignore` with a regex.

→ [advanced](advanced.en.md#output-format-and-suppression)

</details>

<details><summary>6. Where to declare a custom runner label?</summary>

In `.github/actionlint.yaml`.

→ [expert](expert.en.md#custom-runners-and-configuration)

</details>

<details><summary>7. Are other repositories' reusable workflows checked?</summary>

Their files are not downloaded.

→ [expert](expert.en.md#reusable-workflows)

</details>

<details><summary>8. Why is `${{ a }} && b` in `if` always true?</summary>

It is a non-empty string.

→ [expert](expert.en.md#the-if-trap)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [05 · Workflow syntax](../../modules/05-workflow-syntax/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [14 · Pipeline security](../../modules/14-pipeline-security/overview.en.md)
- [act](../../tools/act/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)

## Sources

- [actionlint checks](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/checks.md)
- [actionlint usage](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/usage.md)
- [actionlint configuration](https://github.com/rhysd/actionlint/blob/v1.7.12/docs/config.md)
