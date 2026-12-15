---
title: "Stash and worktrees: expert"
lang: en
track: git
kind: module
doc: expert
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Stash and worktrees: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A stash is a commit of a special kind that the reference `refs/stash` points at; earlier entries live in its reflog (`stash@{1}` is the previous reflog entry). A stash commit has two or three parents:

```console
$ git stash -u -q
$ git rev-list --parents -n1 stash@{0} | wc -w     # the commit and three parents
4
$ git cat-file -p stash@{0} | head -4
tree <sha>
parent <sha>                        # HEAD when the stash was made
parent <sha>                        # the index
parent <sha>                        # untracked files
$ git show-ref stash
<sha> refs/stash
```

1. `HEAD` at the time of the stash;
2. a commit with the state of the index;
3. (with `-u`/`-a`) a commit with the untracked files.

The tree of the commit itself is the state of the working tree for tracked files. So `pop` performs a three-way merge: the base is the parent `HEAD`, "theirs" is the stash tree, "ours" is the current tree.

**The worktree.** A repository consists of a shared part (`.git`: objects, branches, tags, config) and per-worktree data: its own `HEAD`, index and the directory `.git/worktrees/<name>/`. The `.git` file in an additional worktree contains `gitdir: …/.git/worktrees/name`.

## Reference

### stash

| Command | Effect |
|---|---|
| `stash [push] [-m text] [-- paths]` | hide |
| `-u`, `--include-untracked` | and untracked files |
| `-a`, `--all` | and ignored files |
| `-k`, `--keep-index` | keep the index |
| `-p`, `--patch` | choose hunks |
| `-S`, `--staged` | only the index (Git 2.35+) |
| `stash list` | the stack (accepts `git log` options) |
| `stash show [-p] [--include-untracked]` | what is inside; `-p` for the full diff |
| `stash apply [--index] [<entry>]` | bring back, keep the entry |
| `stash pop [--index] [<entry>]` | bring back and remove |
| `stash drop [<entry>]` | remove an entry |
| `stash clear` | remove all |
| `stash branch name [<entry>]` | a branch from a stash |
| `stash create` / `stash store` | create a commit without an entry / put a commit on the stack |

### worktree

| Command | Effect |
|---|---|
| `worktree add [-b branch] path [<commit>]` | create a worktree |
| `--detach` | without a branch |
| `worktree list [--porcelain]` | list |
| `worktree remove [-f] path` | remove; `-f` with edits, `-f -f` for a locked one |
| `worktree move path new` | relocate |
| `worktree lock [--reason text] / unlock` | protect |
| `worktree prune [-v]` | drop records of vanished ones |
| `worktree repair` | repair links after a manual move |

### Settings

| Setting | Meaning |
|---|---|
| `stash.showPatch`, `stash.showStat` | what `stash show` prints by default |
| `gc.worktreePruneExpire` | retention for records of vanished worktrees |
| `worktree.guessRemote` | `worktree add` creates a branch from the same-named remote one |

## Gotchas

### pop loses the index

```console
$ git stash -q
$ git stash pop --index -q          # restore the index too
$ git status -s
 M a.txt
M  b.txt
?? new.txt
```

### A conflict keeps the entry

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

After a manual resolution you must remove the entry yourself, or the next `pop` brings the same edits back.

### Ignored files are not hidden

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

`stash -u` does not touch `debug.log`; if a build depends on an ignored file it stays between branches.

### One branch, one worktree

```console
$ git worktree add ../again main
Preparing worktree (checking out 'main')
fatal: 'main' is already used by worktree at 'r'
$ git switch hotfix                  # from the main worktree
fatal: 'hotfix' is already used by worktree at 'hotfix'
```

### The branch is not removed with the worktree

```console
$ git worktree remove ../hotfix
$ git worktree list
r 051c47e [main]
$ git branch -d hotfix               # the branch is not removed with the worktree
error: the branch 'hotfix' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D hotfix'
```

The branch outlived `worktree remove`, and `git branch -d` refuses to delete it if the commits are not merged.

### stash is not for long-term storage

Entries are not tied to a branch and are easy to lose in the list, and `drop` and `clear` are irreversible without `fsck`.

## Trade-offs and alternatives

| Approach | Plus | Minus |
|---|---|---|
| `stash` | quick, one command | an implicit queue, not for the long term |
| WIP commit + `reset HEAD~` | visible in `log`, lives on a branch | you must remember to rewrite it |
| `worktree` | parallel work, builds do not interfere | disk space, a branch in one worktree |
| A second `clone` | complete independence | duplicates objects |

## Interview questions

**1. What does `git stash` hide by default?**

<details><summary>Answer</summary>

Changes to tracked files: the working tree and the index. New and ignored files stay.

</details>

**2. How does `pop` differ from `apply`?**

<details><summary>Answer</summary>

`pop` removes the entry after a successful apply; `apply` keeps it on the stack.

</details>

**3. What happens if `pop` conflicts?**

<details><summary>Answer</summary>

The entry stays on the stack; you must resolve the conflict and remove the entry by hand (`git stash drop`).

</details>

**4. How do you stash just one file?**

<details><summary>Answer</summary>

`git stash push -- path`.

</details>

**5. How do you get back an entry removed by `drop`?**

<details><summary>Answer</summary>

Find it with `git fsck --unreachable` and put it back with `git stash store -m … <hash>`; before garbage collection runs.

</details>

**6. How is a stash entry built inside?**

<details><summary>Answer</summary>

A commit with 2–3 parents (HEAD, index, untracked files) that `refs/stash` points at; older entries are in the reflog.

</details>

**7. What is the difference between a `worktree` and a second `clone`?**

<details><summary>Answer</summary>

Worktrees share one object database and branches; a clone is a separate copy. A worktree saves space and sees new commits at once.

</details>

**8. Why can `git worktree add ../x main` fail?**

<details><summary>Answer</summary>

`main` is already checked out in another worktree; one branch can be held in only one.

</details>

**9. What do you do if a worktree directory was deleted by hand?**

<details><summary>Answer</summary>

`git worktree prune` (`list` will show `prunable`).

</details>

**10. How do you check that building from the index alone does not depend on the other edits?**

<details><summary>Answer</summary>

`git stash --keep-index`, build and test, then `git stash pop`.

</details>

**11. Gotcha: after `stash pop` the file is no longer in the index. Why?**

<details><summary>Answer</summary>

Without `--index` the index is not restored.

</details>

**12. What is `git stash branch` for?**

<details><summary>Answer</summary>

It creates a branch at the stash's commit and applies the entry without conflicts, handy if the base changed a lot in the meantime.

</details>

## Cheat sheet

```bash
git stash push -u -m "description"
git stash list
git stash pop --index
git stash push -- path
git stash branch new-branch
git worktree add ../fix -b fix
git worktree list
git worktree remove ../fix
```

## Related materials

- [Quiz](quiz.en.md)
- [04 · Undoing changes](../04-undoing-changes/expert.en.md)

## Sources

- [git-stash](https://git-scm.com/docs/git-stash)
- [git-worktree](https://git-scm.com/docs/git-worktree)
- [gitrepository-layout: worktrees](https://git-scm.com/docs/gitrepository-layout)
