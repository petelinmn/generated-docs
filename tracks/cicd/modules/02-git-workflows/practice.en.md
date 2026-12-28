---
title: "Practicum: Git for CI/CD"
lang: en
track: cicd
kind: module
doc: practice
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Practicum: Git for CI/CD

🌐 [Русский](practice.ru.md) · **English**

A branch per task, a merge commit, a conflict, release tags and `git describe`. Branch protection is configured on GitHub. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker, Git, [act](https://github.com/nektos/act) (runs workflows locally in containers) and [actionlint](https://github.com/rhysd/actionlint) (checks the YAML) are required. The first act run downloads a runner image of several gigabytes. Everything happens in a new folder; nothing is sent to GitHub.

```bash
winget install nektos.act rhysd.actionlint     # Windows; macOS: brew install act actionlint
```

```bash
act --version; actionlint -version | head -1
mkdir learn-ci02 && cd learn-ci02
export GIT_CONFIG_GLOBAL="$PWD/../gitconfig02" GIT_CONFIG_NOSYSTEM=1      # an isolated Git configuration
git config --global user.name "Ann Dev"; git config --global user.email ann@example.com
git config --global init.defaultBranch main; git config --global core.autocrlf false
git init -q shop && cd shop
printf '%s\n' '-P ubuntu-latest=catthehacker/ubuntu:act-latest' '--container-daemon-socket -' '--rm' > .actrc    # act settings; --rm removes containers of failed jobs too
```

```text
act version 0.2.99
v1.7.12
```

## Part 1. A branch and a merge

```bash
echo 'app' > app.txt; git add app.txt; git commit -qm "feat: initial app"
git switch -q -c feature/login
echo login > login.txt; git add login.txt; git commit -qm "feat: add login"
git switch -q main
echo hotfix > hotfix.txt; git add hotfix.txt; git commit -qm "fix: urgent hotfix"
git merge -q --no-ff -m "Merge feature/login" feature/login
git log --oneline --graph
```

```text
*   37511ca Merge feature/login
|\
| * d885c2d feat: add login
* | 303fbe0 fix: urgent hotfix
|/
* ce7a6d3 feat: initial app
```

## Part 2. A conflict between two branches

```bash
git switch -q -c fix-a; echo A > app.txt; git commit -qam "change a"
git switch -q main; git switch -q -c fix-b; echo B > app.txt; git commit -qam "change b"
git switch -q fix-a
git merge fix-b
git status --short
cat app.txt
git merge --abort; cat app.txt
git switch -q main
```

```text
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
UU app.txt
?? .actrc
<<<<<<< HEAD
A
=======
B
>>>>>>> fix-b
A
```

## Part 3. Tags and versions

```bash
git tag v0.9.0 HEAD~1                          # a lightweight tag
git describe --tags
git tag -a v1.0.0 -m "Release 1.0.0"           # an annotated tag: author, date and message
git describe
git cat-file -t v1.0.0; git cat-file -t v0.9.0
echo more >> app.txt; git commit -qam "feat: more"
git describe                                   # tag, commits after it, short id
```

```text
v0.9.0-2-g37511ca
v1.0.0
tag
commit
v1.0.0-1-ge8d917d
```

## Part 4. Branch protection on GitHub

⚠️ Check: the setting is made in the web interface of your own test repository and was not performed while the practicum was written. Open Settings → Rules → Rulesets → New branch ruleset, target `main`, enable "Require a pull request before merging" and "Require status checks to pass". A direct `git push` to `main` is rejected afterwards.

## Cleaning up

```bash
cd ../.. && rm -rf learn-ci02 gitconfig02
unset GIT_CONFIG_GLOBAL GIT_CONFIG_NOSYSTEM
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
