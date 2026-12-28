---
title: "Workflows: basics"
lang: en
track: git
kind: module
doc: basics
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Workflows: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

The commands from modules [02](../02-branching-and-merging/basics.en.md), [03](../03-remotes/basics.en.md) and [06](../06-rebase/basics.en.md) are tools. A workflow is a team agreement on how to use them: where the work lives, how it gets into `main`, who reviews and when. By the end of the module the reader can:

- carry a task through the cycle "branch → push → pull request → merge → cleanup";
- choose between a merge commit, squash and rebase when merging a PR;
- find merged branches and remove stale records;
- formulate the rules of a short branch and a stable `main`.

## The model: a task conveyor

The team works like a conveyor. `main` has one role: always working. Each task goes on a separate short branch; it is pushed to the server and a **pull request** (PR, merge request) is opened: a merge request where colleagues look at the changes and automatic checks run. After approval the branch is merged and deleted. A PR is a host feature (GitHub, GitLab) and not Git; ordinary commands stand behind it. Three ways of merging give different history: a **merge commit** keeps the branch, **squash** glues it into one commit and **rebase** makes history linear.

```mermaid
flowchart LR
  M["main (always works)"] -->|"switch -c"| F["feature branch"]
  F -->|"push + PR"| R["review + checks"]
  R -->|"merge / squash / rebase"| M
  R -->|"delete branch"| X["cleanup"]
```

## A branch per task

The basic cycle of almost any process:

```bash
git switch main && git pull --ff-only
git switch -c feature/login        # a short branch for one task
# work, commits
git push -u origin feature/login   # then a pull request
```

The rules that make this cycle safe:

- the branch lives **briefly**: the longer, the more painful the merge;
- a branch has **one** goal: easier review and rollback;
- `main` always works: checks are mandatory before merging.

## Three ways to merge a pull request

| Method | Command | Result |
|---|---|---|
| Merge commit | `git merge --no-ff` | a graph with a branch, all commits kept |
| Squash | `git merge --squash` | one commit instead of the branch |
| Rebase | `git rebase` + `merge --ff-only` | linear history, commits kept (with new hashes) |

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

`--no-ff` creates a merge commit even when a fast-forward is enough: the graph shows that a branch existed.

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

Squash glues the branch into one commit. The history of `main` is shorter, but Git loses the link: for it the branch `topic` is **not merged**, so `git branch -d` refuses to delete it (you need `-D`). Hosting services delete such branches for you.

## Which branches are already merged

```console
$ git branch --merged                 # fully merged into the current branch
* main
  t3
$ git branch --no-merged
  release/1.0
  topic
```

`--merged` helps clean up old branches; it does not work for branches merged by squash.

## A scenario: the full cycle of a task from branch to cleanup

A typical team day: Ann takes a task, makes a branch and sends it for review; Bob (in the role of whoever merges the pull request) merges the branch into `main` and deletes it on the server; Ann cleans up after herself. The server in the example is a local bare repository; on GitHub and GitLab a button in the interface does the merge and the branch deletion while Ann's commands are the same.

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null && git clone -q server.git bob 2>/dev/null
cd ann && echo base > app.txt && git add . && git commit -qm "Base" && git push -q origin main
echo "--- Ann: a branch per task, pushed for review"
git switch -qc feature/login
echo login > login.txt && git add . && git commit -qm "Add login form"
git push -q -u origin feature/login
git branch -vv
echo "--- the review is done: Bob merges the branch into main and deletes it on the server"
cd ../bob && git pull -q && git fetch -q
git switch -q main && git merge -q --no-ff origin/feature/login -m "Merge feature/login"
git push -q origin main
git push origin --delete feature/login 2>&1 | tail -1
cd ../ann
echo "--- Ann after the merge: the remote branch is gone but her local record remains"
git fetch -q
git branch -r
git fetch -q --prune
git branch -r
echo "--- clean up local branches that were merged"
git switch -q main && git pull -q --ff-only
git branch --merged
git branch -d feature/login
git log --oneline --graph
```

```text
--- Ann: a branch per task, pushed for review
* feature/login 24cba63 [origin/feature/login] Add login form
  main          e0cf322 [origin/main] Base
