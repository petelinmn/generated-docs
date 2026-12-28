---
title: "Releases and versioning"
lang: en
track: cicd
kind: module
doc: overview
slug: 10-releases-and-versioning
part: 2
levels: [1, 2, 3, 4]
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Releases and versioning

🌐 [Русский](overview.ru.md) · **English**

> How to turn a commit into a version: a semver number, a tag, a changelog, a GitHub Release and a package in a registry — automatically and without manual mistakes.

## In short

A release is an immutable point in history with a version number, a description of changes and built files. **Semantic versioning (semver)** gives meaning to the `MAJOR.MINOR.PATCH` number. **Conventional Commits** is a commit message format from which tools derive the next version and the changelog themselves. CI builds a release from a tag or from merging a release PR and publishes it: a GitHub Release, PyPI, npm, an image registry.

## Key ideas

- A version number is a promise to users: MAJOR breaks, MINOR adds, PATCH fixes.
- The `vX.Y.Z` tag is the source of truth for a release; the version in the project file must match it.
- Commit messages like `feat:`, `fix:`, `feat!:` let tools compute the version and changelog automatically.
- release-please accumulates changes in a release PR, semantic-release publishes right on every push.
- Publishing to a registry is a separate job with minimal permissions; PyPI and npm accept OIDC instead of tokens.
- An already published version cannot be "republished": a fix is a new version.

## Minimal example

```yaml
name: Release
on:
  push:
    tags: ["v*.*.*"]
permissions:
  contents: read
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - name: Tag must match pyproject version
        run: |
          version=$(python -c 'import tomllib; print(tomllib.load(open("pyproject.toml", "rb"))["project"]["version"])')
          echo "tag=$GITHUB_REF_NAME pyproject=$version"
          if [ "v$version" != "$GITHUB_REF_NAME" ]; then
            echo "::error::tag $GITHUB_REF_NAME does not match version $version"
            exit 1
          fi
      - run: pip install build==1.3.0
      - run: python -m build
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  release:
    needs: build
    runs-on: ubuntu-latest
    permissions:
      contents: write
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist/
      - run: gh release create "$GITHUB_REF_NAME" dist/* --repo "$GITHUB_REPOSITORY" --generate-notes --verify-tag
        env:
          GH_TOKEN: ${{ github.token }}
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | Approach |
|---|---|
| A library, a CLI, a package — you have consumers | semver + tag releases + a changelog |
| The team writes Conventional Commits | release-please or semantic-release |
| A web service deployed from every commit | version = commit SHA or a date; releases are optional |
| A prototype | no formal releases |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | semver, tags, a tag-triggered release workflow, Conventional Commits, a changelog |
| [2. Advanced theory](advanced.en.md) | release-please and semantic-release, publishing to PyPI via OIDC, manual releases, release notes, immutable releases |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cicd 10-releases-and-versioning level 5` |
| 6. Tests | not created yet — `/learn cicd 10-releases-and-versioning level 6` |

## Related materials

- Before: [04 · Build and test in CI](../04-build-and-test/overview.en.md) (artifacts), [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md)
- Tags and branches: [02 · Git for CI/CD](../02-git-workflows/overview.en.md)
- Image tags: [08 · Containers in CI](../08-containers-in-ci/overview.en.md)
- Next: [11 · Deployment strategies](../11-deployment-strategies/overview.en.md)
- Next: [15 · Supply chain](../15-supply-chain/overview.en.md) — signed releases
- [GitHub CLI (gh)](../../tools/gh/overview.en.md)
- [Docker image to GHCR](../../recipes/docker-image-to-ghcr/overview.en.md)
- [Automated releases](../../recipes/automated-releases/overview.en.md)
