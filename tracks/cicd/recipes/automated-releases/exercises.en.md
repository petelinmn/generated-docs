---
title: "Exercises: Automated releases"
lang: en
track: cicd
kind: recipe
doc: exercises
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: Automated releases

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Get a major

**Task:** write messages that yield `2.0.0` with the default configuration.

**Expected result:** version 2.0.0.

<details><summary>Hint</summary>

you need the footer.

</details>

<details><summary>Solution</summary>

```text
refactor: rename options | BREAKING CHANGE: --out renamed to --output
```

```console
The next release version is 2.0.0
```

</details>

## 2. The exclamation mark

**Task:** get `2.0.0` using `!`.

**Expected result:** version 2.0.0 with the conventionalcommits preset.

<details><summary>Hint</summary>

change the preset.

</details>

<details><summary>Solution</summary>

```text
fix!: reject empty names
```

```console
The next release version is 2.0.0
```

</details>

## 3. Only after tests

**Task:** write a workflow where the release depends on tests and is never cancelled.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`needs` and `concurrency`.

</details>

<details><summary>Solution</summary>

`.github/workflows/release.yml`:

```yaml
on:
  push:
    branches: [main]
concurrency:
  group: release
  cancel-in-progress: false
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo test
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
    steps:
      - run: echo release
```

</details>
