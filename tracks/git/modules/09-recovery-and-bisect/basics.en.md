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
updated: 2026-12-28
---

# Recovery and bisect: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

## What this module is about

Mistakes happen not only in code but in Git itself: a wiped branch, a bad `reset --hard`, "something broke and when is unknown". From [module 04](../04-undoing-changes/basics.en.md) it is known that `reset --hard` is destructive. This module shows how to recover what was lost and how to find the culprit quickly. By the end of the module the reader can:

- read `git reflog` and bring back branches and commits after `reset --hard` and `branch -D`;
- understand what cannot be recovered;
- find the breaking commit by binary search by hand and with a script (`bisect run`).

## The model: a movement journal and binary search

**Reflog** is a personal journal: each time `HEAD` or a branch changes position (a commit, a switch, `reset`, `rebase`) Git writes a line. The journal is local and kept for a limited time (by default 90 days for reachable and 30 for unreachable entries). Commits that no branch points to stay in the database until garbage collection removes them so they can be brought back by the hash from the reflog. **Bisect** is a binary search through history: a good commit and a bad commit are known, Git takes the middle, you (or a script) say how it is there and the interval halves. For n commits about log₂(n) checks are needed.

```mermaid
flowchart LR
  A["bad: reset --hard / branch -D"] --> R["git reflog: HEAD@{n}"]
  R --> B["git branch name hash / reset --hard HEAD@{n}"]
  C["tests broke, cause unknown"] --> D["git bisect: good + bad"]
  D --> E["middle commit: test → good / bad"]
  E --> D
```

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

## A scenario: find the breaking commit automatically

The discount in the project suddenly became zero. It is known that ten commits ago everything worked. Instead of checking by hand `bisect` halves the interval and a script performs the check: exit code `0` means a "good" commit and `1` a "bad" one. The check is a single line in `check.sh`.

```bash
git init -q shop && cd shop
printf '#!/bin/sh\n# exit 0 = the commit is good, 1 = bad\n[ "$(cat discount.txt)" = "10" ]\n' > check.sh
chmod +x check.sh
echo 10 > discount.txt && git add . && git commit -qm "Initial: discount 10"
for i in 1 2 3 4 5 6; do echo "note $i" > note$i.txt; git add .; git commit -qm "Change $i"; done
echo 0 > discount.txt && git commit -qam "Refactor pricing"
for i in 7 8; do echo "note $i" > note$i.txt; git add .; git commit -qm "Change $i"; done
git log --oneline | wc -l
echo "--- let bisect run the check on every step"
git bisect start HEAD HEAD~9 >/dev/null
git bisect run ./check.sh 2>&1 | grep -E "^running|is the first bad commit" | sed 's/^[0-9a-f]* is/<hash> is/'
git show -s --format='culprit: %s' refs/bisect/bad
git bisect reset 2>&1 | tail -1
echo "--- undo the culprit without touching the later commits"
git revert --no-edit HEAD~2 >/dev/null
cat discount.txt
git log --oneline | head -2
```

```text
10
--- let bisect run the check on every step
running './check.sh'
running './check.sh'
running './check.sh'
running './check.sh'
<hash> is the first bad commit
culprit: Refactor pricing
Switched to branch 'main'
--- undo the culprit without touching the later commits
10
10ab2ed Revert "Refactor pricing"
978cc82 Change 8
```

### Walkthrough

- `git bisect start HEAD HEAD~9` sets the bad end (`HEAD`) and the good one (`HEAD~9`). With ten commits four script runs were enough: each run halves the interval (a base-2 logarithm).
- `git bisect run ./check.sh` switches between commits itself, runs the check and decides from the exit code where to go; the result is the "first bad commit" ("Refactor pricing").
- `git bisect reset` returns the branch and the working tree to the original state: after the search the mode must be left.
- The found commit is undone through `git revert`: later commits stay (see [module 04](../04-undoing-changes/basics.en.md)). The exit code `125` in a script means "skip this commit" (for example it does not build).

## When to use what

| Task | Suits | Does not suit, better |
|---|---|---|
| bring back a branch after `branch -D` or `reset --hard` | `git reflog` + `git branch name hash` | searching `git log` (unreachable is not visible there) |
| find the commit that broke code among hundreds of commits | `git bisect` (better `bisect run`) | checking versions by hand |
| the breakage is visible only by a manual check | `bisect` with answers `good`/`bad` | guessing from `git log` |
| unsaved edits were lost | cannot be recovered; use IDE backups | `reflog` (it holds only commits) |
| find out what a colleague did | their repository or the server log | your `reflog` |

Comparison with analogues: SVN has no analogue of reflog: a revision deleted on the server is lost. In Git the safety net is local and works without a network but is limited in time. `bisect` corresponds to debugging by halving from other environments; automation (`bisect run`) is especially convenient with tests ([testing tracks](../../../python/modules/12-testing-pytest/overview.en.md)). More in the [advanced theory](advanced.en.md).

## Try it yourself

1. Why does `git log` not show the commits after `branch -D` while `git reflog` does?
2. How many check runs does `bisect` need for about 1000 commits?
3. What does exit code `125` mean in a script for `git bisect run`?

<details>
<summary>Answers</summary>

1. `git log` walks only reachable commits starting from branches; the reflog keeps the history of pointer movements including commits that no branch points to.
2. About ten because 2¹⁰ = 1024: each run halves the interval.
3. "Skip": the commit cannot be checked (for example it does not build) and `bisect` excludes it from the search.

</details>

## Beginner mistakes

- ❌ Panicking after `reset --hard` → ✅ `git reflog` and `reset --hard HEAD@{1}`.
- ❌ Trying to recover with `git log` → ✅ `git log` shows only what is reachable, you need `reflog`.
- ❌ Forgetting `git bisect reset` → ✅ you stay detached in the middle of history.

## Summary

- `git reflog` is the journal of `HEAD` movements: branches are restored from it (`git branch name hash`) and the state after `reset --hard` (`HEAD@{1}`).
- The journal is local and its retention is limited; unsaved edits do not appear in it.
- `git bisect` halves the interval between a good and a bad commit: `git bisect start`, `good`, `bad`.
- `git bisect run script` automates the search: code `0` is good, `1`–`127` (except `125`) is bad and `125` means skip.
- After the search `git bisect reset` is a must.

**Next:** how to automate checks at every commit — hooks and attributes — in [module 10](../10-hooks-and-attributes/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [04 · Undoing changes](../04-undoing-changes/basics.en.md)

## Sources

- [Pro Git: Maintenance and Data Recovery](https://git-scm.com/book/en/v2/Git-Internals-Maintenance-and-Data-Recovery)
- [git-reflog](https://git-scm.com/docs/git-reflog)
- [git-bisect](https://git-scm.com/docs/git-bisect)
