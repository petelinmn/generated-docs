---
title: "Git for CI/CD: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-04
---

# Git for CI/CD: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [01 · What is CI/CD](../01-what-is-cicd/basics.en.md). The output was obtained in an Ubuntu 26.04 container with Git 2.53.0. To make commit hashes repeatable, the commit author and date are fixed with the `GIT_AUTHOR_*`/`GIT_COMMITTER_*` variables (date `2026-12-01T10:00:00Z`).

## Branches and commits

A branch is a movable pointer to a commit. Work is done in a separate branch, and `main` stays working:

```mermaid
gitGraph
  commit id: "init"
  branch feature/login
  commit id: "add login"
  commit id: "fix typo"
  checkout main
  commit id: "hotfix"
  merge feature/login
```

## Merging

If `main` has moved on, `git merge --no-ff` creates a **merge commit** with two parents:

```console
$ git switch -c feature/login
Switched to a new branch 'feature/login'
$ echo login > login.txt; git add .; git commit -qm "feat: add login"
$ echo "login v2" > login.txt; git commit -qam "fix: login typo"
$ git switch main
Switched to branch 'main'
$ echo hotfix > hotfix.txt; git add .; git commit -qm "fix: urgent hotfix"
$ git merge --no-ff -m "Merge feature/login" feature/login
Merge made by the 'ort' strategy.
 login.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 login.txt
$ git log --oneline --graph
*   b242afb Merge feature/login
|\
| * aca6fa2 fix: login typo
| * ee46710 feat: add login
* | 3abe785 fix: urgent hotfix
|/
* c640514 feat: initial app
```

If `main` has not changed, the merge is a **fast-forward**: the pointer just moves, no new commit is needed:

```console
$ git switch -c docs; echo readme > README.md; git add .; git commit -qm "docs: readme"; git switch -q main
Switched to a new branch 'docs'
$ git merge docs
Updating b242afb..1d182d1
Fast-forward
 README.md | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 README.md
```

## Conflicts

If both branches changed the same lines, Git does not choose by itself:

```console
$ git merge c1
Auto-merging app.txt
CONFLICT (content): Merge conflict in app.txt
Automatic merge failed; fix conflicts and then commit the result.
$ git status --short
UU app.txt
$ cat app.txt
<<<<<<< HEAD
v2 from main
=======
v2 from c1
>>>>>>> c1
```

Edit the file, keep the correct variant, then `git add app.txt` and `git commit`. Changed your mind — `git merge --abort` restores everything.

## Pull requests

A pull request is a proposal to merge a branch, and CI is built around it:

1. `git push -u origin feature/login` — the branch is on GitHub.
2. A PR into `main` is opened; workflows with the `pull_request` event run.
3. A reviewer looks at the changes, CI shows the status of the checks.
4. If the checks are green and there is an approval, the PR is merged with the chosen method.

PR checks run on a **test merge commit** of the PR with the target branch, not on the bare branch (more in the [expert theory](expert.en.md#internals)).

## Tags

A tag is a fixed label on a commit, usually a release version:

```console
$ git tag v0.9.0 HEAD~3
$ git describe
fatal: No annotated tags can describe '055e575a48078f11b17293bc76fa4c1b32e5c4d7'.
However, there were unannotated tags: try --tags.
$ git describe --tags
v0.9.0-3-g055e575
$ git tag -a v1.0.0 -m "Release 1.0.0" HEAD~1
$ git describe
v1.0.0-1-g055e575
$ git cat-file -t v1.0.0; git cat-file -t v0.9.0
tag
commit
```

- A **lightweight** tag (`git tag v0.9.0`) is just a name for a commit.
- An **annotated** tag (`git tag -a`) is a separate object with an author, date and message. `git describe` without `--tags` sees only these.
- `v1.0.0-1-g055e575` — the nearest tag, the number of commits after it and the abbreviated hash.
- Tags are pushed separately: `git push origin v1.0.0`.

## Common beginner mistakes

- ❌ Working directly in `main` → ✅ a branch and a PR, even for small things.
- ❌ A branch lives for weeks → ✅ merge in small parts.
- ❌ Resolving a conflict without looking at both versions → ✅ understand why each was changed.
- ❌ Lightweight tags for releases → ✅ `git tag -a`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [01 · What is CI/CD](../01-what-is-cicd/overview.en.md)

## Sources

- [Pro Git: Git Branching](https://git-scm.com/book/en/v2/Git-Branching-Basic-Branching-and-Merging)
- [git-merge](https://git-scm.com/docs/git-merge)
- [git-tag](https://git-scm.com/docs/git-tag), [git-describe](https://git-scm.com/docs/git-describe)
- [GitHub Docs: About pull requests](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests)
