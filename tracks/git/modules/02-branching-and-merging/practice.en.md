---
title: "Practicum: branching and merging"
lang: en
track: git
kind: module
doc: practice
slug: 02-branching-and-merging
part: 1
tags: [git, branching, merge, merge-conflict, fast-forward]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: branching and merging

🌐 [Русский](practice.ru.md) · **English**

A branch as a pointer, fast-forward and a merge commit, a conflict, squash and a detached HEAD. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-02 && cd /tmp/git-practice-02   # a new, empty folder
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

## Part 1. A branch and a fast-forward

```bash
git init -q shop && cd shop
echo 'tax=10' > app.cfg && git add . && git commit -qm "Initial config"
git switch -c feature
echo 'login' > login.txt; git add .; git commit -qm "Add login"
git switch main
ls                                     # login.txt is not here yet
git merge feature                      # main has not moved: the pointer just moves forward
ls
git branch -d feature
```

```text
Switched to a new branch 'feature'
Switched to branch 'main'
app.cfg
Updating 6a3f767..3b36ff1
Fast-forward
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
app.cfg
login.txt
Deleted branch feature (was 3b36ff1).
```

## Part 2. A conflict and a merge commit

```bash
git switch -qc feature
echo 'tax=12' > app.cfg && git commit -qam "Raise tax to 12"
git switch -q main
echo 'tax=15' > app.cfg && git commit -qam "Raise tax to 15"
git log --oneline --graph --all
git merge feature                      # both changed the same line
git status --short                     # UU = unmerged
cat app.cfg
```

```text
* 0a19dd3 Raise tax to 15
| * 209af62 Raise tax to 12
|/
* 3b36ff1 Add login
* 6a3f767 Initial config
Auto-merging app.cfg
CONFLICT (content): Merge conflict in app.cfg
Automatic merge failed; fix conflicts and then commit the result.
UU app.cfg
<<<<<<< HEAD
tax=15
=======
tax=12
>>>>>>> feature
```

A conflict is solved by editing the file: keep the wanted version without the markers.

```bash
echo 'tax=15' > app.cfg
git add app.cfg                        # marks the file as resolved
git commit -qm "Merge feature: keep tax 15"
git log --oneline --graph
git cat-file -p HEAD | grep -c '^parent'    # a merge commit has two parents
git branch -d feature
```

```text
*   4666c33 Merge feature: keep tax 15
|\
| * 209af62 Raise tax to 12
* | 0a19dd3 Raise tax to 15
|/
* 3b36ff1 Add login
* 6a3f767 Initial config
2
Deleted branch feature (was 209af62).
```

**Check:** the merge commit has two parents and the branch can be deleted without losing commits.

## Part 3. Aborting a merge

```bash
git switch -qc other && echo 'tax=1' > app.cfg && git commit -qam "Other tax"
git switch -q main && echo 'tax=2' > app.cfg && git commit -qam "Main tax"
git merge other >/dev/null
git merge --abort                      # back to the state before the merge
git status --short; cat app.cfg
```

```text
tax=2
```

## Part 4. Squash

```bash
git switch -qc report
echo a > report.txt && git add . && git commit -qm "Report: draft"
echo b >> report.txt && git commit -qam "Report: fix"
git switch -q main
git merge --squash report >/dev/null   # the changes arrive in the index, without a commit
git commit -qm "Add report"
git log --oneline -2
git branch -d report                   # refused: the commits of report are not in main
git branch -D report
```

```text
e59b9ff Add report
af4e929 Main tax
error: the branch 'report' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D report'
hint: Disable this message with "git config set advice.forceDeleteBranch false"
Deleted branch report (was 208ea39).
```

## Part 5. Detached HEAD

```bash
git switch -q --detach HEAD~1
git status | head -1
echo x > x.txt && git add . && git commit -qm "Lost unless a branch is created"
git switch -c rescue                   # a branch keeps the commit
git log --oneline -1
git switch -q main
```

```text
HEAD detached at af4e929
Switched to a new branch 'rescue'
c4cd54d Lost unless a branch is created
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-02
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
