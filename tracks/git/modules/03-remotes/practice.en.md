---
title: "Practicum: remote repositories"
lang: en
track: git
kind: module
doc: practice
slug: 03-remotes
part: 1
tags: [git, remote, push, pull, fetch, tracking-branch]
versions: "Git 2.53"
status: draft
updated: 2026-12-28
---

# Practicum: remote repositories

🌐 [Русский](practice.ru.md) · **English**

Clone, push and fetch, diverged branches, pull with rebase, force push and tags. A bare repository in a neighbouring folder plays the server. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Git settings come from a temporary file, so your global configuration is not touched. The variables last until the terminal is closed.

```bash
git --version
mkdir /tmp/git-practice-03 && cd /tmp/git-practice-03   # a new, empty folder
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

## Part 1. The server and a clone

```bash
git init -q --bare server.git
git clone -q server.git ann 2>/dev/null && cd ann
echo one > a.txt && git add . && git commit -qm "One"
git push -q                                   # an empty repository: the branch is created
git remote -v
git branch -vv
cd ..
```

```text
origin	/tmp/git-practice-03/server.git (fetch)
origin	/tmp/git-practice-03/server.git (push)
* main 3269313 [origin/main] One
```

## Part 2. Divergence: the push is rejected

```bash
git clone -q server.git bob && cd bob
echo bob > b.txt && git add . && git commit -qm "Bob's change" && git push -q
cd ../ann
echo ann > c.txt && git add . && git commit -qm "Ann's change"
git push 2>&1 | grep -E 'rejected|error' | head -2
git fetch -q
git status -sb | head -1
git log --oneline main..origin/main           # on the server, not here
git log --oneline origin/main..main           # here, not on the server
```

```text
 ! [rejected]        main -> main (fetch first)
error: failed to push some refs to '/tmp/git-practice-03/server.git'
## main...origin/main [ahead 1, behind 1]
a9c98a8 Bob's change
ca338ce Ann's change
```

## Part 3. pull with rebase

```bash
git pull -q --rebase                          # Ann's commit is replayed on top of Bob's
git log --oneline --graph
git push -q
git status -sb | head -1
```

```text
* 37a31d3 Ann's change
* a9c98a8 Bob's change
* 3269313 One
## main...origin/main
```

**Check:** the history is linear, `main` and `origin/main` match.

## Part 4. The upstream of a new branch and deleted branches

```bash
git switch -qc feature && echo f > f.txt && git add . && git commit -qm "Feature"
git push -u origin feature 2>&1 | grep -E 'set up|new branch'
git -C ../bob fetch -q && git -C ../bob branch -r
git push -q origin --delete feature
git -C ../bob fetch -q --prune && git -C ../bob branch -r    # --prune removes stale references
git switch -q main && git branch -D feature
```

```text
branch 'feature' set up to track 'origin/feature'.
 * [new branch]      feature -> feature
  origin/HEAD -> origin/main
  origin/feature
  origin/main
  origin/HEAD -> origin/main
  origin/main
Deleted branch feature (was e713b15).
```

## Part 5. Force push with a check

```bash
git switch -qc shared && echo s > s.txt && git add . && git commit -qm "Shared: Ann" && git push -q -u origin shared
git -C ../bob fetch -q && git -C ../bob switch -q shared
echo bob >> ../bob/s.txt && git -C ../bob commit -qam "Shared: Bob" && git -C ../bob push -q
git commit -q --amend -m "Shared: Ann, amended"
git push --force-with-lease 2>&1 | grep -E 'rejected|stale' | head -1     # Bob's commit is protected
```

```text
 ! [rejected]        shared -> shared (stale info)
```

**Check:** `--force-with-lease` refuses while the server has a commit you have not seen.

In a shared branch it is safer not to rewrite history: take the server's version and add a new commit. `reset --hard` drops the local amendment; until the reflog expires `git reset --hard 'HEAD@{1}'` brings it back.

```bash
git fetch -q
git log --oneline HEAD..origin/shared      # what the server has and this branch does not
git reset -q --hard origin/shared          # DANGEROUS: drops local commits and edits
echo ann >> s.txt && git commit -qam "Shared: Ann, follow-up"
git push -q                                # a normal push, no force
git log --oneline origin/shared -3
```

```text
4549f5f Shared: Bob
cec13d3 Shared: Ann
fb60c4c Shared: Ann, follow-up
4549f5f Shared: Bob
cec13d3 Shared: Ann
```

## Part 6. Tags

```bash
git switch -q main
git tag -a v1.0 -m "First release"            # an annotated tag has an author and a message
git push -q origin v1.0
git ls-remote --tags origin
git show v1.0 --no-patch | head -4
```

```text
75a3fc0455010d3dd8c446008d41f739d07f9d78	refs/tags/v1.0
37a31d318eaae017af64154de1e759774915bd1d	refs/tags/v1.0^{}
tag v1.0
Tagger: Ann Dev <ann@example.com>
Date:   Mon Dec 28 20:34:02 2026 +0400
```

## Cleaning up

```bash
cd ~ && rm -rf /tmp/git-practice-03
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM GIT_PAGER
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
