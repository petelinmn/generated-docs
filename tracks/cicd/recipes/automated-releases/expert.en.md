---
title: "Automated releases: expert"
lang: en
track: cicd
kind: recipe
doc: expert
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Automated releases: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Follow-up steps, permissions, alternatives and edge cases.

## Where the version comes from

```console
$ git describe --tags
v1.0.0-2-g…
$ git log v1.0.0..HEAD --format=%s
fix: b
feat: a
```

Everything after the last release tag goes into the next one. That is why CI needs full history and tags: with a shallow clone the tool cannot see the previous release.

## Publishing after the release

A tag or release created with `GITHUB_TOKEN` does not trigger workflows with `on: push: tags` or `on: release`. The reliable option is to continue in the same run:

`.github/workflows/release.yml`:

```yaml
name: release
on:
  push:
    branches: [main]
permissions:
  contents: read
concurrency:
  group: release
  cancel-in-progress: false
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: ./test.sh
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
      pull-requests: write
      issues: write
    outputs:
      version: ${{ steps.v.outputs.version }}
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0
      - uses: actions/setup-node@v7
        with:
          node-version: 24
      - run: npm ci
      - run: npx semantic-release
        env:
          GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
      - id: v
        run: |
          tag=$(git tag --points-at HEAD --list 'v*' | head -n1)
          echo "version=${tag#v}" >> "$GITHUB_OUTPUT"
  publish:
    needs: release
    if: needs.release.outputs.version != ''
    runs-on: ubuntu-latest
    steps:
      - run: echo "build and publish $VERSION"
        env:
          VERSION: ${{ needs.release.outputs.version }}
```

- Only the release job has write access.
- `concurrency` prevents two releases at once.
- When there was no release, `version` is empty and `publish` is skipped.
- The other way is a GitHub App token: its events do trigger workflows.

## release-please

`.github/workflows/release-please.yml`:

```yaml
name: release-please
on:
  push:
    branches: [main]
permissions:
  contents: write
  pull-requests: write
jobs:
  release:
    runs-on: ubuntu-latest
    outputs:
      created: ${{ steps.release.outputs.release_created }}
    steps:
      - uses: googleapis/release-please-action@v5
        id: release
        with:
          release-type: simple
  publish:
    needs: release
    if: needs.release.outputs.created == 'true'
    runs-on: ubuntu-latest
    steps:
      - run: echo publish
```

release-please does not release immediately: it keeps a release pull request open with the new version and changelog, and the release is created when that is merged. This provides a control point. The repository settings must allow Actions to create pull requests.

## Edge cases

- A protected `main` stops the bot from committing `CHANGELOG.md`; keeping notes only in the release is simpler.
- Never delete or move a published tag: release a fixing version.
- A rollback is a new `fix` or `revert` commit, not a deleted release.
- semantic-release does not manage development before `1.0.0`: the first version is `1.0.0`.
- Third-party plugins receive a write token: review them and pin versions with a lock file.
- Recent semantic-release versions require a recent Node.js: 26.0 already refuses to run on Node 24, so pin the major version.

> ⚠️ Check: publishing to GitHub, release-please, the rule that `GITHUB_TOKEN` events trigger no workflows and the squash merge settings follow the documentation.

## Interview questions

<details><summary>1. What is the first version?</summary>

`1.0.0`.

→ [basics](basics.en.md#the-first-release)

</details>

<details><summary>2. `fix` and `feat` together give?</summary>

A minor release.

→ [basics](basics.en.md#the-next-release)

</details>

<details><summary>3. Does `feat!:` give a major by default?</summary>

No.

→ [advanced](advanced.en.md#rules-of-the-default-preset)

</details>

<details><summary>4. What does a branch outside `branches` release?</summary>

Nothing.

→ [advanced](advanced.en.md#pre-release-branches)

</details>

<details><summary>5. Why check the PR title?</summary>

It becomes the squash message.

→ [advanced](advanced.en.md#checking-the-pull-request-title)

</details>

<details><summary>6. Why `fetch-depth: 0`?</summary>

History and tags are needed.

→ [expert](expert.en.md#where-the-version-comes-from)

</details>

<details><summary>7. Will the created tag start another workflow?</summary>

Not with `GITHUB_TOKEN`.

→ [expert](expert.en.md#publishing-after-the-release)

</details>

<details><summary>8. How does release-please differ?</summary>

It releases when the release PR is merged.

→ [expert](expert.en.md#release-please)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
