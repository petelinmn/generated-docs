---
title: "Releases and versioning: basics"
lang: en
track: cicd
kind: module
doc: basics
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Releases and versioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [02 · Git for CI/CD](../02-git-workflows/basics.en.md) and [04 · Build and test in CI](../04-build-and-test/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. The example is a Python package `learn-calc` with tag `v1.4.2`.

## Why releases

While code lives only in the `main` branch, a user does not know which state is stable and what has changed. A release answers three questions:

- **what** — a version number and a git tag pointing to a specific commit;
- **what changed** — a changelog or release notes;
- **what to download** — built files: a package in a registry, an archive in a GitHub Release, an image.

In CI a release is an ordinary workflow that runs on a tag (or on merging a release PR) and builds and publishes without manual steps.

## Semantic versioning

Semver 2.0.0 is a `MAJOR.MINOR.PATCH` number:

| Part | When it is incremented | Example |
|---|---|---|
| MAJOR | an incompatible public API change | `1.4.2 → 2.0.0` |
| MINOR | new backward-compatible functionality | `1.4.2 → 1.5.0` |
| PATCH | a backward-compatible bug fix | `1.4.2 → 1.4.3` |

- When a part is incremented, the lower parts are reset to zero.
- A pre-release is written with a hyphen: `2.0.0-rc.1`; such a version is lower than `2.0.0`.
- Leading zeros are forbidden: `01.6.0` is not semver.
- The `v` in `v1.5.0` is not part of the version but a conventional tag prefix.

## Tags and GitHub Releases

A git tag is a name for a commit. Releases use annotated tags:

```bash
git tag -a v1.5.0 -m "Release 1.5.0"
git push origin v1.5.0
```

A GitHub Release is a page on top of a tag: a description, downloadable files, *pre-release* and *latest* marks. It is created in the UI, through the API or from a workflow with `gh release create` (GitHub CLI is preinstalled on GitHub runners, the token is passed in the `GH_TOKEN` variable).

## A tag-triggered release workflow

The project and the workflow:

```toml
# pyproject.toml
[build-system]
requires = ["setuptools>=80"]
build-backend = "setuptools.build_meta"

[project]
name = "learn-calc"
version = "1.4.2"
requires-python = ">=3.12"
```

```yaml
# .github/workflows/release.yml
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

- `on.push.tags` with the `v*.*.*` pattern — the workflow runs only on version tags, not on branches.
- The `build` job with read-only permissions checks the tag, builds the package and saves it as an artifact.
- The `release` job gets `contents: write` — it is the only one that needs write access — and creates a GitHub Release with the files and automatically generated release notes. `--verify-tag` keeps `gh` from creating the tag if it does not exist.

A tag was pushed, but the version in `pyproject.toml` was not bumped:

```console
$ git tag v1.5.0 && act push -W .github/workflows/release.yml -j build -e tag.json   # {"ref": "refs/tags/v1.5.0"}
[Release/build]   ✅  Success - Main actions/checkout@v7
[Release/build]   ✅  Success - Main actions/setup-python@v7
[Release/build]   | tag=v1.5.0 pyproject=1.4.2
[Release/build]   ❗  ::error::tag v1.5.0 does not match version 1.4.2
[Release/build]   ❌  Failure - Main Tag must match pyproject version
[Release/build] 🏁  Job failed
```

The check stopped the release before publication. Bump the version, move the tag:

```console
$ sed -i 's/1.4.2/1.5.0/' pyproject.toml && git commit -am "chore(release): 1.5.0" && git tag -f v1.5.0
$ act push -W .github/workflows/release.yml -j build -e tag.json --artifact-server-path /tmp/artifacts
[Release/build]   | tag=v1.5.0 pyproject=1.5.0
[Release/build]   ✅  Success - Main Tag must match pyproject version
[Release/build]   ✅  Success - Main pip install build==1.3.0
[Release/build]   | Successfully built learn_calc-1.5.0.tar.gz and learn_calc-1.5.0-py3-none-any.whl
[Release/build]   ✅  Success - Main python -m build
[Release/build]   | Artifact dist has been successfully uploaded! Final size is 1920 bytes. Artifact ID is 1281379241
[Release/build]   ✅  Success - Main actions/upload-artifact@v4
[Release/build] 🏁  Job succeeded
```

To run in act, `upload-artifact@v7` is replaced with `@v4` and `--artifact-server-path` (see [04 · Build and test in CI](../04-build-and-test/basics.en.md)). The `release` job was not run in act: it needs the real GitHub.

## Conventional Commits

The commit message format (Conventional Commits 1.0.0):

```text
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

| Commit | Version change |
|---|---|
| `fix: handle negative zero` | PATCH |
| `feat(cli): add --json flag` | MINOR |
| `feat!: drop Python 3.11` or a `BREAKING CHANGE: …` footer | MAJOR |
| `docs:`, `chore:`, `ci:`, `refactor:`, `test:` … | does not change the version |

From such a history a program computes the next version. A simplified version of what release-please and semantic-release do:

```python
# scripts/next_version.py
"""Compute the next semver from Conventional Commits since the last tag."""
import re
import subprocess
import sys

HEADER = re.compile(r"^(?P<type>\w+)(?:\((?P<scope>[^)]*)\))?(?P<bang>!)?: (?P<desc>.+)$")


def git(*args):
    return subprocess.run(["git", *args], check=True, capture_output=True, text=True).stdout


def bump_kind(messages):
    kind = None
    for msg in messages:
        header, _, body = msg.partition("\n")
        m = HEADER.match(header)
        if not m:
            continue
        if m["bang"] or re.search(r"^BREAKING[ -]CHANGE: ", body, re.M):
            return "major"
        if m["type"] == "feat":
            kind = "minor"
        elif m["type"] == "fix" and kind is None:
            kind = "patch"
    return kind


def next_version(current, kind):
    major, minor, patch = map(int, current.split("."))
    if kind == "major":
        return f"{major + 1}.0.0"
    if kind == "minor":
        return f"{major}.{minor + 1}.0"
    return f"{major}.{minor}.{patch + 1}"


if __name__ == "__main__":
    last = git("describe", "--tags", "--abbrev=0").strip()
    log = git("log", f"{last}..HEAD", "--format=%B%x00")
    messages = [m.strip() for m in log.split("\x00") if m.strip()]
    kind = bump_kind(messages)
    if kind is None:
        sys.exit(f"{last}: nothing to release")
    print(f"{last} -> v{next_version(last.lstrip('v'), kind)} ({kind}, {len(messages)} commits)")
```

```console
$ git log --oneline v1.4.2..HEAD
df8ac5b chore: bump ruff
f2078e0 feat(cli): add --json flag
04c3468 docs: describe add()
38ca1a1 fix: handle negative zero
$ python scripts/next_version.py
v1.4.2 -> v1.5.0 (minor, 4 commits)
```

One `feat` among `fix`, `docs` and `chore` means MINOR.

## Changelog

The changelog is built from the same commits: `feat` goes to "Features", `fix` to "Bug Fixes", the rest is skipped. The `scripts/changelog.py` script is in [exercise 2](exercises.en.md); its output for the same history:

```console
$ python scripts/changelog.py 1.5.0
## 1.5.0

### Features

- **cli:** add --json flag (f2078e0)

### Bug Fixes

- handle negative zero (38ca1a1)
```

If the team does not write Conventional Commits, there is a second path — GitHub release notes by PR labels (see [advanced theory](advanced.en.md#release-notes-by-pr-labels)).

## Common mistakes

- The tag does not match the version in the project file — the wrong number is published.
- The release workflow runs on every push, not on a tag.
- `contents: write` for the whole workflow instead of one job.
- Rewriting a tag after publication: users and caches already have the old content.
- `chore: …` for a change that breaks the API: the tool publishes a PATCH instead of a MAJOR.

## Related materials

- [Advanced theory](advanced.en.md): release-please, publishing to PyPI, manual releases
- [02 · Git for CI/CD](../02-git-workflows/overview.en.md) — tags and branches
- [08 · Containers in CI](../08-containers-in-ci/basics.en.md) — image tags from versions

## Sources

- [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [GitHub CLI: gh release create](https://cli.github.com/manual/gh_release_create)
- [GitHub Docs: Using GitHub CLI in workflows](https://docs.github.com/en/actions/using-workflows/using-github-cli-in-workflows)
