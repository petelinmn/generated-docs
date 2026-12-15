---
title: "Recovery and bisect: basics"
lang: en
track: git
kind: module
doc: basics
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-15
---

# Recovery and bisect: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The examples were checked on Git 2.53 in an Ubuntu 26.04 container. Your hashes will differ.

## reflog: the movement journal

Every time `HEAD` or a branch changes position (commit, checkout, `reset`, `rebase`), Git records it in the **reflog**. The journal is local: it is not sent to the server.

```console
$ git branch -D feature
Deleted branch feature (was d0a9a8d).
$ git reflog | head -4
ac31c85 HEAD@{0}: checkout: moving from feature to main
d0a9a8d HEAD@{1}: commit: F2
6d2a086 HEAD@{2}: commit: F1
ac31c85 HEAD@{3}: checkout: moving from main to feature
$ git branch feature HEAD@{1}         # the tip is in the reflog
$ git log --oneline feature
d0a9a8d F2
6d2a086 F1
ac31c85 Base
```

`HEAD@{n}` is the position of `HEAD` n movements ago. After `branch -D` the commits stayed in the database: it is enough to create a branch at the right hash.

## Getting a commit back after reset --hard

```console
$ git reset --hard HEAD~2
HEAD is now at ac31c85 Base
$ git reflog -4
ac31c85 HEAD@{0}: reset: moving to HEAD~2
dda292b HEAD@{1}: commit: F3
6d2a086 HEAD@{2}: checkout: moving from main to feature
ac31c85 HEAD@{3}: checkout: moving from feature to main
$ git reset --hard HEAD@{1}
HEAD is now at dda292b F3
```

The entry `HEAD@{1}: commit: F3` is the state before the reset. `git reset --hard HEAD@{1}` returns the branch to it.

## One branch's journal

```console
$ git reflog show feature | head -3        # the journal of one branch
dda292b feature@{0}: reset: moving to HEAD@{1}
ac31c85 feature@{1}: reset: moving to HEAD~2
dda292b feature@{2}: commit: F3
$ git reflog --date=iso -1                 # with dates
dda292b HEAD@{2026-12-10 10:30:00 +0000}: reset: moving to HEAD@{1}
$ git log -g --format="%gd %gs" -2         # the reflog as a log
HEAD@{0} reset: moving to HEAD@{1}
HEAD@{1} reset: moving to HEAD~2
```

`git reflog show branch` shows only that branch's movements, `--date=iso` adds dates, `git log -g` prints it as a normal `log`.

## bisect: find the commit that broke the code

Version 5 of 8 worked, version 8 did not. Instead of testing one by one, `bisect` halves the interval:

```console
$ git log --oneline
212be0d Change 8
eecc010 Change 7
830a32d Change 6
2fd60dd Change 5
e6fb8b6 Change 4
08f6a0a Change 3
3269678 Change 2
47bf19b Change 1
ac31c85 Base
$ git bisect start
$ git bisect bad HEAD
$ git bisect good HEAD~7              # Change 1 still worked
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
$ git bisect good                     # after testing Change 4
Bisecting: 1 revision left to test after this (roughly 1 step)
[830a32db9c6058f0706bf9bfeccccc40b420e01d] Change 6
$ git bisect bad
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[2fd60ddf8d458ce122fb375a50b01106effdffa9] Change 5
$ git bisect log | grep -v "^#"
git bisect start
git bisect bad 212be0dfa12c02e35ce193df8e2a86cf3100044f
git bisect good 47bf19bfec79d30a0dc3d66dca877c21375abbc1
git bisect good e6fb8b667004152bc931043bcccf9028d770b952
git bisect bad 830a32db9c6058f0706bf9bfeccccc40b420e01d
$ git bisect reset                    # return to where you were
Switched to branch 'main'
```

Three checks instead of seven found the first bad version. `git bisect reset` returns you to the original branch.

The algorithm: a known "good" and a known "bad" commit define an interval; Git checks out the middle, you test and answer `good` or `bad`, and the interval halves.

## What cannot be recovered

- Uncommitted edits that were not staged, for example after `reset --hard` or `restore`.
- Commits whose retention period has expired and that `git gc` has already collected.
- Other people's repositories: your reflog will not show what a colleague did.

## Beginner mistakes

- ❌ Panicking after `reset --hard` → ✅ `git reflog` and `reset --hard HEAD@{1}`.
- ❌ Trying to recover with `git log` → ✅ `git log` shows only what is reachable, you need `reflog`.
- ❌ Forgetting `git bisect reset` → ✅ you stay detached in the middle of history.

## Related materials

- [Advanced](advanced.en.md)
- [04 · Undoing changes](../04-undoing-changes/basics.en.md)

## Sources

- [Pro Git: Maintenance and Data Recovery](https://git-scm.com/book/en/v2/Git-Internals-Maintenance-and-Data-Recovery)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
