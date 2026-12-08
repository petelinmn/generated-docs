---
title: "Automated releases: basics"
lang: en
track: cicd
kind: recipe
doc: basics
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Automated releases: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: write commits by the convention and run semantic-release after merging into `main`.

## Message format

```text
type(optional-scope): short description

optional body

BREAKING CHANGE: what breaks
```

`fix` is a bug fix, `feat` a new capability; other types (`docs`, `chore`, `ci`, …) do not cause a release by themselves.

## The first release

```console
$ npx semantic-release --dry-run --no-ci
No git tag version found on branch main
The release type for the commit is patch
There is no previous release, the next release version is 1.0.0
Skip v1.0.0 tag creation in dry-run mode
```

With no tags the first version is `1.0.0`, even when history holds only a `fix`.

## The next release

Commits after `v1.0.0`: `fix: handle empty input`, `feat(export): add CSV export`, `docs: describe export`.

```console
$ npx semantic-release --dry-run --no-ci
Found git tag v1.0.0 associated with version 1.0.0 on branch main
Found 3 commits since last release
Analysis of 3 commits complete: minor release
The next release version is 1.1.0
```

```markdown
# 1.1.0 (2026-12-07)
### Bug Fixes
* handle empty input (51a5594)
### Features
* **export:** add CSV export (a3a4c2d)
```

The most significant change wins. `--dry-run` creates and publishes nothing.

## The workflow

`.github/workflows/release.yml`:

```yaml
name: release
on:
  push:
    branches: [main]
permissions:
  contents: write
  issues: write
  pull-requests: write
jobs:
  release:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0
      - uses: actions/setup-node@v7
        with:
          node-version: 24
      - run: npx --yes semantic-release@25
        env:
          GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
```

Without configuration semantic-release uses its default plugins, including npm publishing: for a non-npm project list `plugins` explicitly.

## Related materials

- [Advanced theory](advanced.en.md)
- [10 · Releases and versioning](../../modules/10-releases-and-versioning/overview.en.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)
- [GitHub CLI](../../tools/gh/overview.en.md)
- [Image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)

## Sources

- [semantic-release documentation](https://semantic-release.org/)
- [commit-analyzer](https://github.com/semantic-release/commit-analyzer/blob/master/README.md)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [release-please-action](https://github.com/googleapis/release-please-action/blob/v5/README.md)
- [Triggering a workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/trigger-a-workflow)
