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
updated: 2026-12-15
---

# Workflows: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ. A pull request is a hosting feature (GitHub, GitLab), not Git; this page covers the commands behind it.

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

## Beginner mistakes

- ❌ A long-lived "my" branch → ✅ pull `main` in more often (`rebase` or `merge`) and split the task.
- ❌ Committing straight to `main` in a team → ✅ branch protection and PRs.
- ❌ A huge PR → ✅ small changes, a review within an hour.
- ❌ Deleting a branch after a squash merge with `-d` and getting scared → ✅ that is expected, use `-D` or delete on the host.

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Branching Workflows](https://git-scm.com/book/en/v2/Git-Branching-Branching-Workflows)
- [Pro Git: Distributed Workflows](https://git-scm.com/book/en/v2/Distributed-Git-Distributed-Workflows)
- [git-merge](https://git-scm.com/docs/git-merge)
