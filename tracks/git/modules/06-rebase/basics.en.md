---
title: "Rebase: basics"
lang: en
track: git
kind: module
doc: basics
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Rebase: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ.

## The idea

Branch `feature` split off at `Base`, and `main` moved ahead by commit `M1`. A merge would add a merge commit. Rebase instead "replants" `F1` and `F2` onto the tip of `main`.

```mermaid
flowchart LR
    subgraph before
    B1((Base)) --> M1a((M1))
    B1 --> F1a((F1)) --> F2a((F2))
    end
    subgraph after
    B2((Base)) --> M2((M1)) --> F1b(("F1′")) --> F2b(("F2′"))
    end
```

## Moving a branch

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

The hashes of `F1` and `F2` changed (`e7336ef` → `de2bf1f`): they are different commits with the same content. The old ones are still there:

```console
$ git reflog -3
7db17ca HEAD@{0}: rebase (finish): returning to refs/heads/feature
7db17ca HEAD@{1}: rebase (pick): F2
de2bf1f HEAD@{2}: rebase (pick): F1
```

After the rebase `main` can be advanced with a plain fast-forward:

```console
$ git switch main
$ git merge --ff-only feature       # now a plain fast-forward
Updating 4b68bed..7db17ca
Fast-forward
$ git log --oneline
7db17ca F2
de2bf1f F1
4b68bed M1
163d7c2 Base
```

## Conflicts

Rebase applies commits one by one and stops where it cannot:

```console
$ git rebase main
hint: "git add/rm <conflicted_files>", then run "git rebase --continue".
hint: You can instead skip this commit: run "git rebase --skip".
hint: To abort and get back to the state before "git rebase", run "git rebase --abort".
Could not apply 61ef57d... # T1
$ git status -sb | head -2
## HEAD (no branch)
AA c.txt
$ echo merged > c.txt && git add c.txt
$ git rebase --continue
Successfully rebased and updated refs/heads/topic.
```

- In the conflicted state you are "off the branch" (`HEAD (no branch)`).
- Resolve the conflict, `git add`, then `git rebase --continue`.
- `git rebase --skip` drops the current commit; `--abort` restores everything.

## Aborting

```console
$ git rebase main
Could not apply cb0a825... # T2
$ git rebase --abort                # back to the state before the rebase
$ git status -sb | head -1
## t2
```

`--abort` is safe at any moment before completion: the branch returns to exactly its previous state.

## The golden rule

**Do not rebase commits that others already have.** Their copies stay with the old hashes at your colleagues', and the history diverges. Your own commits that are not yet pushed can be rewritten freely.

## Beginner mistakes

- ❌ `git rebase` on the shared `main` → ✅ rebase only your own working branch.
- ❌ Panic at a conflict → ✅ `git rebase --abort` and sort it out calmly.
- ❌ Resolving a conflict and forgetting `git add` → ✅ `git rebase --continue` will tell you what is left.
- ❌ Expecting `--ours` and `--theirs` to mean what they do in a merge → ✅ in a rebase the sides are **swapped** (more in the expert level).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Rebasing](https://git-scm.com/book/en/v2/Git-Branching-Rebasing)
- [git-rebase](https://git-scm.com/docs/git-rebase)
