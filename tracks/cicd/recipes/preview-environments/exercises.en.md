---
title: "Exercises: Preview environments for pull requests"
lang: en
track: cicd
kind: recipe
doc: exercises
slug: preview-environments
part: 3
tags: [cicd, preview-environments, kubernetes, github-actions, ephemeral-environments, cleanup]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Exercises: Preview environments for pull requests

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Check the sweep

**Task:** environments 21 and 22 exist, only 22 is open.

**Expected result:** only `pr-21` is removed.

<details><summary>Hint</summary>

the `OPEN_PRS` variable.

</details>

<details><summary>Solution</summary>

```console
$ OPEN_PRS='22' bash preview-sweep.sh
delete pr-21
namespace "pr-21" deleted
keep pr-22
```

</details>

## 2. Environment labels

**Task:** show the labels of environment 31's namespace.

**Expected result:** `preview=true` and `pr=31`.

<details><summary>Hint</summary>

`--show-labels`.

</details>

<details><summary>Solution</summary>

```console
$ kubectl get namespace pr-31 --show-labels
NAME    STATUS   AGE   LABELS
pr-31   Active   2s    kubernetes.io/metadata.name=pr-31,pr=31,preview=true
```

</details>

## 3. Remove on close

**Task:** a separate workflow for `closed` only.

**Expected result:** no actionlint findings.

<details><summary>Hint</summary>

`types: [closed]`.

</details>

<details><summary>Solution</summary>

`.github/workflows/preview.yml`:

```yaml
on:
  pull_request:
    types: [closed]
jobs:
  down:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: bash preview-down.sh "$PR"
        env:
          PR: ${{ github.event.pull_request.number }}
```

</details>