--- the review is done: Bob merges the branch into main and deletes it on the server
 - [deleted]         feature/login
--- Ann after the merge: the remote branch is gone but her local record remains
  origin/HEAD -> origin/main
  origin/feature/login
  origin/main
  origin/HEAD -> origin/main
  origin/main
--- clean up local branches that were merged
  feature/login
* main
Deleted branch feature/login (was 24cba63).
*   13c1df3 Merge feature/login
|\  
| * 24cba63 Add login form
|/  
* e0cf322 Base
```

### Walkthrough

- The branch `feature/login` tracks `origin/feature/login` (`git branch -vv`): `-u` on the first push set up the link.
- The merge was made with `--no-ff` so the graph shows the merge commit and the branch although a `fast-forward` was possible. How to use the three ways of merging is shown by the table above.
- After the branch is deleted on the server Ann keeps the record `origin/feature/login`. `git fetch --prune` removes stale records.
- `git branch --merged` lists merged branches: `feature/login` can be deleted with the safe `-d`. If the PR had been merged by squash Git would not see the branch as merged and `-D` would be needed (see the section above).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| an ordinary team task | a short branch per task + a PR | commits straight to `main` |
| development history matters | a merge commit (`--no-ff`) | squash (loses the branch commits) |
| a concise `main` is needed, the branch has noisy commits | squash | a merge commit |
| a linear history with separate commits is needed | rebase + fast-forward | a merge commit |
| long development of a large feature | split into small PRs, feature flags | a branch for months |
| a fix in a released version | a branch from a tag or a release branch | a change in `main` and a rebuild of everything |

Comparison with analogues: Well-known models are GitHub Flow (one `main` and short branches), GitFlow (additionally `develop` and release branches) and trunk-based development (everyone commits to `main` in very small steps with feature flags). GitHub Flow is the simplest and suits most; GitFlow is justified for rare versions supported in parallel; trunk-based requires mature automatic tests. CI/CD processes are in the [CI/CD track](../../../cicd/overview.en.md). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does `git branch -d` refuse to delete a branch merged by squash?
2. What does `git fetch --prune` do and when is it needed?
3. How does `git merge --no-ff` differ from a plain `git merge` if the branch simply continues `main`?

<details>
<summary>Answers</summary>

1. Squash creates a new commit unrelated to the branch commits: for Git the branch is not merged. The branch is deleted with `-D` or on the host after making sure the PR is merged.
2. It removes local records of remote branches that are no longer on the server; it is needed after a PR is merged with branch deletion.
3. A plain `git merge` would do a fast-forward without a new commit; `--no-ff` still creates a merge commit and the graph shows that the branch existed.

</details>

## Beginner mistakes

- ❌ A long-lived "my" branch → ✅ pull `main` in more often (`rebase` or `merge`) and split the task.
- ❌ Committing straight to `main` in a team → ✅ branch protection and PRs.
- ❌ A huge PR → ✅ small changes, a review within an hour.
- ❌ Deleting a branch after a squash merge with `-d` and getting scared → ✅ that is expected, use `-D` or delete on the host.

## Summary

- The work cycle: a short branch per task → push → PR → merge → branch deletion.
- `main` must work: checks and review are mandatory before merging.
- Ways to merge: a merge commit (keeps the branch), squash (one commit), rebase (linear history).
- `git branch --merged` finds merged branches; after squash it does not see them.
- `git fetch --prune` removes records of deleted branches.

**Next:** what to do when something went wrong — `reflog` and `bisect` — in [module 09](../09-recovery-and-bisect/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Branching Workflows](https://git-scm.com/book/en/v2/Git-Branching-Branching-Workflows)
- [Pro Git: Distributed Workflows](https://git-scm.com/book/en/v2/Distributed-Git-Distributed-Workflows)
- [git-merge](https://git-scm.com/docs/git-merge)
