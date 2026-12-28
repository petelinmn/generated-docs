---
title: "Stash and worktrees: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Stash and worktrees: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## The index on return

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

Without `--index` everything comes back as unstaged edits. `--index` may also conflict if the index has changed.

## New and ignored files

```console
$ git stash -u -q                   # untracked files too
$ git status -s --ignored           # ignored files stay
!! debug.log
$ git stash pop -q
$ git stash -a -q                   # untracked and ignored
$ git status -s --ignored
$ ls -A | tr "\n" " "
.git .gitignore a.txt b.txt
```

`-u` (`--include-untracked`) hides new files, `-a` (`--all`) also hides ignored ones. Without `-a` ignored files (`debug.log`) stay in place.

## Selective stash

```console
$ git stash push -m "wip: login" -- a.txt
Saved working directory and index state On main: wip: login
$ git stash list
stash@{0}: On main: wip: login
$ git status -s                     # only a.txt went away
M  b.txt
?? new.txt
```

`git stash push -- path` hides only the named files, the rest stay. `-p` picks hunks interactively, `--staged` (since Git 2.35) hides only the index.

```console
$ git stash --keep-index -q         # stash everything but leave the index in place
$ git status -s
M  b.txt
?? new.txt
```

`--keep-index` hides everything but leaves the index in place, which is handy for checking that what you are about to commit builds without the rest.

## A conflict on pop

```console
$ git stash pop
Auto-merging a.txt
CONFLICT (content): Merge conflict in a.txt
On branch main
...
The stash entry is kept in case you need it again.
$ git stash list                    # still there
stash@{0}: WIP on main: ef4e69b Base
$ git status -s
UU a.txt
M  b.txt
?? new.txt
```

On a conflict the entry is **not removed**: resolve the conflict, `git add`, and then `git stash drop` by hand.

## Turning a stash into a branch

```console
$ git stash branch rescue           # new branch from the commit the stash was made on
Switched to a new branch 'rescue'
...
Dropped refs/stash@{0} (8394c5d055ba17a98fe1bc17ee0fae81e7f8698a)
$ git status -sb
## rescue
 M a.txt
M  b.txt
?? new.txt
```

`git stash branch name` creates a branch from the commit the stash was made on, applies the entry and removes it. There will be no conflicts because the base is the same.

## Recovering a dropped entry

```console
$ git stash -q -m precious
$ git stash drop -q                 # oops
$ git fsck --no-reflogs --unreachable | grep commit | cut -c1-30
unreachable commit df4be65182a
unreachable commit d0c6fe2dab0
$ git log -1 --format=%s df4be65182ac04304dd5ec08e148afc2ad1a85a6
On main: precious
$ git stash store -m recovered df4be65182ac04304dd5ec08e148afc2ad1a85a6
$ git stash list
stash@{0}: recovered
```

A stash entry is an ordinary commit; after `drop` it is unreachable, but until garbage collection (`git gc`) `git fsck --unreachable` finds it and `git stash store` puts it back on the stack.

## Managing worktrees

```console
$ git worktree add ../again main
Preparing worktree (checking out 'main')
fatal: 'main' is already used by worktree at 'r'
$ git switch hotfix                  # from the main worktree
fatal: 'hotfix' is already used by worktree at 'hotfix'
```

A branch can be checked out in only one worktree, otherwise two directories would write to one pointer. To look at an old revision: `git worktree add --detach ../tmp <revision>`.

```console
$ git worktree add -q ../gone -b gone
$ rm -rf ../gone                     # deleted by hand
$ git worktree list
r    051c47e [main]
gone 051c47e [gone] prunable
$ git worktree prune -v
Removing worktrees/gone: gitdir file points to non-existent location
```

A directory deleted by hand stays registered with the status `prunable`; `git worktree prune` cleans the records (`git gc` does it too after a retention period).

```console
$ git worktree lock ../lk --reason "on a usb drive"
$ git worktree remove ../lk
fatal: cannot remove a locked working tree, lock reason: on a usb drive
use 'remove -f -f' to override or unlock first
$ git worktree unlock ../lk
$ git worktree move ../lk ../lk2
$ git worktree list
r   051c47e [main]
lk2 051c47e [lk]
```

`lock` protects a worktree (for example on a removable drive) from `remove` and `prune`; `move` relocates a directory and fixes the links.

## Best practices

- Give a stash a meaningful message; do not hoard entries for weeks.
- For long work use a branch and a commit (`git commit -m "wip"`), then rewrite with `rebase -i`.
- Use `worktree` to review someone's branch and run tests while the main tree is busy.
- Afterwards: `git worktree remove`, then `git branch -d`.

## Related materials

- [Expert](expert.en.md)
- [06 · Rebase](../06-rebase/advanced.en.md)

## Sources

- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
