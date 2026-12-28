---
title: "Releases and versioning: advanced"
lang: en
track: cicd
kind: module
doc: advanced
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Releases and versioning: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basic theory](basics.en.md). The workflows of this level were checked with actionlint 1.7.12; release-please, publishing to PyPI and `gh release create` were not run in act — they need the real GitHub and a registry, the behavior is described from the documentation.

## Release-please

release-please (Google) does not publish a release on every push. It maintains a **release PR**: on every push to the main branch it recomputes the next version from Conventional Commits and updates the PR with the new number in project files and the changelog. Until the PR is merged, changes accumulate. Merging the PR is the "ship it" decision: the action creates a tag and a GitHub Release.

```yaml
name: Release Please
on:
  push:
    branches: [main]
permissions:
  contents: write
  issues: write
  pull-requests: write
jobs:
  release-please:
    runs-on: ubuntu-latest
    outputs:
      created: ${{ steps.rp.outputs.release_created }}
      tag: ${{ steps.rp.outputs.tag_name }}
    steps:
      - uses: googleapis/release-please-action@v5
        id: rp
        with:
          release-type: python
  publish:
    needs: release-please
    if: needs.release-please.outputs.created == 'true'
    runs-on: ubuntu-latest
    environment: pypi
    permissions:
      contents: read
      id-token: write
    steps:
      - uses: actions/checkout@v7
        with:
          ref: ${{ needs.release-please.outputs.tag }}
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install build==1.3.0 && python -m build
      - uses: pypa/gh-action-pypi-publish@release/v1
```

- `contents`, `issues`, `pull-requests: write` permissions are needed by the action for the PR, labels and the release; the repository settings must allow "Allow GitHub Actions to create and approve pull requests".
- `release-type: python` — which files to update (there are `node`, `go`, `rust`, `java`, `simple` and others).
- The `release_created` and `tag_name` outputs exist only in the run that created the release — publishing starts on them.
- Monorepo configuration is `release-please-config.json` and `.release-please-manifest.json`.
- v5 runs on Node 24; older examples on the internet use `@v4`.

## Release-please or semantic-release

| | release-please | semantic-release |
|---|---|---|
| When a release happens | on merging the release PR | on every push with `feat`/`fix` |
| Control | a person decides when to merge | fully automatic |
| Version in files | updated in the PR | by plugins at release time |
| Ecosystem | an action, many languages | an npm package with plugins (v26), Angular conventions by default |
| Fits | libraries where a release is an event | frequent releases without a manual step |

## Publishing to PyPI without a token

Trusted publishing: in the project settings on PyPI you specify the owner, the repository, the workflow file name and (optionally) an environment. The workflow gets an OIDC token and exchanges it for a short-lived PyPI token — there are no long-lived secrets. The example is the `publish` job above:

- `id-token: write` is mandatory; the PyPI documentation recommends setting it at the job level, not the workflow level;
- the `pypi` environment is optional but strongly recommended: required reviewers are attached to it ([06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md));
- `pypa/gh-action-pypi-publish@release/v1` also publishes attestations by default — signed information about the package's origin ([15 · Supply chain](../15-supply-chain/basics.en.md));
- the action is Docker-based, works only on Linux and is not supported in a job with `container:` or from a reusable workflow;
- keep the build in a separate job without `id-token: write` and publish the downloaded artifact.

## Manual release via workflow_dispatch

When a person, not a tag, decides on a release:

```yaml
name: Manual release
on:
  workflow_dispatch:
    inputs:
      version:
        description: "Version without the v prefix, e.g. 1.6.0"
        required: true
        type: string
      prerelease:
        type: boolean
        default: false
permissions:
  contents: write
jobs:
  release:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - name: Validate version
        env:
          VERSION: ${{ inputs.version }}
        run: |
          if ! [[ "$VERSION" =~ ^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z.-]+)?$ ]]; then
            echo "::error::not a semver: $VERSION"
            exit 1
          fi
      - name: Create release
        env:
          GH_TOKEN: ${{ github.token }}
          VERSION: ${{ inputs.version }}
          PRERELEASE: ${{ inputs.prerelease }}
        run: |
          flags=(--generate-notes --target "$GITHUB_SHA")
          if [ "$PRERELEASE" = "true" ]; then flags+=(--prerelease); fi
          gh release create "v$VERSION" "${flags[@]}"
```

