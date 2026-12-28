---
title: "Recovery and bisect: advanced"
lang: en
track: git
kind: module
doc: advanced
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Recovery and bisect: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## Automatic bisect

When "good/bad" can be checked by a command, `bisect run` does it all:

```console
$ cat test.sh
#!/bin/sh
! [ -f bug ]
$ git bisect start HEAD HEAD~7
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
$ git bisect run ./test.sh
running './test.sh'
Bisecting: 1 revision left to test after this (roughly 1 step)
[830a32db9c6058f0706bf9bfeccccc40b420e01d] Change 6
running './test.sh'
Bisecting: 0 revisions left to test after this (roughly 0 steps)
[2fd60ddf8d458ce122fb375a50b01106effdffa9] Change 5
running './test.sh'
830a32db9c6058f0706bf9bfeccccc40b420e01d is the first bad commit
commit 830a32db9c6058f0706bf9bfeccccc40b420e01d
Author: Ann <ann@example.com>
Date:   Thu Dec 10 11:40:00 2026 +0000

    Change 6

 bug | 1 +
 ver | 2 +-
 2 files changed, 2 insertions(+), 1 deletion(-)
 create mode 100644 bug
bisect found first bad commit
```

The script's exit code: `0` means the commit is good, `1…127` except `125` means bad, `125` means skip (does not build), above `127` aborts the bisect. The script must live **outside** the tracked files or be on `PATH`, otherwise it vanishes when commits are checked out.

### Your own terms

```console
$ git bisect start --term-old=fast --term-new=slow
$ git bisect slow HEAD
$ git bisect fast HEAD~7
Bisecting: 3 revisions left to test after this (roughly 2 steps)
[e6fb8b667004152bc931043bcccf9028d770b952] Change 4
```

For questions like "when did it get slower", `old/new` terms (or your own) read better than `good/bad`.

### Abort, repeat, skip

- `git bisect skip`: the commit cannot be tested (does not build); Git picks a neighbor.
- `git bisect log > file` and `git bisect replay file`: save and repeat a session.
- `git bisect visualize` (`view`): show the remaining suspects.
- `git bisect start -- path`: consider only commits that change the path.

## Finding lost objects: fsck

```console
$ echo orphan > o && git add o && git reset --hard
HEAD is now at 212be0d Change 8
$ git fsck --lost-found | head -2     # the staged file survives as a dangling blob
dangling blob 029e05d8c5005f4eb93c355e7e704c7cebc8fe3f
dangling commit d0a9a8dbf90f01caa48ccaa4023c359678ce7912
```

`git fsck --lost-found` lists objects nobody refers to: a dangling blob is a file added to the index whose commit was never created; a dangling commit is a discarded commit. They also land in `.git/lost-found`. The contents: `git show <hash>`.

## Undoing a failed rebase

```console
$ # an interactive rebase where all lines were changed to "drop"
$ git log --oneline -3
2e2a4ce M
212be0d Change 8
eecc010 Change 7
$ git reflog -3
2e2a4ce HEAD@{0}: rebase (finish): returning to refs/heads/work
2e2a4ce HEAD@{1}: rebase (start): checkout main
64725a3 HEAD@{2}: checkout: moving from main to work
$ git reset --hard HEAD@{2}           # the entry just before "rebase (start)": 64725a3 is the old tip of work
```

In the reflog the entry just before `rebase (start)` is the position before the rebase. Usually it is easier to run `git reset --hard ORIG_HEAD` right after the operation.

## Other scenarios

| Lost | How to get it back |
|---|---|
| A deleted branch | `git branch name <hash from reflog>` |
| An amended commit | `git reflog`, the `commit (amend)` entry before the edit |
| A dropped stash | `git fsck --unreachable`, `git stash store` (module 07) |
| A file deleted in an old commit | `git log --diff-filter=D -- file`, then `git checkout <commit>^ -- file` |
| A merge in the wrong direction | `git reset --hard ORIG_HEAD` |

## Best practices

- Before a risky operation, a temporary branch: `git branch backup`.
- Test `bisect run` on a known bad and a known good commit before running it.
- For reproducibility keep the check in a separate script.
- Do not treat the reflog as a backup: retention is limited and the server does not keep it.

## Related materials

- [Expert](expert.en.md)
- [06 · Rebase](../06-rebase/advanced.en.md)

## Sources

- [git-bisect: bisect run, exit codes](https://git-scm.com/docs/git-bisect)
- [git-fsck](https://git-scm.com/docs/git-fsck)
- [Fully automated bisecting](https://git-scm.com/docs/git-bisect#_bisect_run)
