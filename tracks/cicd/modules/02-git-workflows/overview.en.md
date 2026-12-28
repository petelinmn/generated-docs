---
title: "Git for CI/CD"
lang: en
track: cicd
kind: module
doc: overview
slug: 02-git-workflows
part: 1
levels: [1, 2, 3, 4]
tags: [git,branching-strategy,pull-request,trunk-based-development,git-tags,semver,conventional-commits,branch-protection]
versions: "Git 2.53, GitHub (rulesets, branch protection)"
status: draft
updated: 2026-12-28
---

# Git for CI/CD

🌐 [Русский](overview.ru.md) · **English**

> How to organize branches, pull requests, merges and tags so that CI checks every change and the main branch always stays working.

## In short

CI/CD runs on Git events: a push, a pull request, a tag. A change is made in a short branch, a **pull request** (PR) is opened, CI checks it, a reviewer approves, and the change is merged into the main branch. **Branch protection** prevents merging a PR with red checks. **Tags** mark releases and trigger the release pipeline.

## Key ideas

- **Short branches** — hours or days, not weeks: fewer conflicts, faster feedback.
- **Three merge methods:** merge commit, squash, rebase — different history, the same code.
- **Required checks** and a required PR on the main branch — via protection rules or rulesets.
- **Annotated tags** (`git tag -a`) are for releases; `git describe` sees them.
- **CI clones shallowly:** by default `actions/checkout` fetches one commit, without tags or history.
- **`--force-with-lease`** instead of `--force`: it does not overwrite someone else's work.

## Minimal example

```console
$ git switch -c feature/login
$ git commit -qam "feat: add login"
$ git push -u origin feature/login     # then open a pull request
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | Approach |
|---|---|
| A team, frequent releases | trunk-based development, short PRs |
| Several supported versions | release branches `release/1.x` |
| A personal project | committing to `main` is fine, but CI still helps |
| An open project with external contributors | PRs from forks, required checks and reviews |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | branches, merging, conflicts, pull requests, tags |
| [2. Advanced theory](advanced.en.md) | branching strategies, merge methods, branch protection, Conventional Commits, force push |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 02-git-workflows level 5` |
| 6. Tests | not created yet — `/learn cicd 02-git-workflows level 6` |

## Related materials

- Before: [01 · What is CI/CD](../01-what-is-cicd/overview.en.md)
- Next: [03 · GitHub Actions basics](../03-github-actions-basics/overview.en.md)
- Image tags: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- Tag releases: [10 · Releases and versioning](../10-releases-and-versioning/overview.en.md)
- CI in a monorepo: [17 · Performance and monorepos](../17-performance-and-monorepos/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
- [GitHub CLI (gh)](../../tools/gh/overview.en.md)
- [Automated releases](../../recipes/automated-releases/overview.en.md)
- Track: [Git](../../../git/overview.en.md) — [basics](../../../git/modules/01-basics/overview.en.md), [branching and merging](../../../git/modules/02-branching-and-merging/overview.en.md), [remote repositories](../../../git/modules/03-remotes/overview.en.md)
- The Git commands in depth: [Git: 08 · Workflows](../../../git/modules/08-workflows/overview.en.md)
- Fast cloning in CI: [Git: 13 · Large repositories](../../../git/modules/13-large-repositories/overview.en.md)
