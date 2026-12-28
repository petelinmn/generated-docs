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
updated: 2026-12-28
---

# Rebase: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

A merge from [module 02](../02-branching-and-merging/basics.en.md) keeps history as it is and merge commits appear in it. Sometimes a linear history is needed in which a branch looks as if it grew from the current `main`. `rebase` serves this purpose. By the end of the module the reader can:

- move a branch onto a new base and explain why hashes change;
- resolve conflicts during `rebase`, continue, skip and abort;
- fold fixes into the right commits (`--fixup`, `--autosquash`);
- follow the "golden rule": do not rewrite what is published.

## The model: replanting commits

**Rebase** (changing the base) takes the commits of your branch, sets them aside and **applies them again** one by one on top of another point. An analogy: replanting a plant. A commit is a snapshot plus a link to its parent; a new parent means a different hash so after `rebase` the commits have **new hashes** although the changes are the same. The old commits do not vanish at once: they stay in `git reflog`. **Interactive mode** (`-i`) additionally lets you reorder, combine (`squash`/`fixup`), reword or drop commits.

```mermaid
flowchart LR
  subgraph before["before"]
    B1((Base)) --> M1((M1))
    B1 --> F1((F1)) --> F2((F2))
  end
  subgraph after["after rebase main"]
    B2((Base)) --> M2((M1)) --> F1b(("F1'")) --> F2b(("F2'"))
  end
```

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

## A scenario: tidy a branch before merging

A working branch has collected a typo fix as a separate commit and a `wip` commit; meanwhile `main` moved ahead. Before review the branch is moved onto the fresh `main` and the fix is folded into the commit it belongs to. `git commit --fixup` marks such a commit and `rebase -i --autosquash` places it next to its target itself. The editor of the action list is replaced in the example (`GIT_SEQUENCE_EDITOR=true`: accept the proposed order without edits).

```bash
git init -q shop && cd shop
echo base > app.txt && git add . && git commit -qm "Base"
git switch -qc feature
echo cart > cart.txt && git add . && git commit -qm "Add cart"
echo coupon > coupon.txt && git add . && git commit -qm "Add coupon"
echo "typo in the cart" >> cart.txt && git add . && git commit -q --fixup HEAD~1
echo wip > wip.txt && git add . && git commit -qm "wip"
git log --oneline
echo "--- main moved on in the meantime"
git switch -q main && echo news > news.txt && git add . && git commit -qm "News page" && git switch -q feature
echo "--- clean up and replant: --autosquash folds the fixup into its target"
GIT_SEQUENCE_EDITOR=true git rebase -q -i --autosquash main
git log --oneline --graph --all
git show --stat --format=%s HEAD~2 | head -4
echo "--- main can now fast-forward"
git switch -q main && git merge --ff-only feature | tail -2
```

```text
906246f wip
a9349b5 fixup! Add cart
23915ed Add coupon
0c6482b Add cart
5d143af Base
--- main moved on in the meantime
--- clean up and replant: --autosquash folds the fixup into its target
* f4fec49 wip
* 2edad8b Add coupon
* 978bf99 Add cart
* fb9dd07 News page
* 5d143af Base
Add cart

 cart.txt | 2 ++
 1 file changed, 2 insertions(+)
--- main can now fast-forward
 create mode 100644 coupon.txt
 create mode 100644 wip.txt
```

### Walkthrough

- Before the rebase there are four commits: `Add cart`, `Add coupon`, `fixup! Add cart` and `wip`. The prefix `fixup!` in the message is the label for `--autosquash`.
- After `rebase -i --autosquash main` three commits remain on top of `News page`: the fix dissolved into `Add cart` (the commit `Add cart` now includes `cart.txt` with the corrected line) and the graph is linear.
- The hashes of all moved commits changed: they are new commits with the same changes. So if the branch is already published `--force-with-lease` is needed ([module 03](../03-remotes/basics.en.md)) and the golden rule applies: only what nobody else uses may be rebased.
- The `wip` commit stayed: it can be dropped or combined with the commands `drop` and `squash` in the interactive list.
- Finally `merge --ff-only` advances `main` by a plain pointer move without a merge commit.

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| update your branch on a fresh `main` without a merge commit | `git rebase main` | merge (if exact history matters) |
| remove extra and temporary commits before review | `rebase -i` (`fixup`, `squash`, `drop`) | leaving `wip` in history |
| colleagues already took the branch | merge | rebase (hashes will diverge) |
| the shared branch `main` | merge or fast-forward | rebase |
| a mistake during rebase | `git rebase --abort` | finishing "somehow" |

Comparison with analogues: The main alternative is merge ([module 02](../02-branching-and-merging/basics.en.md)): it honestly shows how the work developed but clutters history with merge commits; `rebase` gives a linear history but rewrites commits. Many teams choose one rule: `rebase` for your own branch before publication, merge for shared ones. More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why do the commits of the branch have different hashes after `git rebase main`?
2. What to do in the middle of `rebase` at a conflict and how to cancel everything?
3. Why must a shared branch that colleagues already refer to not be rebased?

<details>
<summary>Answers</summary>

1. A commit hash depends on its content and its parent; the moved commits have another parent so they are new commits with the same changes.
2. Fix the file, `git add`, then `git rebase --continue`; `git rebase --skip` skips the commit and `git rebase --abort` returns the state to before the start.
3. Colleagues keep the old commits with the old hashes and you have new ones: history diverges and manual integration is needed.

</details>

## Beginner mistakes

- ❌ `git rebase` on the shared `main` → ✅ rebase only your own working branch.
- ❌ Panic at a conflict → ✅ `git rebase --abort` and sort it out calmly.
- ❌ Resolving a conflict and forgetting `git add` → ✅ `git rebase --continue` will tell you what is left.
- ❌ Expecting `--ours` and `--theirs` to mean what they do in a merge → ✅ in a rebase the sides are **swapped** (more in the expert level).

## Summary

- `rebase` applies the branch commits again on a new base; hashes change.
- A conflict is solved one commit at a time: edit, `git add`, `git rebase --continue`; `--abort` returns everything.
- `commit --fixup` and `rebase -i --autosquash` fold fixes into the right commits.
- The golden rule: do not rewrite commits that others already have.
- After `rebase` the main branch is advanced with `merge --ff-only`.

**Next:** how to set work aside temporarily and keep several branches at once — `stash` and `worktree` — in [module 07](../07-stash-and-worktrees/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [02 · Branching and merging](../02-branching-and-merging/basics.en.md)

## Sources

- [Pro Git: Rebasing](https://git-scm.com/book/en/v2/Git-Branching-Rebasing)
- [git-rebase](https://git-scm.com/docs/git-rebase)
