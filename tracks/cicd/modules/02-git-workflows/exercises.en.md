---
title: "Exercises: Git for CI/CD"
lang: en
track: cicd
kind: module
doc: exercises
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Exercises: Git for CI/CD

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A branch and a merge

**Task:** create a repository, a `feature/login` branch with a commit, a commit in `main`, and merge the branch with a merge commit.

**Expected result:** `git log --oneline --graph` shows the fork and `Merge feature/login`.

<details><summary>Hint</summary>

`git merge --no-ff`.

</details>

<details><summary>Solution</summary>

```bash
git init -q -b main app && cd app
echo v1 > app.txt && git add . && git commit -qm "feat: initial app"
git switch -c feature/login
echo login > login.txt && git add . && git commit -qm "feat: add login"
git switch main
echo hotfix > hotfix.txt && git add . && git commit -qm "fix: urgent hotfix"
git merge --no-ff -m "Merge feature/login" feature/login
git log --oneline --graph
```

</details>

## 2. 🟡 Squash

**Task:** merge a branch with two "wip" commits using squash and explain why `git branch -d` does not delete it.

**Expected result:** `main` has one commit `feat: search (#12)`; `-d` refuses, `-D` deletes.

<details><summary>Hint</summary>

`git merge --squash` does not create the commit itself.

</details>

<details><summary>Solution</summary>

```bash
git switch -c feature/search
echo s1 > search.txt && git add . && git commit -qm "wip 1"
echo s2 > search.txt && git commit -qam "wip 2"
git switch main
git merge --squash feature/search && git commit -qm "feat: search (#12)"
git branch --merged main      # feature/search is not listed
git branch -d feature/search  # error: not fully merged
git branch -D feature/search
```

</details>

## 3. 🟡 Release tags

**Task:** create a lightweight and an annotated tag, compare `git describe` and the object types.

**Expected result:** without an annotated tag `describe` fails; with it — `v1.0.0`; `cat-file -t` → `tag`.

<details><summary>Hint</summary>

`git tag -a`.

</details>

<details><summary>Solution</summary>

```bash
git tag v0.9.0 HEAD~1
git describe                  # fatal: No annotated tags ... try --tags
git describe --tags
git tag -a v1.0.0 -m "Release 1.0.0"
git describe                  # v1.0.0
git cat-file -t v1.0.0        # tag
```

</details>

## 4. 🔴 A shallow clone

**Task:** reproduce the `git describe` failure in a `--depth 1` clone (as in CI) and fix it two ways: in Git and in a workflow.

**Expected result:** first `No names found`, after fetching — the tag name.

<details><summary>Hint</summary>

`git fetch --unshallow --tags`; `actions/checkout` has `fetch-depth`.

</details>

<details><summary>Solution</summary>

```bash
git clone -q --depth 1 "file://$PWD/app" shallow && cd shallow
git describe                  # fatal: No names found
git fetch -q --unshallow --tags
git describe
```

In GitHub Actions:

```yaml
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0   # full history and tags
```

</details>