The format check happens before anything is created. Inputs are passed through `env` rather than substituted into the script (`${{ inputs.version }}` right in `run` is an injection, see [14 · Pipeline security](../14-pipeline-security/basics.en.md#injection-in-run)). The check in act on five values:

```console
$ for v in 1.6.0 01.6.0 1.6 1.6.0-rc.1 v1.6.0; do …act workflow_dispatch -e in.json…; done
1.6.0:      ✅  Success - Main Validate version
01.6.0:     ❗  ::error::not a semver: 01.6.0
1.6:        ❗  ::error::not a semver: 1.6
1.6.0-rc.1: ✅  Success - Main Validate version
v1.6.0:     ❗  ::error::not a semver: v1.6.0
```

## Release notes by PR labels

`gh release create --generate-notes` (or the button in the UI) collects the list of merged PRs since the previous release. Grouping is set by `.github/release.yml`:

```yaml
changelog:
  exclude:
    labels: [ignore-for-release]
    authors: [dependabot]
  categories:
    - title: Breaking changes
      labels: [breaking-change]
    - title: Features
      labels: [enhancement]
    - title: Bug fixes
      labels: [bug]
    - title: Other changes
      labels: ["*"]
```

- `exclude.labels` and `exclude.authors` remove PRs from the list;
- categories are checked in order, `"*"` is everything that did not match the others;
- this fits when commits are not in the Conventional Commits format but PRs are labeled.

## Pre-releases and channels

- A pre-release `2.0.0-rc.1` lets users try a version; `gh release create --prerelease` does not make it *latest*.
- PyPI treats pre-releases per PEP 440 (`2.0.0rc1`): by default pip picks stable versions, pre-releases need the `--pre` flag. The build tool normalizes `2.0.0-rc.1` → `2.0.0rc1` automatically.
- npm uses dist-tags: `npm publish --tag next`, `latest` by default.

## Immutable releases

The repository or organization setting "Enable release immutability": after a release is published, the tag cannot be moved and the files cannot be changed or deleted; the title and text can be edited. GitHub automatically creates a release attestation. The workflow is: create a draft (`--draft`), attach files, publish. The setting applies only to new releases.

## Best practices

- One source of the version: the tag or the project file, the other is checked against it.
- Publishing is a separate job with minimal permissions and an environment.
- OIDC instead of API tokens where the registry supports it.
- First a release draft and files, then publication.
- Check Conventional Commits in PRs (for example, the PR title with squash merge), otherwise the automation gets the version wrong.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [06 · Secrets and environments](../06-secrets-and-environments/overview.en.md) — environments and `id-token`
- [07 · Reuse](../07-reusable-workflows-and-actions/overview.en.md) — why publishing to PyPI does not work from a reusable workflow
- Next: [11 · Deployment strategies](../11-deployment-strategies/overview.en.md)

## Sources

- [googleapis/release-please-action](https://github.com/googleapis/release-please-action)
- [semantic-release](https://github.com/semantic-release/semantic-release)
- [PyPI Docs: Publishing with a Trusted Publisher](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
- [pypa/gh-action-pypi-publish](https://github.com/pypa/gh-action-pypi-publish)
- [GitHub Docs: Automatically generated release notes](https://docs.github.com/en/repositories/releasing-projects-on-github/automatically-generated-release-notes)
- [GitHub Docs: Immutable releases](https://docs.github.com/en/code-security/supply-chain-security/understanding-your-software-supply-chain/immutable-releases)
