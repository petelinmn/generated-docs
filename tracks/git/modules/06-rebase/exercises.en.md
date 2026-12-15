---
title: "Exercises: Rebase"
lang: en
track: git
kind: module
doc: exercises
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Exercises: Rebase

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

## 1. 🟢 Update a branch

**Task:** `main` moved ahead by one commit. Move `feature` onto its tip without a merge commit.

**Expected result:** the history is linear: `Base`, `M1`, `F1`, `F2`.

<details><summary>Hint</summary>

While on `feature`, rebase onto `main`.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline --graph --all
* 4b68bed M1
| * 8366b8f F2
| * e7336ef F1
|/
* 163d7c2 Base
$ git switch feature
$ git rebase main
Rebasing (1/2)Rebasing (2/2)Successfully rebased and updated refs/heads/feature.
$ git log --oneline --graph --all
* 7db17ca F2
* de2bf1f F1
* 4b68bed M1
* 163d7c2 Base
```

</details>

## 2. 🟡 Squash the "wip"

**Task:** you have commits `Work 1` to `Work 4`. Combine the first two, delete the third, rename the fourth.

**Expected result:** three commits: `Base`, `Work 1`, `Work 4, reworded`.

<details><summary>Hint</summary>

`rebase -i`, the commands `squash`, `drop`, `reword`.

</details>

<details><summary>Solution</summary>

```console
$ # the list after editing (squash 2 into 1, drop 3, reword 4):
pick 311712f # Work 1
squash caf139f # Work 2
drop 55fb16e # Work 3
reword 8994f65 # Work 4
$ git log --oneline
db6ccc2 Work 4, reworded
ded19b3 Work 1
163d7c2 Base
```

</details>

## 3. 🟡 Fix an old commit

**Task:** after `Add a1` and `Add a2` you realized you forgot a line in `a1`. Fix it so the history stays two commits.

**Expected result:** two commits; `a1` contains both lines.

<details><summary>Hint</summary>

`git commit --fixup` and autosquash.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline | head -3
b78b033 fixup! Add a1
546d40f Add a2
be2c653 Add a1
$ GIT_SEQUENCE_EDITOR=true git rebase -i --autosquash main
Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/ai.
$ git log --oneline | head -2
4587009 Add a2
6d86379 Add a1
$ cat a1                            # the fixup was folded into "Add a1"
1
1b
```

</details>

## 4. 🔴 Pull a branch out of another

**Task:** `feat2` grew out of `dev`, and `dev` is not ready. Move only the commits of `feat2` onto `main`.

**Expected result:** the history of `feat2` is `FEAT` on top of `main`, without `D1`.

<details><summary>Hint</summary>

`--onto` with three arguments.

</details>

<details><summary>Solution</summary>

```console
$ git log --oneline --graph base2..feat2    # feat2 grew out of dev, dev out of base2
* 9ab759e FEAT
* e1c4e46 D1
$ git rebase --onto main dev feat2          # take what is after dev and put it on main
Rebasing (1/1)Successfully rebased and updated refs/heads/feat2.
$ git log --oneline | head -2
7102225 FEAT
268b311 M3
```

</details>
