---
title: "Remote repositories: basics"
lang: en
track: git
kind: module
doc: basics
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-14
---

# Remote repositories: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Code:** [`examples/01-clone-and-push.sh`](code/examples/01-clone-and-push.sh), [`examples/02-diverged.sh`](code/examples/02-diverged.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

The examples were run with Git 2.53. A local bare repository — one without a working tree — plays the server; with GitHub or GitLab the commands are the same, only the address differs.

## Cloning and pushing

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

`[origin/main]` means that the local `main` **tracks** the `main` branch on `origin`.

```mermaid
flowchart LR
    S[(server: main)] -- fetch --> T[origin/main]
    T -- merge / rebase --> M[main]
    M -- push --> S
```

## A rejected push

```console
$ # Bob pushed a commit while Ann was working
$ git push
To /lab/g/server.git
 ! [rejected]        main -> main (fetch first)
error: failed to push some refs to '/lab/g/server.git'
hint: Updates were rejected because the remote contains work that you do not
hint: have locally. This is usually caused by another repository pushing to
hint: the same ref. If you want to integrate the remote changes, use
hint: 'git pull' before pushing again.
hint: See the 'Note about fast-forwards' in 'git push --help' for details.
```

This is a protection: accepting your `push` would lose your colleague's commit.

## Getting the changes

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

`A..B` are the commits that are in `B` but not in `A`.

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

When the histories diverged, `git pull` asks you to choose. `--rebase` replays your commits on top of the others, `--no-rebase` creates a merge commit. The choice can be remembered: `git config --global pull.rebase true`.

## Beginner mistakes

- ❌ `push --force` to “get rid of the error” → ✅ `fetch` first and look at what is there.
- ❌ Taking `origin/main` for the current server state: it is the data of the last `fetch`.
- ❌ Not pulling for a long time: conflicts pile up.

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Working with Remotes](https://git-scm.com/book/en/v2/Git-Basics-Working-with-Remotes)
- [git-push](https://git-scm.com/docs/git-push)
- [git-pull](https://git-scm.com/docs/git-pull)
