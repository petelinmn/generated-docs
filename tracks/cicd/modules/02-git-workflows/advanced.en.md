---
title: "Git for CI/CD: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 02-git-workflows
part: 1
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git for CI/CD: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output was obtained in an Ubuntu 26.04 container with Git 2.53.0. To make commit hashes repeatable, the commit author and date are fixed with the `GIT_AUTHOR_*`/`GIT_COMMITTER_*` variables (date `2026-12-01T10:00:00Z`).

## Branching strategies

| Strategy | How it works | When it fits |
|---|---|---|
| Trunk-based development | short branches or commits straight to `main`, flags for unfinished work | frequent releases, strong CI |
| GitHub Flow | branch → PR → merge into `main` → deploy | most web services |
| Release branches | `main` + `release/1.x` for fixes to old versions | several supported versions |
| GitFlow | `develop`, `feature/*`, `release/*`, `hotfix/*` | rare planned releases; heavyweight for CD |

The longer a branch lives, the more conflicts there are and the later CI checks the integration — that is why CI/CD gravitates towards trunk-based development (see [01 · What is CI/CD](../01-what-is-cicd/advanced.en.md#trunk-based-development-and-feature-flags)).

## Merge methods on GitHub

| Method | What lands in the target branch | Git equivalent |
|---|---|---|
| Create a merge commit | all branch commits + a merge commit | `git merge --no-ff` |
| Squash and merge | one new commit with all changes | `git merge --squash` + `git commit` |
| Rebase and merge | the branch commits rewritten on top of the target | `git rebase` + fast-forward |

Squash:

```console
$ git merge --squash feature/search
Updating 1d182d1..f2b3879
Fast-forward
Squash commit -- not updating HEAD
 search.txt | 1 +
 1 file changed, 1 insertion(+)
 create mode 100644 search.txt
$ git commit -qm "feat: search (#12)"; git log --oneline -1
1c3de26 feat: search (#12)
$ git branch --merged main
  docs
  feature/login
* main
$ git branch -d feature/search
error: the branch 'feature/search' is not fully merged
hint: If you are sure you want to delete it, run 'git branch -D feature/search'
```

After a squash Git does not consider the branch merged: `main` has a new commit, and the original branch commits did not get into history. Delete such a branch with `git branch -D`. GitHub deletes PR branches itself if automatic deletion is enabled.

Rebase rewrites the branch commits on top of a fresh `main` — the history is linear, but the hashes are new:

```console
$ git rebase main
Successfully rebased and updated refs/heads/feature/profile.
$ git log --oneline -3
909142c feat: profile
e91c4c5 chore: bump
1c3de26 feat: search (#12)
```

## Branch protection

On GitHub the main branch is protected with branch protection rules or rulesets:

| Rule | What it gives |
|---|---|
| Require a pull request before merging | changes only through a PR, approvals can be required |
| Require status checks to pass before merging | a PR with red or unfinished required checks cannot be merged |
| Require branches to be up to date | the PR branch must contain the fresh target branch |
| Require linear history | forbids merge commits |
| Merge queue | GitHub checks and merges PRs in a queue itself |
| Blocking force pushes and deletion | the main branch history cannot be rewritten |

Rulesets work alongside protection rules: several rulesets can apply to one branch, but only one protection rule; in a conflict the most restrictive one applies. For a merge queue, workflows must listen to the `merge_group` event.

## Conventional Commits and semver

The **Conventional Commits** convention makes commit messages machine-readable:

```text
feat(auth): add login with passkeys
fix: handle empty cart
docs: describe release process
feat!: drop support for API v1

BREAKING CHANGE: clients must use /api/v2
```

**Semantic versioning** (semver) `MAJOR.MINOR.PATCH`: `fix` → PATCH, `feat` → MINOR, `!` or `BREAKING CHANGE` → MAJOR. Release tools read the commits, compute the version and write a changelog ([10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)).

## Safe force push

After a `rebase` or `commit --amend` a branch has to be pushed with an overwrite. `--force-with-lease` checks that the server still has what you saw at the last `fetch`:

```console
$ git clone -q --bare app remote.git; git clone -q remote.git dev1; git clone -q remote.git dev2
$ cd dev2; echo d2 > d2.txt; git add .; git commit -qm "dev2 work"; git push -q origin main; cd ..
$ cd dev1; git commit -q --amend -m "feat: rewritten"; git push --force-with-lease origin main; cd ..
To /lab/remote.git
 ! [rejected]        main -> main (stale info)
error: failed to push some refs to '/lab/remote.git'
$ cd dev1; git push --force origin main 2>&1 | tail -1; cd ..
 + b6ce9c5...37b2545 main -> main (forced update)
$ git --git-dir=remote.git log --oneline -2 main
37b2545 feat: rewritten
e91c4c5 chore: bump
```

`--force-with-lease` refused (`stale info`): someone else's commit appeared on the server. `--force` overwrote the branch, and the `dev2 work` commit vanished from `main`. On protected branches force pushes are forbidden by rules.

## Best practices

- Small PRs (hundreds of lines, not thousands), one PR — one task.
- Required CI checks and at least one approval on `main`.
- One merge method per repository; squash for "messy" branch history.
- Annotated `vX.Y.Z` tags on commits from `main`.
- `--force-with-lease` instead of `--force`, and only in your own branches.

## Common mistakes

- ❌ GitFlow "because that is how it is done" with daily releases → ✅ GitHub Flow or trunk-based.
- ❌ Required checks not configured → ✅ without them a red PR is merged with one button.
- ❌ `git push --force` to a shared branch → ✅ `--force-with-lease`, branch protection.
- ❌ "fix", "wip" messages in the `main` history → ✅ squash or Conventional Commits.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Required checks are run by: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)

## Sources

- [GitHub Docs: About merge methods on GitHub](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/configuring-pull-request-merges/about-merge-methods-on-github)
- [GitHub Docs: About protected branches](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches)
- [GitHub Docs: About rulesets](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-rulesets/about-rulesets)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [Semantic Versioning 2.0.0](https://semver.org/)
- [git-push: --force-with-lease](https://git-scm.com/docs/git-push#Documentation/git-push.txt---force-with-leaseltrefnamegt)
