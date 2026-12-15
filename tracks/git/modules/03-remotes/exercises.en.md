---
title: "Exercises: Remote repositories"
lang: en
track: git
kind: module
doc: exercises
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Exercises: Remote repositories

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; hints and solutions are under spoilers.

> The solutions as runnable scripts: [`code/solutions/`](code/solutions/). Each prints `OK` for every check that holds.

## 1. 🟢 Your own “server”

**Task:** create a bare repository, clone it and push the first commit.

**Expected result:** `[new branch] main -> main`.

<details><summary>Hint</summary>

`git init --bare`, `clone`, `commit`, `push`.

</details>

<details><summary>Solution</summary>

```console
$ git init -q --bare server.git        # plays the role of the server
$ git clone server.git ann
Cloning into 'ann'...
warning: You appear to have cloned an empty repository.
done.
$ cd ann; echo one > a.txt; git add .; git commit -qm "One"
$ git push
To /lab/g/server.git
 * [new branch]      main -> main
$ git remote -v
origin	/lab/g/server.git (fetch)
origin	/lab/g/server.git (push)
$ git branch -vv
* main bbc7f7c [origin/main] One
```

</details>

## 2. 🟡 Two developers

**Task:** create a divergence from two clones and push your work without a merge commit.

**Expected result:** a linear graph of three commits.

<details><summary>Hint</summary>

`fetch`, then `pull --rebase`.

</details>

<details><summary>Solution</summary>

```console
$ git fetch
From /lab/g/server
   bbc7f7c..78d0c5b  main       -> origin/main
$ git status -sb
## main...origin/main [ahead 1, behind 1]
$ git log --oneline main..origin/main
78d0c5b Two from Bob
$ git log --oneline origin/main..main
2746f62 Three from Ann
```

```console
$ git pull
hint: You have divergent branches and need to specify how to reconcile them.
...
fatal: Need to specify how to reconcile divergent branches.
$ git pull --rebase
Rebasing (1/1)Successfully rebased and updated refs/heads/main.
$ git log --oneline --graph
* 3ce86ce Three from Ann
* 78d0c5b Two from Bob
* bbc7f7c One
$ git push
To /lab/g/server.git
   78d0c5b..3ce86ce  main -> main
```

</details>

## 3. 🟡 Publish a branch and a tag

**Task:** push a new branch with an upstream and an annotated tag.

**Expected result:** the branch and the tag are visible in `ls-remote`.

<details><summary>Hint</summary>

`push -u` and a separate `push` of the tag.

</details>

<details><summary>Solution</summary>

```console
$ git switch -c feature
$ echo f > f.txt; git add .; git commit -qm "Feature"
$ git push
fatal: The current branch feature has no upstream branch.
...
$ git push -u origin feature
To /lab/g/server.git
 * [new branch]      feature -> feature
branch 'feature' set up to track 'origin/feature'.
```

```console
$ git tag -a v1.0 -m "Release 1.0"
$ git push
Everything up-to-date
$ git ls-remote --tags origin
$ git push origin v1.0
To /lab/g/server.git
 * [new tag]         v1.0 -> v1.0
$ git ls-remote --tags origin
d2252d1e0fef7de73e42ec3055ee834f3f427882	refs/tags/v1.0
cf53819515be12dcf2903d2ea6b70401e8107a85	refs/tags/v1.0^{}
```

</details>

## 4. 🔴 Reproduce losing a commit

**Task:** show on the bench how `--force-with-lease` after `fetch` erases someone else's commit.

**Expected result:** “Bob work” disappears from `origin/main`.

<details><summary>Hint</summary>

Two clones, `commit --amend`, `fetch`.

</details>

<details><summary>Solution</summary>

```console
$ # Bob pushed "Bob work"; Ann amended her last commit and has not fetched
$ git push --force-with-lease
To /lab/g/server.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/g/server.git'
$ git fetch -q
$ git push --force-with-lease
To /lab/g/server.git
 + 8788866...cf53819 main -> main (forced update)
$ git log --oneline -3 origin/main
cf53819 Rewritten
78d0c5b Two from Bob
bbc7f7c One
```

</details>
