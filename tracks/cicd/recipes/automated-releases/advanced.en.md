---
title: "Automated releases: advanced"
lang: en
track: cicd
kind: recipe
doc: advanced
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Automated releases: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Production ready: exact rules, branches and message checks.

## Rules of the default preset

The configuration used:

`.releaserc.json`:

```json
{
  "branches": [
    "main",
    {
      "name": "beta",
      "prerelease": true
    }
  ],
  "plugins": [
    "@semantic-release/commit-analyzer",
    "@semantic-release/release-notes-generator"
  ]
}
```

| Commits after `v1.0.0` | Next version |
|---|---|
| `fix: …` | `1.0.1` |
| `perf: …` | `1.0.1` |
| `feat: …` | `1.1.0` |
| `fix: …` + `feat: …` | `1.1.0` |
| `docs: …`, `chore: …`, `refactor: …` | no release |
| `update stuff` | no release |
| `feat: …` + `BREAKING CHANGE:` in the body | `2.0.0` |
| `feat!: …` | no release |

The last row is a trap: the default preset (`angular`) does not recognise a header with `!`, so the breaking change is not merely not a major — it is not released at all.

## The conventionalcommits preset

`.releaserc.json`:

```json
{
  "branches": [
    "main"
  ],
  "plugins": [
    [
      "@semantic-release/commit-analyzer",
      {
        "preset": "conventionalcommits"
      }
    ],
    [
      "@semantic-release/release-notes-generator",
      {
        "preset": "conventionalcommits"
      }
    ]
  ]
}
```

| Commits after `v1.0.0` | Next version |
|---|---|
| `feat!: …` | `2.0.0` |
| `fix!: …` | `2.0.0` |
| `refactor!: …` | `2.0.0` |

The preset needs the `conventional-changelog-conventionalcommits` package among the dependencies. Watch compatibility: with semantic-release 25.0.9, major version 10 of that package fails while generating notes with `requires conventional-changelog-writer@9 or newer`; version 9 works.

## Pre-release branches

The configuration declares `beta` a pre-release branch. After `v1.1.0` a `feat` landed there:

```console
$ git switch beta
$ npx semantic-release --dry-run --no-ci
The next release version is 1.2.0-beta.1
```

A branch not listed in `branches` releases nothing:

```console
$ git switch feature/x
$ npx semantic-release --dry-run --no-ci
This test run was triggered on the branch feature/x, while semantic-release is configured to only publish from main, therefore a new version won’t be published.
```

## Checking the pull request title

With squash merging a single commit reaches `main`, and its subject usually comes from the pull request title. Check the title:

`.github/workflows/pr-title.yml`:

```yaml
name: pr-title
on:
  pull_request:
    types: [opened, edited, synchronize, reopened]
permissions: {}
jobs:
  check:
    runs-on: ubuntu-latest
    steps:
      - run: |
          pattern='^(feat|fix|perf|docs|style|refactor|test|build|ci|chore|revert)(\([a-z0-9-]+\))?!?: .+'
          [[ "$TITLE" =~ $pattern ]] || { echo "::error::title does not follow Conventional Commits"; exit 1; }
        env:
          TITLE: ${{ github.event.pull_request.title }}
```

The same pattern locally:

```bash
pattern='^(feat|fix|perf|docs|style|refactor|test|build|ci|chore|revert)(\([a-z0-9-]+\))?!?: .+'
for title in "feat(api): add export" "Fix: bug" "fix!: drop v1" "update readme"; do
  if [[ "$title" =~ $pattern ]]; then echo "ok    $title"; else echo "bad   $title"; fi
done
```

```text
ok    feat(api): add export
bad   Fix: bug
ok    fix!: drop v1
bad   update readme
```

The pattern lets `!` through, so pair it with the conventionalcommits preset. The title is passed through `env`, not substituted into the script. Configure the repository to use the pull request title for squash merges: with a single commit GitHub defaults to the commit message.

## Related materials

- [Expert theory](expert.en.md)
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
