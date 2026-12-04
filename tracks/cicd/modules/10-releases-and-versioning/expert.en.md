---
title: "Releases and versioning: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Releases and versioning: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md).

## Reference

### Semver

| Rule | Essence |
|---|---|
| Format | `MAJOR.MINOR.PATCH`, non-negative integers without leading zeros |
| `0.y.z` | initial development: anything may change at any time |
| `1.0.0` | defines the public API |
| Pre-release | `-` and dot-separated identifiers: `1.0.0-alpha.1`; lower than the release |
| Build metadata | `+` and identifiers: `1.0.0+20261204`; **ignored** in comparison |
| Pre-release order | `1.0.0-alpha < 1.0.0-alpha.1 < 1.0.0-alpha.beta < 1.0.0-beta < 1.0.0-beta.2 < 1.0.0-beta.11 < 1.0.0-rc.1 < 1.0.0` |
| A published version | its contents must not change; a fix is a new version |

Numeric pre-release identifiers are compared as numbers (`beta.2 < beta.11`), alphanumeric ones lexically, a numeric one is lower than an alphanumeric one.

### Conventional Commits 1.0.0

| Element | Rule |
|---|---|
| Header | `<type>[optional scope]: <description>` |
| `feat` / `fix` | the types the specification requires; MINOR / PATCH |
| `!` | right before `:` — `feat!:`, `feat(api)!:`; the footer can then be omitted |
| Footer | `BREAKING CHANGE: …` — uppercase only; `BREAKING-CHANGE` is a synonym |
| Other types | allowed (`docs`, `chore`, `ci`, `refactor`, `perf`, `test`, `build`, `style`), do not affect the version without `!` |
| Case | everything except `BREAKING CHANGE` is case-insensitive |

### Release workflow triggers

| Trigger | When to use |
|---|---|
| `push: tags: ["v*.*.*"]` | a person or a tool with an App/PAT token creates the tag |
| `release: types: [published]` | the Release is created in the UI first, then files are built |
| `workflow_dispatch` with a `version` input | a release by button |
| `push: branches: [main]` + release-please | a release on merging the release PR |

### `gh release create`

| Flag | Action |
|---|---|
| `--generate-notes` | title and text from the release notes API |
| `--notes-start-tag <tag>` | the tag to count changes from |
| `-F, --notes-file <file>` | text from a file (`-` is stdin) |
| `-d, --draft` | a draft |
| `-p, --prerelease` | the pre-release mark |
| `--latest[=false]` | the latest mark; automatic by default |
| `--verify-tag` | an error if the tag does not exist in the remote repository |
| `--target <branch/SHA>` | where to create the tag if it does not exist (the main branch by default) |

### release-please-action@v5

| Input | Meaning |
|---|---|
| `token` | `GITHUB_TOKEN` by default |
| `release-type` | `python`, `node`, `go`, `rust`, `java`, `simple`, … |
| `config-file` / `manifest-file` | `release-please-config.json` / `.release-please-manifest.json` by default |
| `target-branch` | the release branch |
| `skip-github-release` / `skip-github-pull-request` | only the PR / only the release |

| Output | Meaning |
|---|---|
| `release_created` | `true` in the run that created the release |
| `tag_name`, `version`, `major`, `minor`, `patch`, `sha` | release data |
| `releases_created`, `paths_released`, `prs_created`, `pr` | for monorepos and PRs |

## Internals

On every run release-please:

1. reads the manifest with the last released version of each package;
2. takes the commits since the previous release and parses them as Conventional Commits;
3. computes the version and changelog and creates or updates a release PR labeled `autorelease: pending`;
4. merging the PR is a push to the main branch; the run on that push finds the merged release PR, creates the tag and the Release and changes the label to `autorelease: tagged`.

Hence: the release is created not by the run that updated the PR but by the run on the push from the merge, and `release_created` is `true` only in it.

## Gotchas

### Tag sorting is not semver

Finding the "latest version" with `sort -V` or `git tag --sort=v:refname` puts a release before its pre-release:

```console
$ git tag --sort=v:refname
v1.0.0
v1.0.0-alpha
v1.0.0-rc.1
v1.4.2
v1.9.0
v1.10.0
$ git -c versionsort.suffix=- tag --sort=v:refname
v1.0.0-alpha
v1.0.0-rc.1
v1.0.0
v1.4.2
v1.9.0
v1.10.0
```

`versionsort.suffix=-` tells git that anything with a hyphen is lower. It is more reliable to compare versions with a library (`packaging.version` in Python, `semver` in npm).

### Shallow clone and git describe

`actions/checkout` takes one commit without tags by default. Commands that look for the previous tag break; this is the same thing done by hand:

```console
$ git init -q && git fetch --depth=1 --no-tags <repo> main && git checkout FETCH_HEAD   # what actions/checkout does by default
$ git describe --tags --abbrev=0
fatal: No names found, cannot describe anything.
$ git fetch --unshallow --tags <repo>
$ git describe --tags --abbrev=0
v1.5.0
$ git describe --tags
v1.5.0-1-ga46a2cd
```

In a workflow — `fetch-depth: 0` in checkout (the full history with tags) or `fetch-tags: true` with the needed depth.

### A tag from GITHUB_TOKEN does not start workflows

