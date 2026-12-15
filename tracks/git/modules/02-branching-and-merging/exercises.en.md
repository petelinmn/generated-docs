---
title: "Exercises: Branching and merging"
lang: en
track: git
kind: module
doc: exercises
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Exercises: Branching and merging

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

> The solutions as runnable scripts: [`code/solutions/`](code/solutions/). Each prints `OK` for every check that holds.

## 1. 🟢 A branch and a fast-forward

**Task:** make a change in a `feature` branch and merge it into `main`.

**Expected result:** `Fast-forward` in the merge output.

<details><summary>Hint</summary>

`switch -c`, commit, `switch main`, `merge`.

</details>

<details><summary>Solution</summary>

```console
$ git switch -c feature
Switched to a new branch 'feature'
$ echo 'login' > login.txt; git add .; git commit -qm "Add login"
$ git switch main
Switched to branch 'main'
$ ls
app.cfg
$ git merge feature
Updating 25ecb04..907322b
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git branch -d feature
Deleted branch feature (was 907322b).
```

</details>

## 2. 🟡 A merge commit

**Task:** add a commit to `main` and to `search` and merge the branches.

**Expected result:** a graph with two lines.

<details><summary>Hint</summary>

`git log --oneline --graph`.

</details>

<details><summary>Solution</summary>

```console
$ # "Add search" committed on branch search, "Add docs" on main
$ git merge --no-edit search
Merge made by the 'ort' strategy.
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git log --oneline --graph
*   3cb0fa7 Merge branch 'search'
|\
| * 13231f6 Add search
* | ede722a Add docs
|/
* 907322b Add login
* 25ecb04 Initial
```

</details>

## 3. 🟡 Resolve a conflict

**Task:** change one line of `app.cfg` differently in two branches, merge and choose a third value.

**Expected result:** a merge commit with `color = teal`.

<details><summary>Hint</summary>

Edit the file, then `add` and `commit`.

</details>

<details><summary>Solution</summary>

```console
$ # branch green sets color = green, main sets color = red
$ git merge green
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.cfg
$ cat app.cfg
title
<<<<<<< HEAD
color = red
=======
color = green
>>>>>>> green
end
```

```console
$ printf "title\ncolor = teal\nend\n" > app.cfg && git add app.cfg && git commit --no-edit
[main eea6bc4] Merge branch 'green'
```

</details>

## 4. 🔴 See the ancestor

**Task:** repeat the conflict so that the original value is visible in the file.

**Expected result:** a `|||||||` block with the line `color = blue`.

<details><summary>Hint</summary>

`merge.conflictStyle`.

</details>

<details><summary>Solution</summary>

```console
$ git config merge.conflictStyle zdiff3; git merge --abort; git merge green >/dev/null; cat app.cfg
title
<<<<<<< HEAD
color = red
||||||| 3cb0fa7
color = blue
=======
color = green
>>>>>>> green
end
```

</details>
