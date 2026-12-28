---
title: "Practicum: recovery and bisect"
lang: en
track: git
kind: module
doc: practice
slug: 09-recovery-and-bisect
part: 2
tags: [git, reflog, recovery, bisect, fsck, regression, gc]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: recovery and bisect

🌐 [Русский](practice.ru.md) · **English**

Getting back a deleted branch and commits through the reflog and fsck, and finding the commit that broke the program by hand and automatically. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-09 && cd /tmp/git-practice-09   # a new, empty folder
export GIT_CONFIG_GLOBAL="$PWD/gitconfig" GIT_CONFIG_NOSYSTEM=1 GIT_PAGER=cat   # an isolated configuration
git config --global user.name "Ann Dev"
git config --global user.email ann@example.com
git config --global init.defaultBranch main
git config --global core.autocrlf false
git config --global advice.detachedHead false
```

```text
git version 2.50.1.windows.1
```

## Part 1. A deleted branch

```bash
git init -q shop && cd shop
echo base > base.txt && git add . && git commit -qm "Base"
git switch -qc feature
for i in 1 2; do echo $i > f$i; git add .; git commit -qm "F$i"; done
git switch -q main
git branch -D feature
git reflog | head -3
git branch feature 'HEAD@{1}'          # the tip of the branch is in the reflog
git log --oneline feature
```

```text
Deleted branch feature (was 07d6b2c).
9769c11 HEAD@{0}: checkout: moving from feature to main
07d6b2c HEAD@{1}: commit: F2
a22c962 HEAD@{2}: commit: F1
07d6b2c F2
a22c962 F1
9769c11 Base
```

## Part 2. After reset --hard

```bash
git switch -q feature
echo 3 > f3 && git add . && git commit -qm "F3"
git reset --hard HEAD~2
git reflog -2
git reset --hard 'HEAD@{1}'
git reflog show feature | head -3      # the journal of one branch
```

```text
HEAD is now at a22c962 F1
a22c962 HEAD@{0}: reset: moving to HEAD~2
a466fdd HEAD@{1}: commit: F3
HEAD is now at a466fdd F3
a466fdd feature@{0}: reset: moving to HEAD@{1}
a22c962 feature@{1}: reset: moving to HEAD~2
a466fdd feature@{2}: commit: F3
```

## Part 3. Without the reflog: fsck

```bash
git switch -q main && git branch -D feature
git reflog expire --expire=now --all   # DANGEROUS: only here, in a throwaway repository
git fsck --lost-found 2>/dev/null | grep commit
git log --oneline $(git fsck 2>/dev/null | awk '/dangling commit/{print $3}')
git branch rescued $(git fsck 2>/dev/null | awk '/dangling commit/{print $3}')
git log --oneline -1 rescued
```

```text
Deleted branch feature (was a466fdd).
dangling commit a466fdd753099d94e6df85db8684c6f0ec40f24c
a466fdd F3
07d6b2c F2
a22c962 F1
9769c11 Base
a466fdd F3
```

## Part 4. bisect by hand

```bash
cd .. && git init -q calc && cd calc
printf '#!/bin/sh\n# exit 0 = good, 1 = bad\n[ "$(cat discount.txt)" = "10" ]\n' > check.sh && chmod +x check.sh
echo 10 > discount.txt && git add . && git commit -qm "Initial: discount 10"
for i in 1 2 3 4 5 6; do echo $i > note$i; git add .; git commit -qm "Change $i"; done
echo 0 > discount.txt && git commit -qam "Refactor pricing"
for i in 7 8; do echo $i > note$i; git add .; git commit -qm "Change $i"; done
git bisect start
git bisect bad HEAD
git bisect good HEAD~9
./check.sh; echo "exit $?"             # test the commit Git has checked out
git bisect good                        # report the result, Git checks out the next candidate
git bisect reset
```

```text
status: waiting for both good and bad commits
status: waiting for good commit(s), bad commit known
Bisecting: 4 revisions left to test after this (roughly 2 steps)
[2db283d3e2d5e7a8124938876ea3261f55544b33] Change 4
exit 0
Bisecting: 2 revisions left to test after this (roughly 1 step)
[61add50225a179909f01a7b81cd571cf0cd1d5eb] Change 6
Previous HEAD position was 61add50 Change 6
Switched to branch 'main'
```

## Part 5. bisect run

```bash
git bisect start HEAD HEAD~9 >/dev/null
git bisect run ./check.sh 2>&1 | grep -E '^running|is the first bad commit' | sed -E 's/^[0-9a-f]{40}/<hash>/'
git show -s --format='culprit: %s' refs/bisect/bad
git bisect reset 2>&1 | tail -1
git revert --no-edit HEAD~2 >/dev/null # undo the culprit, keep the later commits
cat discount.txt
git log --oneline -2
```

```text
running './check.sh'
running './check.sh'
running './check.sh'
running './check.sh'
<hash> is the first bad commit
culprit: Refactor pricing
Switched to branch 'main'
10
f560426 Revert "Refactor pricing"
e7d86f6 Change 8
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-09
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
