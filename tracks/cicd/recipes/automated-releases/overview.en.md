---
title: "Automated releases"
lang: en
track: cicd
kind: recipe
doc: overview
slug: automated-releases
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Automated releases

🌐 [Русский](overview.ru.md) · **English**

> A pipeline that derives the next version from commit messages, creates the tag and publishes release notes.

## In short

A commit message convention (Conventional Commits) turns git history into data: it selects patch, minor or major and builds the change list. The recipe is built on semantic-release; versions were computed by a real `--dry-run` of 25.0.9 on a local repository. Publishing to GitHub and release-please were not run.

## Key ideas

- Commits decide the version, not a person at release time.
- The git tag is the source of truth for what was released.
- Full history is required: `fetch-depth: 0`.
- The default preset does not understand `!`.
- A tag made with `GITHUB_TOKEN` triggers no other workflow.

## Minimal example

```bash
git commit -m "feat(export): add CSV export"
npx semantic-release --dry-run --no-ci
```

## When to use and when not

| Situation | Solution |
|---|---|
| A release on every merge to `main` | semantic-release |
| A person decides, after reviewing the changelog | release-please |
| A monorepo with separately versioned packages | release-please (manifest) or monorepo tools |
| Rare releases | a manual tag and `gh release create --generate-notes` |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | Conventional Commits and a minimal workflow |
| [2. Advanced theory](advanced.en.md) | version rules, pre-release branches, permissions and triggering publication |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd automated-releases level 5` |
| 6. Tests | not created yet — `/learn cicd automated-releases level 6` |

## Related materials

- [10 · Releases and versioning](../../modules/10-releases-and-versioning/overview.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
- [GitHub CLI](../../tools/gh/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
