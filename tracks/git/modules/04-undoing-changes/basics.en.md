---
title: "Undoing changes: basics"
lang: en
track: git
kind: module
doc: basics
slug: 04-undoing-changes
part: 1
tags: [git, restore, reset, revert, clean, undo, reflog]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Undoing changes: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Hashes in the output will differ for you.

## Where a change lives

An edit can be in three places: the working tree, the index, the history. The command depends on where you are returning from and to.

```mermaid
flowchart LR
    W[Working tree] -- git add --> I[Index]
    I -- git commit --> H[Commit HEAD]
    I -- "restore --staged" --> W
    H -- "restore" --> W
    H -- "reset --soft" --> I
```

## restore: bring a file back

```console
$ git status -s
M  a.txt
 M b.txt
$ git restore --staged a.txt        # unstage: the file stays modified
$ git status -s
 M a.txt
 M b.txt
$ git restore a.txt                 # discard the edit: back to the index version
$ git status -s
 M b.txt
$ git restore --source=HEAD~1 a.txt # take the file from an older commit
$ cat a.txt
a
$ git status -s
 M a.txt
 M b.txt
```

- `git restore file` takes the contents from the index and **overwrites** the edit in the working tree.
- `git restore --staged file` removes the file from the index; the edit stays in the working tree.
- `--source=commit` takes the contents from any commit or branch.

These are new commands in place of the overloaded `checkout -- file` and `reset file`; the old ones still work, but `restore` is clearer.

## reset: move the branch

```console
$ git log --oneline
570d4b4 Three
c3b8f84 Two
57fe232 One
$ git reset --soft HEAD~1           # only the branch moves
$ git status -s
M  a.txt
 M b.txt
$ git reset HEAD~1                  # mixed (default): the branch and the index move
$ git status -s
 M a.txt
 M b.txt
$ git reset --hard HEAD~1           # everything moves; edits are gone
HEAD is now at c3b8f84 Two
```

| Mode | Branch | Index | Working tree |
|---|---|---|---|
| `--soft` | moves | unchanged | unchanged |
| `--mixed` (default) | moves | reset | unchanged |
| `--hard` | moves | reset | reset |

`--hard` is the only mode that destroys uncommitted edits.

## revert: undo without erasing history

```console
$ git revert HEAD --no-edit
[main eeab6d9] Revert "Three"
 Date: Mon Dec 14 10:05:00 2026 +0000
 1 file changed, 1 deletion(-)
$ git log --oneline
eeab6d9 Revert "Three"
912b11d Three
c3b8f84 Two
57fe232 One
```

`revert` creates a new commit with the opposite change. The old commit stays in history, so the command is safe for branches other people use.

## clean: remove untracked files

```console
$ git clean -n                      # dry run: only untracked files
Would remove junk.txt
$ git clean -nd                     # directories too
Would remove junk.txt
Would remove tmpdir/
$ git clean -ndx                    # ignored files too
Would remove junk.txt
Would remove tmpdir/
Would remove x.log
$ git clean -fd                     # do it: x.log is ignored and survives
Removing junk.txt
Removing tmpdir/
```

By default `clean` refuses to run without `-f`, so look at `-n` first. Ignored files are removed only with `-x`.

## What to choose

| You need | Command |
|---|---|
| Bring back one file | `restore` |
| Drop the last local commit, keep the edits | `reset --soft HEAD~1` |
| Drop the last local commit and the edits | `reset --hard HEAD~1` |
| Undo a published commit | `revert` |

## Beginner mistakes

- ❌ `git reset --hard` "to fix everything" → ✅ run `git status` and `git stash` first: `--hard` destroys edits with no way back.
- ❌ `reset` on a branch colleagues already pulled → ✅ use `revert`.
- ❌ `git clean -fd` without `-n` → ✅ look at what will be removed first.

## Related materials

- [Advanced](advanced.en.md)
- [01 · Git basics](../01-basics/basics.en.md)

## Sources

- [Pro Git: Undoing Things](https://git-scm.com/book/en/v2/Git-Basics-Undoing-Things)
- [git-restore](https://git-scm.com/docs/git-restore)
- [git-reset](https://git-scm.com/docs/git-reset)
- [git-revert](https://git-scm.com/docs/git-revert)
- [git-clean](https://git-scm.com/docs/git-clean)
