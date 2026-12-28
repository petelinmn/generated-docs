---
title: "Practicum: team workflow"
lang: en
track: git
kind: module
doc: practice
slug: 08-workflows
part: 2
tags: [git, workflow, trunk-based, release-branch, cherry-pick, squash-merge, pull-request]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: team workflow

🌐 [Русский](practice.ru.md) · **English**

A branch per task, three ways to bring it into `main`, cleaning up after review, a release branch, carrying a fix over and tags. Ann and Bob are two clones of one bare repository. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-08 && cd /tmp/git-practice-08   # a new, empty folder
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

## Part 1. A branch per task

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null && cd ann
echo base > app.txt && git add . && git commit -qm "Base" && git push -q origin main
cd .. && git clone -q server.git bob && cd ann
git switch -qc feature/login
echo login > login.txt && git add . && git commit -qm "Add login form"
git push -q -u origin feature/login          # in a real project a pull request follows
git branch -vv
```

```text
* feature/login 441a32d [origin/feature/login] Add login form
  main          77d6872 [origin/main] Base
```

## Part 2. The review is done: merge and clean up

```bash
cd ../bob && git fetch -q
git merge -q --no-ff origin/feature/login -m "Merge feature/login"
git push -q origin main
git push -q origin --delete feature/login
cd ../ann
git fetch -q; git branch -r                  # the stale record is still here
git fetch -q --prune; git branch -r
git switch -q main && git pull -q --ff-only
git branch --merged
git branch -d feature/login
git log --oneline --graph
```

```text
  origin/HEAD -> origin/main
  origin/feature/login
  origin/main
  origin/HEAD -> origin/main
  origin/main
  feature/login
* main
Deleted branch feature/login (was 441a32d).
*   d3c809c Merge feature/login
|\
| * 441a32d Add login form
|/
* 77d6872 Base
```

## Part 3. A squash merge

```bash
git switch -qc topic && echo 1 > t1 && git add . && git commit -qm "T1" && echo 2 > t2 && git add . && git commit -qm "T2"
git switch -q main
git merge -q --squash topic
git commit -qm "Add topic (squashed)"
git branch --merged                          # topic is not listed: its commits are not in main
git branch -d topic 2>&1 | head -1
git branch -D topic
git log --oneline -2
```

```text
Squash commit -- not updating HEAD
* main
error: the branch 'topic' is not fully merged
Deleted branch topic (was 1f0cf9c).
ce31207 Add topic (squashed)
d3c809c Merge feature/login
```

## Part 4. A release branch and carrying a fix over

```bash
git switch -qc release/1.0
git tag -a v1.0.0 -m "Release 1.0.0"
git switch -q main && echo next > next.txt && git add . && git commit -qm "Next feature"
echo fix > fix.txt && git add . && git commit -qm "Fix a crash"     # fixed in main first
git switch -q release/1.0
git cherry-pick -x main >/dev/null           # -x records where the commit came from
git log -1 --format=%B
git tag -a v1.0.1 -m "Release 1.0.1"
ls
```

```text
Fix a crash

(cherry picked from commit 89866cf20aa1e304e701836b3959db0eaac00b4e)

app.txt
fix.txt
login.txt
t1
t2
```

## Part 5. Tags and release notes

```bash
git tag -n
git describe --tags
git log --oneline v1.0.0..v1.0.1             # what goes into the release notes
git push -q origin release/1.0 --follow-tags
git ls-remote --tags origin | awk '{print $2}'
git switch -q main
```

```text
v1.0.0          Release 1.0.0
v1.0.1          Release 1.0.1
v1.0.1
1fd036f Fix a crash
refs/tags/v1.0.0
refs/tags/v1.0.0^{}
refs/tags/v1.0.1
refs/tags/v1.0.1^{}
```

## Part 6. A patch by email

```bash
git format-patch -q -1 main -o ../patches && ls ../patches
cd ../bob && git pull -q --ff-only 2>/dev/null; git switch -qc from-mail
git am -q ../patches/*.patch 2>&1 | head -2
git log --oneline -1
```

```text
0001-Fix-a-crash.patch
74bdf8a Fix a crash
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-08
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
