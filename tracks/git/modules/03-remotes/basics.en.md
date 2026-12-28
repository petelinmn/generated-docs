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
updated: 2026-12-28
---

# Remote repositories: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/examples/)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Code:** [`examples/01-clone-and-push.sh`](code/examples/01-clone-and-push.sh), [`examples/02-diverged.sh`](code/examples/02-diverged.sh). The scripts create everything in a temporary folder and clean up after themselves, so paths may differ from the ones in the text; the behavior and output are the same.

## What this module is about

The branches from [module 02](../02-branching-and-merging/basics.en.md) lived in one repository. Teamwork requires exchanging commits between repositories: each developer has their own copy and the common meeting point is a server (GitHub, GitLab, a company server). By the end of the module the reader can:

- clone a repository and send commits with `push`;
- explain what `origin/main` and a tracking branch are;
- handle a rejected `push`: `fetch`, comparison, `pull --rebase`;
- safely push rewritten commits with `--force-with-lease`.

## The model: your own desk and a shared notice board

Every developer has a full copy of the history. A **remote** is another copy, usually on a server; the name `origin` is the standard name of the place you cloned from. A **remote-tracking branch**, for example `origin/main`, is your record of where the branch was on the server at the last `fetch`. It is not a "live" state of the server. `git fetch` updates the records, `git push` sends your commits and `git pull` is `fetch` plus integration (merge or rebase).

```mermaid
flowchart LR
  S[("server: main")] -->|"fetch"| T["origin/main (your record)"]
  T -->|"merge / rebase"| M["main (local)"]
  M -->|"push"| S
```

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

## A scenario: a rewritten commit and a safe forced push

Ann moved (`rebase`) her branches onto the updated `main`. The commit hashes changed and an ordinary `push` is rejected: the history is rewritten. A forced push is needed but a plain `--force` would wipe other people's commits. `--force-with-lease` checks that the server holds exactly what Ann saw at her last `fetch`. Only she worked on the branch `alone`; in `shared` Bob managed to add his own commit.

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null
git clone -q server.git bob 2>/dev/null
cd ann && echo base > base.txt && git add . && git commit -qm "Base" && git push -q origin main
git switch -qc alone && echo a > a.txt && git add . && git commit -qm "Alone: feature" && git push -q -u origin alone
git switch -qc shared main && echo s > s.txt && git add . && git commit -qm "Shared: Ann" && git push -q -u origin shared
cd ..
cd bob && git pull -q && git switch -q shared && echo b > b.txt && git add . && git commit -qm "Shared: Bob" && git push -q && cd ..

echo "--- main moves on; Ann rebases both branches onto it"
cd ann && git switch -q main && echo more >> base.txt && git commit -qam "Main moves on" && git push -q origin main
git switch -q alone && git rebase -q main
echo "--- plain push is rejected: the history was rewritten"
git push 2>&1 | head -2
echo "--- nobody else touched the branch: the lease holds"
git push --force-with-lease 2>&1 | head -3
git switch -q shared && git rebase -q main
echo "--- Bob pushed to this branch meanwhile (Ann has not fetched)"
git push --force-with-lease 2>&1 | head -3
echo "--- look at what Bob added"
git fetch -q
git log --oneline origin/shared
```

```text
--- main moves on; Ann rebases both branches onto it
--- plain push is rejected: the history was rewritten
To /lab/server.git
 ! [rejected]        alone -> alone (non-fast-forward)
--- nobody else touched the branch: the lease holds
To /lab/server.git
 + 36c22c3...cb9c35a alone -> alone (forced update)
--- Bob pushed to this branch meanwhile (Ann has not fetched)
To /lab/server.git
 ! [rejected]        shared -> shared (stale info)
error: failed to push some refs to '/lab/server.git'
--- look at what Bob added
7645d3b Shared: Bob
95c2706 Shared: Ann
b8c0691 Base
```

### Walkthrough

- An ordinary `git push` after `rebase` is rejected: the server and Ann hold different commits with the same changes.
- For `alone` `--force-with-lease` passes (`forced update`): the server holds exactly the commit that Ann received last time.
- For `shared` the same command refuses (`stale info`): the server holds Bob's commit that Ann does not have; a plain `--force` would erase it. After `git fetch` `origin/shared` shows `Shared: Bob`; next it must be included in her branch and not overwritten.
- A limitation: the "lease" is checked against the last `fetch`. If `git fetch` is run first and then `--force-with-lease` without integrating, the check passes and Bob's commit is wiped. So after `fetch` look at `origin/shared` first.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| get a project | `git clone` | copying an archive |
| see what is new without changing anything | `git fetch` + `git log main..origin/main` | `git pull` right away |
| `push` is rejected | `fetch`, then `pull --rebase` or merge | `push --force` |
| push your own rewritten branch | `--force-with-lease` | `--force` |
| regular teamwork | short branches and frequent syncing ([module 08](../08-workflows/basics.en.md)) | long work without `pull` |

Comparison with analogues: In a centralized system (SVN) a commit goes to the server at once; in Git `commit` is local and the exchange is separate commands `push` and `fetch` so work is possible without a network. Hosts (GitHub, GitLab) add pull requests but that is a host feature and not Git. The choice of `merge` or `rebase` at `pull` is a team agreement. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. What does `git status -sb` show after `fetch` if the server got one commit and you have one local commit?
2. Why is `--force-with-lease` safer than `--force`?
3. How does `git pull --rebase` differ from `git pull --no-rebase`?

<details>
<summary>Answers</summary>

1. `## main...origin/main [ahead 1, behind 1]`: the branches diverged and a merge or rebase is needed.
2. `--force-with-lease` pushes by force only if the server still points to the commit you saw at the last `fetch`; otherwise it refuses (`stale info`) and someone else's work is not lost.
3. `--rebase` replays your local commits on top of the others' (a linear history); `--no-rebase` creates a merge commit.

</details>

## Beginner mistakes

- ❌ `push --force` to “get rid of the error” → ✅ `fetch` first and look at what is there.
- ❌ Taking `origin/main` for the current server state: it is the data of the last `fetch`.
- ❌ Not pulling for a long time: conflicts pile up.

## Summary

- `git clone` makes a copy and configures `origin`; `git push` sends commits.
- `origin/main` is a record of the server state at the last `fetch` and not the live state.
- A rejected `push` protects someone else's work: `fetch` and look first, then `pull --rebase` or merge.
- `A..B` are the commits that are in `B` but not in `A`.
- A forced push only with `--force-with-lease` and only for your own branches.

**Next:** how to undo changes — `restore`, `reset`, `revert` — in [module 04](../04-undoing-changes/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Working with Remotes](https://git-scm.com/book/en/v2/Git-Basics-Working-with-Remotes)
- [git-push](https://git-scm.com/docs/git-push)
- [git-pull](https://git-scm.com/docs/git-pull)
