---
title: "Rebase: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 06-rebase
part: 2
tags: [git, rebase, interactive-rebase, autosquash, history-rewriting]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Rebase: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Interactive rebase

`git rebase -i main` opens an editor with a list of commits (oldest first) and commands:

```console
$ git rebase -i main                # the editor opens with this list
pick 2ae6a74 # Todo 1
pick 122d990 # Todo 2
pick eaac090 # Todo 3

# Commands:
# p, pick <commit> = use commit
# r, reword <commit> = use commit, but edit the commit message
# e, edit <commit> = use commit, but stop for amending
# s, squash <commit> = use commit, but meld into previous commit
# f, fixup [-C | -c] <commit> = like "squash" but keep only the previous
```

By replacing the word `pick` you change a commit's fate:

| Command | Action |
|---|---|
| `pick` | keep |
| `reword` | keep, change the message |
| `edit` | stop so you can change the content |
| `squash` | meld into the previous one, combining messages |
| `fixup` | meld into the previous one, discard the message |
| `drop` | delete |
| `exec` | run a command |

The order of lines is the order of commits: lines can be swapped.

```console
$ # the list after editing (squash 2 into 1, drop 3, reword 4):
pick 311712f # Work 1
squash caf139f # Work 2
drop 55fb16e # Work 3
reword 8994f65 # Work 4
$ git log --oneline
db6ccc2 Work 4, reworded
ded19b3 Work 1
163d7c2 Base
```

The first two commits merged into one, the third disappeared, the fourth has a new message.

## fixup and autosquash

Spotted a typo in a three-day-old commit? Make a commit with `git commit --fixup <hash>` (or `--squash`): it gets the subject `fixup! …`. Then:

```console
$ git log --oneline | head -3
b78b033 fixup! Add a1
546d40f Add a2
be2c653 Add a1
$ GIT_SEQUENCE_EDITOR=true git rebase -i --autosquash main
Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/ai.
$ git log --oneline | head -2
4587009 Add a2
6d86379 Add a1
$ cat a1                            # the fixup was folded into "Add a1"
1
1b
```

Git moved `fixup!` under the right commit and folded it in. To enable it for good: `git config --global rebase.autoSquash true`.

## --onto: moving a slice

```console
$ git log --oneline --graph base2..feat2    # feat2 grew out of dev, dev out of base2
* 9ab759e FEAT
* e1c4e46 D1
$ git rebase --onto main dev feat2          # take what is after dev and put it on main
Rebasing (1/1)Successfully rebased and updated refs/heads/feat2.
$ git log --oneline | head -2
7102225 FEAT
268b311 M3
```

`git rebase --onto NEW_BASE OLD_BASE BRANCH`: commits between the old base and the branch are moved onto the new one. This is how you pull a branch out of someone else's branch or move dependent work.

## Checking every commit: --exec

```console
$ git rebase main --exec 'test -f e3'    # a check after every commit
warning: execution failed: test -f e3
You can fix the problem, and then run

  git rebase --continue

$ git status -sb | head -1
## HEAD (no branch)
$ git rebase --abort
```

`--exec 'command'` runs the command after each commit and stops when it fails. It verifies that every commit in a series builds (`--exec 'make test'`).

## Editing: edit

The `edit` command stops the rebase at a commit: change files, `git add`, `git commit --amend` and `git rebase --continue`. This is how you split a commit in two or change an old one.

## A stack of dependent branches: --update-refs

```console
$ git log --oneline --graph     # s2 is stacked on s1, both on the old main
$ git rebase --update-refs main
Rebasing (1/3)Rebasing (2/3)Rebasing (3/3)Successfully rebased and updated refs/heads/s2.
Updated the following refs with --update-refs:
	refs/heads/s1
$ git log --oneline
136c49f S2
8f31f57 S1
628cba4 MM
e3acb82 Base
```

When `s2` grew out of `s1`, a plain rebase of `s2` would leave `s1` in the old place. With `--update-refs` Git moves the intermediate branches too.

## A dirty tree

```console
$ echo dirty >> x
$ git rebase main
error: cannot rebase: You have unstaged changes.
error: Please commit or stash them.
$ git -c rebase.autoStash=true rebase main
Applied autostash.
```

`rebase.autoStash=true` stashes the edits for the duration of the rebase and restores them.

## After rebasing a published branch

```console
$ git rebase main                   # ft was already pushed
Successfully rebased and updated refs/heads/ft.
$ git push
 ! [rejected]        ft -> ft (non-fast-forward)
error: failed to push some refs to '/tmp/tmp.3gSFwCamoc/srv.git'
hint: Updates were rejected because the tip of your current branch is behind
$ git push --force-with-lease
 + c6de840...2c3b0d9 ft -> ft (forced update)
```

A plain `push` is rejected: the history diverged. You need `--force-with-lease`, and only on **your** branch.

## Best practices

- Rebase is local hygiene before publishing, not a tool for shared branches.
- Before a complex rebase remember the position: `git branch backup`, or rely on the reflog.
- Small meaningful commits, `fixup` instead of editing "after the fact".
- If there are too many conflicts, `--abort` and `merge`.

## Related materials

- [Expert](expert.en.md)
- [03 · Remote repositories](../03-remotes/advanced.en.md)

## Sources

- [git-rebase: interactive mode](https://git-scm.com/docs/git-rebase#_interactive_mode)
- [git-rebase: --onto, --update-refs](https://git-scm.com/docs/git-rebase)
- [git-commit: --fixup](https://git-scm.com/docs/git-commit)
