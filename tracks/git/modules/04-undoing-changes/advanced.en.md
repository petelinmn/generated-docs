---
title: "Undoing changes: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Undoing changes: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## The safety net: reflog and ORIG_HEAD

`reset --hard` destroys edits but not commits: the branch simply stops pointing at them, and the `reflog` remembers where `HEAD` was.

```console
$ git reflog | head -4
c3b8f84 HEAD@{0}: reset: moving to HEAD~1
912b11d HEAD@{1}: commit: Three
c3b8f84 HEAD@{2}: reset: moving to HEAD~1
111e75a HEAD@{3}: commit: Three
$ git reset --hard HEAD@{1}         # undo the undo
HEAD is now at 912b11d Three
```

After a dangerous command (`reset`, `merge`, `rebase`) Git saves the previous position in `ORIG_HEAD`:

```console
$ git reset -q --hard HEAD~1
$ git rev-parse --short ORIG_HEAD   # where HEAD was before the reset
55043ff
$ git reset -q --hard ORIG_HEAD     # back
```

Reflog entries are kept for 90 days by default (reachable) and 30 days (unreachable). More on finding lost work in the recovery module.

## Undoing a merge

A merge commit has two parents, so `revert` must know which line to keep:

```console
$ git revert HEAD                   # HEAD is a merge commit
error: commit cadd74ef596d0d5ec0c8c6fb1bfa8cddf27f89ed is a merge but no -m option was given.
fatal: revert failed
$ git revert -m 1 HEAD              # keep the first parent's line (main)
[main 55043ff] Revert "Merge branch 'f'"
```

`-m 1` means "keep the first parent", that is the branch that was merged into.

### The re-merge trap

After a `revert` of a merge, Git considers the branch's changes already "accounted for" and will not bring them back:

```console
$ git revert -m 1 HEAD --no-edit
[main 2825f1c] Revert "Merge branch 'feature'"
$ git merge feature                 # bring the branch back
Already up to date.
$ ls
base.txt
m.txt
$ git revert HEAD --no-edit         # revert the revert instead
[main 68c6f15] Reapply "Merge branch 'feature'"
$ ls
base.txt
f.txt
m.txt
```

To bring the branch back, revert **the revert itself** (`git revert` on the revert commit), or replay the branch's commits.

## Undoing several commits

```console
$ git revert -n HEAD~2..HEAD        # -n: apply the changes, do not commit
$ git status -s
D  r2
D  r3
$ git commit -m "Revert R2 and R3"
$ git log --oneline | head -2
a3fe767 Revert R2 and R3
f5d371e R3
```

`-n` (`--no-commit`) collects the inverse changes in the index so you make one final commit. Without `-n`, every reverted commit gets its own revert commit.

## Conflicts during a revert

If a later commit changed the same lines, the revert conflicts like a merge:

```console
$ git revert HEAD~1 --no-edit       # a later commit touched the same line
Auto-merging w.txt
CONFLICT (content): Merge conflict in w.txt
error: could not revert b8031dd... W2
hint: After resolving the conflicts, mark them with
$ git status -sb | head -2
## main
UU w.txt
$ git revert --abort                # back to the state before the revert
```

Resolve the conflict, `git add`, then `git revert --continue`, or `--abort` (`--skip` skips the current commit in a range).

## What cannot be recovered

- Edits that were never in the index or a commit are destroyed for good by `restore` and `reset --hard`.
- Files removed by `git clean` go neither to a trash nor to history.
- If a file **was added to the index** (`git add`), its contents are in the repository and can be found:

```console
$ echo precious > a.txt; git add a.txt
$ git reset --hard
HEAD is now at b3fe701 One
$ cat a.txt
base
$ git fsck --lost-found
dangling blob fbbdf22a3483e250b1a1ffe75e0dab4e58d7af3c
$ git show fbbdf22
precious
```

## Best practices

- Before a risky command: `git status`, and if needed `git stash -u` or a temporary branch.
- Fix what is published with `revert`; rewrite only what is local.
- Record a note when a reverted merge is later brought back.
- `git clean -n` and `git clean -i` instead of a blind `-f`.

## Related materials

- [Expert](expert.en.md)
- [03 · Remote repositories](../03-remotes/advanced.en.md)

## Sources

- [git-revert](https://git-scm.com/docs/git-revert)
- [Revert a faulty merge (howto)](https://git-scm.com/docs/howto/revert-a-faulty-merge)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-fsck](https://git-scm.com/docs/git-fsck)