If a job creates a tag or a Release with `GITHUB_TOKEN`, a workflow on `push: tags` or `release: published` does not start: events from this token create no new runs (except `workflow_dispatch` and `repository_dispatch`). This protects against infinite loops. Solutions: a GitHub App token or a PAT in `token:`, or building and publishing in the same workflow on the `release_created` output, as in the [example](advanced.en.md#release-please).

### BREAKING CHANGE case

A lowercase `breaking change:` footer is not a MAJOR marker: the specification requires uppercase. The script from the basic theory follows the specification:

```console
$ git commit --allow-empty -m "refactor!: rename add() to plus()"
$ python scripts/next_version.py
v1.4.2 -> v2.0.0 (major, 5 commits)

$ git commit --allow-empty -m "feat: plus()" -m "BREAKING CHANGE: add() is removed"
$ python scripts/next_version.py
v1.4.2 -> v2.0.0 (major, 5 commits)

$ git commit --allow-empty -m "feat: plus()" -m "breaking change: add() is removed"
$ python scripts/next_version.py
v1.4.2 -> v1.5.0 (minor, 5 commits)
```

### A tag without a version check

Without the "tag matches version" step the workflow builds `learn_calc-1.4.2` under tag `v1.5.0`. PyPI does not allow reusing a file name, even after deletion — only a new version fixes the mistake.

### Pre-releases and PEP 440

`2.0.0-rc.1` from a tag becomes `2.0.0rc1` in a Python package. The "tag = version" comparison must be done after normalization (`packaging.version.Version`), otherwise the check fails on a correct pre-release.

## Trade-offs and alternatives

- **Manual tags** — simple and transparent, but the version depends on a person's attention.
- **release-please** — control over the release moment and a readable changelog; the cost is Conventional Commits discipline and a second workflow run.
- **semantic-release** — no manual steps; the cost is a release on every `feat`/`fix`, harder to "hold back" changes.
- **Version from git (setuptools-scm, MinVer, GitVersion)** — the number is computed from the nearest tag at build time, no file to edit; needs `fetch-depth: 0`.
- **CalVer** (`2026.12.0`) — for products without a public API, where the date matters rather than compatibility.

## Interview questions

<details><summary>1. What do the three semver numbers mean?</summary>

MAJOR — incompatible public API changes, MINOR — new backward-compatible functionality, PATCH — backward-compatible fixes.

→ [basics](basics.en.md#semantic-versioning)

</details>

<details><summary>2. How do `1.0.0-rc.1` and `1.0.0` compare? And `1.0.0+build.5` and `1.0.0`?</summary>

A pre-release is lower than the release: `1.0.0-rc.1 < 1.0.0`. Build metadata is ignored in comparison — the versions have equal precedence.

→ [expert](expert.en.md#semver)

</details>

<details><summary>3. What does version `0.y.z` mean?</summary>

Initial development: by the specification anything may change at any time, the public API is not stable.

→ [expert](expert.en.md#semver)

</details>

<details><summary>4. How do Conventional Commits relate to semver?</summary>

`fix` → PATCH, `feat` → MINOR, `!` before the colon or a `BREAKING CHANGE:` footer → MAJOR regardless of the type.

→ [basics](basics.en.md#conventional-commits)

</details>

<details><summary>5. Why does `git describe` fail in CI although it works locally?</summary>

`actions/checkout` makes a shallow clone of depth 1 without tags by default. You need `fetch-depth: 0` (tags come with the history).

→ [expert](expert.en.md#shallow-clone-and-git-describe)

</details>

<details><summary>6. Why did a tag created by a workflow not start the release workflow?</summary>

Events from `GITHUB_TOKEN` do not start new workflows (except `workflow_dispatch` and `repository_dispatch`). You need a GitHub App token or a PAT, or the release logic in the same workflow.

→ [expert](expert.en.md#a-tag-from-github_token-does-not-start-workflows)

</details>

<details><summary>7. How does release-please work?</summary>

On every push to the main branch it updates a release PR: the version and changelog from Conventional Commits. Merging the PR creates a tag and a GitHub Release.

→ [advanced](advanced.en.md#release-please)

</details>

<details><summary>8. How does release-please differ from semantic-release?</summary>

release-please accumulates changes in a PR, a release is a deliberate merge. semantic-release publishes a release right on every matching push, without a PR.

→ [advanced](advanced.en.md#release-please-or-semantic-release)

</details>

<details><summary>9. What is trusted publishing in PyPI?</summary>

Publishing with the workflow's OIDC token without a long-lived API token: PyPI trusts a specific repository, workflow and environment. `id-token: write` is needed.

→ [advanced](advanced.en.md#publishing-to-pypi-without-a-token)

</details>

<details><summary>10. Why check that the tag matches the version in the project file?</summary>

Otherwise you can publish package `1.4.2` under tag `v1.5.0`: the registry accepts the file, and the version cannot be fixed afterwards.

→ [basics](basics.en.md#a-tag-triggered-release-workflow)

</details>

<details><summary>11. Why do `sort -V` and `git tag --sort=v:refname` get pre-releases wrong?</summary>

They put `1.0.0` before `1.0.0-alpha`, while by semver a pre-release is lower. In git, `versionsort.suffix=-` helps.

→ [expert](expert.en.md#tag-sorting-is-not-semver)

</details>

<details><summary>12. What is an immutable release?</summary>

A repository setting: after publication the tag cannot be moved and release files cannot be changed or deleted; GitHub creates a release attestation.

→ [advanced](advanced.en.md#immutable-releases)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [02 · Git for CI/CD](../02-git-workflows/expert.en.md)
- [06 · Secrets and environments](../06-secrets-and-environments/expert.en.md) — events from `GITHUB_TOKEN`

## Sources

- [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [GitHub CLI: gh release create](https://cli.github.com/manual/gh_release_create)
- [googleapis/release-please-action](https://github.com/googleapis/release-please-action)
- [git-config: versionsort.suffix](https://git-scm.com/docs/git-config#Documentation/git-config.txt-versionsortsuffix)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
