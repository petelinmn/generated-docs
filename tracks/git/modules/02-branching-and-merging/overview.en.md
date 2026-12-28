---
title: "Branching and merging"
lang: en
track: git
kind: module
doc: overview
slug: 02-branching-and-merging
part: 1
levels: [1, 2, 3, 4, 5]
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Branching and merging

🌐 [Русский](overview.ru.md) · **English**

> Module: branches, fast-forward and merge, conflicts, detached HEAD.

## In a nutshell

A **branch** in Git is a movable pointer to a commit, so creating one is instant. You develop a change in a branch apart from the main line and then **merge** it back. If both sides changed the same place, Git stops with a **conflict** and a human decides.

## Key ideas

- `git switch -c name` creates a branch and moves to it.
- If the main branch has not moved, merging is just moving the pointer forward (**fast-forward**).
- Otherwise a **merge commit** with two parents is created.
- A merge compares three versions: the common ancestor and both sides.
- A conflict is not a disaster: `git merge --abort` always takes you back.
- A commit without a branch is easy to lose (**detached HEAD**).

## Minimal example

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

## When to use and when not

| Situation | What to do |
|---|---|
| Any task longer than one commit | a separate branch |
| You want to see that a change was a branch | `merge --no-ff` |
| `main` needs one tidy commit | `merge --squash` |
| Branches living for months | avoid: conflicts grow |

## Levels of this material

| Level | What's inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basics](basics.en.md) | create a branch, switch, merge |
| [2. Advanced](advanced.en.md) | merge commit, conflicts, squash, detached HEAD |
| [3. Expert](expert.en.md) | three-way merge, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/examples/) | scripts in throwaway repositories: fast-forward, a merge commit, a conflict, squash and a detached HEAD; [exercise solutions](code/solutions/) |
| 6. Tests | not generated yet — `/learn git 02-branching-and-merging level 6` |

## Related materials

- Before: [01 · Git basics](../01-basics/overview.en.md)
- Next: [03 · Remote repositories](../03-remotes/overview.en.md)
- Branching strategies: [CI/CD: Git for CI/CD](../../../cicd/modules/02-git-workflows/overview.en.md)
- Undoing a merge: [04 · Undoing changes](../04-undoing-changes/overview.en.md)
- Viewing branches: [05 · Exploring history](../05-exploring-history/overview.en.md)
- An alternative to merging: [06 · Rebase](../06-rebase/overview.en.md)
- Several branches at once: [07 · Stash and worktrees](../07-stash-and-worktrees/overview.en.md)
- Team workflows: [08 · Workflows](../08-workflows/overview.en.md)
