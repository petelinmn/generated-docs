---
title: "Exercises: Workflows"
lang: en
track: git
kind: module
doc: exercises
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Workflows

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Merge without noise

**Task:** merge branch `t3` into `main` so that a merge commit remains, and look at the graph.

**Expected result:** the branch is visible in `git log --graph`.

<details><summary>Hint</summary>

The option against fast-forward.

</details>

<details><summary>Solution</summary>

```console
$ git merge --no-ff t3 -m "Merge t3"  # a merge commit even when a fast-forward is possible
Merge made by the 'ort' strategy.
$ git log --oneline --graph -4
*   8d5de8f Merge t3
|\
| * 10a9452 T3
|/
* 95b72e6 Add topic (squashed)
```

</details>

## 2. 🟡 A fix into the release

**Task:** `main` has two commits, one of them a fix. Carry only the fix into `release/1.0` with a note of the source.

**Expected result:** the message has "(cherry picked from commit …)", the other commit is not carried.

<details><summary>Hint</summary>

`cherry-pick` with `-x`.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline --graph --all     # main has two new commits, release/1.0 is at the tag
* eb3c1f3 Fix crash
* 691e5b2 Add feature
* 21f9083 Initial
$ git switch release/1.0
$ git cherry-pick -x eb3c1f3          # copy only the fix
[release/1.0 2e29f05] Fix crash
 1 file changed, 1 insertion(+)
$ git log --oneline --graph --all
* eb3c1f3 Fix crash
* 691e5b2 Add feature
| * 2e29f05 Fix crash
|/
* 21f9083 Initial
$ git log -1 --format=%B
Fix crash

(cherry picked from commit eb3c1f325032e66bc5ed70770765e5097591455f)
```

</details>

## 3. 🟡 What is already carried

**Task:** check which `main` commits have not yet reached `release/1.0`.

**Expected result:** `+` for `Add feature`, `-` for `Fix crash`.

<details><summary>Hint</summary>

The command compares patches.

</details>

<details><summary>Solution</summary>

```console
$ git cherry -v release/1.0 main      # "-" = an equivalent patch is already there
+ 691e5b25226f3146b0b922b82902237e1758725b Add feature
- eb3c1f325032e66bc5ed70770765e5097591455f Fix crash
```

</details>

## 4. 🟡 Why the branch cannot be deleted

**Task:** after `merge --squash`, delete the branch `topic` and explain the error.

**Expected result:** an understanding of why `-D` is needed.

<details><summary>Hint</summary>

What does Git consider "merged"?

</details>

<details><summary>Solution</summary>

```console
$ git merge --squash topic            # topic has two commits
Updating 19dab95..6014546
Fast-forward
Squash commit -- not updating HEAD
 2 files changed, 2 insertions(+)
$ git status -s                       # staged, not committed
A  t1
A  t2
$ git commit -m "Add topic (squashed)"
$ git branch --merged main            # topic is not listed: Git does not see it as merged
* main
$ git branch -d topic
error: the branch 'topic' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D topic'
```

Git considers a branch merged only if its commits are reachable from the current branch; squash creates a new commit unrelated to `topic`.

</details>

## 5. 🔴 A build version

**Task:** get a version string for a commit one after the annotated tag `v1.1`.

**Expected result:** `v1.1-1-g…`.

<details><summary>Hint</summary>

You need an annotated tag and a command that describes a commit.

</details>

<details><summary>Solution</summary>

```console
$ git tag -a v1.1 -m "Release 1.1"
$ git describe
v1.1
$ git commit -m "After"
$ git describe                        # tag, commits since, g + short hash
v1.1-1-g448c7f3
$ git tag --contains HEAD~1
v1.1
$ git tag -l "v1.*" --sort=-version:refname
v1.1
v1.0
```

</details>
