---
title: "Practicum: stash and worktrees"
lang: en
track: git
kind: module
doc: practice
slug: 07-stash-and-worktrees
part: 2
tags: [git, stash, worktree, context-switching]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: stash and worktrees

🌐 [Русский](practice.ru.md) · **English**

Setting unfinished work aside, restoring the index, recovering a dropped stash entry and working on two branches at once. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-07 && cd /tmp/git-practice-07   # a new, empty folder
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

## Part 1. stash and the index

```bash
git init -q shop && cd shop
echo a > a.txt; echo b > b.txt; git add . && git commit -qm "Base"
echo a2 > a.txt; echo b2 > b.txt; git add b.txt; echo n > new.txt
git status -s
git stash
git status -s                       # tracked changes are gone, the untracked file stays
git stash list
git stash pop -q
git status -s                       # b.txt is no longer staged
git add b.txt && git stash -q && git stash pop -q --index
git status -s                       # --index restores the staging too
```

```text
 M a.txt
M  b.txt
?? new.txt
Saved working directory and index state WIP on main: 26df70a Base
?? new.txt
stash@{0}: WIP on main: 26df70a Base
 M a.txt
 M b.txt
?? new.txt
 M a.txt
M  b.txt
?? new.txt
```

## Part 2. Untracked files and a selective stash

```bash
git stash push -q -u -m "everything, including new.txt"
git status -s
git stash pop -q --index
git stash push -q -m "only a" -- a.txt
git status -s
git stash show -p stash@{0} | tail -3
git stash pop -q
```

```text
M  b.txt
?? new.txt
@@ -1 +1 @@
-b
+b2
```

## Part 3. A conflict on pop

```bash
git reset -q --hard && rm -f new.txt
echo stashed > a.txt && git stash -q
echo committed > a.txt && git commit -qam "Change a"
git stash pop
git status -s
git stash list                      # after a conflict the entry is NOT dropped
git restore --staged --worktree --source=HEAD a.txt
```

```text
Auto-merging a.txt
CONFLICT (content): Merge conflict in a.txt
On branch main
Unmerged paths:
  (use "git restore --staged <file>..." to unstage)
  (use "git add <file>..." to mark resolution)
	both modified:   a.txt

no changes added to commit (use "git add" and/or "git commit -a")
The stash entry is kept in case you need it again.
UU a.txt
stash@{0}: WIP on main: 26df70a Base
```

## Part 4. A branch from a stash

```bash
git stash branch from-stash         # a branch at the commit the stash was made on
git status -s
git commit -qam "Work from the stash" && git switch -q main
```

```text
Switched to a new branch 'from-stash'
On branch from-stash
Changes not staged for commit:
  (use "git add <file>..." to update what will be committed)
  (use "git restore <file>..." to discard changes in working directory)
	modified:   a.txt

no changes added to commit (use "git add" and/or "git commit -a")
Dropped refs/stash@{0} (663564ae5b9029aa8fc184b6c30bc65a2618e688)
 M a.txt
```

## Part 5. Recovering a dropped entry

```bash
echo lost > a.txt && git stash -q
git stash drop | sed 's/(.*)/(<hash>)/'
lost=$(git fsck --unreachable 2>/dev/null | awk '/commit/{print $3}' | while read c; do git log -1 --format='%ct %H %s' $c; done | grep 'WIP on' | sort -rn | head -1 | awk '{print $2}')
git stash apply -q "$lost" && cat a.txt
git restore a.txt
```

```text
Dropped refs/stash@{0} (<hash>)
lost
```

## Part 6. Worktrees: two branches at once

```bash
git worktree add ../hotfix -b hotfix
git worktree list | awk '{print $1, $3}'
cat ../hotfix/.git                   # a file, not a folder
git switch hotfix 2>&1 | head -1     # a branch can be checked out in one place only
echo fix > ../hotfix/fix.txt && git -C ../hotfix add . && git -C ../hotfix commit -qm "Hotfix"
git worktree remove ../hotfix
git merge -q --ff-only hotfix && git branch -d hotfix
git log --oneline -2
```

```text
Preparing worktree (new branch 'hotfix')
HEAD is now at c64405f Change a
/tmp/git-practice-07/shop [main]
/tmp/git-practice-07/hotfix [hotfix]
gitdir: /tmp/git-practice-07/shop/.git/worktrees/hotfix
fatal: 'hotfix' is already used by worktree at '/tmp/git-practice-07/hotfix'
Deleted branch hotfix (was e918c0b).
e918c0b Hotfix
c64405f Change a
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-07
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
