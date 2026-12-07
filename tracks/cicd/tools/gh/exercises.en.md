---
title: "Exercises: GitHub CLI (gh)"
lang: en
track: cicd
kind: library
doc: exercises
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-07
---

# Exercises: GitHub CLI (gh)

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Branches of failed runs

**Task:** print the branches of `failure` runs from all pages.

**Expected result:** a branch name.

<details><summary>Hint</summary>

`--paginate` and `select`.

</details>

<details><summary>Solution</summary>

```console
$ gh api repos/{owner}/{repo}/actions/runs --paginate --jq '.workflow_runs[] | select(.conclusion == "failure") | .head_branch'
feature/x
```

</details>

## 2. Field types

**Task:** send a number and a string with the same digits.

**Expected result:** the body holds `5` and `"5"`.

<details><summary>Hint</summary>

`-F` and `-f`.

</details>

<details><summary>Solution</summary>

```console
$ gh api echo -F retries=5 -f build=5
{"method": "POST", "query": "", "body": {"build": "5", "retries": 5}}
```

</details>

## 3. List the successful ones

**Task:** print the ids of successful runs from all pages, one per line.

**Expected result:** two numbers.

<details><summary>Hint</summary>

`--slurp` does not combine with `--jq`: filter page by page.

</details>

<details><summary>Solution</summary>

```console
$ gh api repos/{owner}/{repo}/actions/runs --paginate --jq '.workflow_runs[] | select(.conclusion == "success") | .id'
101
103
```

</details>
