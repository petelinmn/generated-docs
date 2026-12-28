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
updated: 2026-12-28
---

# Releases and versioning: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [02 · Git for CI/CD](../02-git-workflows/basics.en.md) and [04 · Build and test in CI](../04-build-and-test/basics.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. The example is a Python package `learn-calc` with tag `v1.4.2`.

## What this module is about

A release is not just "pushing code": it must have a number from which a user understands whether it is safe to update and a description of changes. The module explains semantic versioning (SemVer), tags and a GitHub Release, a release workflow by a tag, Conventional Commits and a changelog; the through scenario in Python picks the next version by commit messages, sorts versions with prereleases and builds a changelog. It builds on [module 02](../02-git-workflows/basics.en.md) (tags), [module 08](../08-containers-in-ci/basics.en.md) (image tags by version) and [module 09](../09-quality-gates/basics.en.md) (only what passed the checks is released).

By the end of the module the reader can:

- choose MAJOR, MINOR or PATCH by the nature of changes;
- write commit messages in the Conventional Commits format;
- order versions with prerelease labels (`-rc.1`);
- explain how a tag starts a release.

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

## An analogy: version numbers in a device manual

A number like 2.7.1 is like an edition number of rules: a typo fix (PATCH) does not require rereading the rules, new allowed moves (MINOR) complement them and a change of basic principles (MAJOR) requires relearning. The label "draft" or "candidate" (`-rc.1`) warns that the edition is not final and stands before the final one.

```mermaid
flowchart LR
  C[commits since last tag] --> K{highest kind}
  K -->|breaking| MA[MAJOR + 1]
  K -->|feat| MI[MINOR + 1]
  K -->|fix| PA[PATCH + 1]
  K -->|docs, chore| N[no release]
  MA --> T[tag vX.Y.Z]
  MI --> T
  PA --> T
  T --> R[release workflow]
```

## A scenario: the next version and a changelog

`bump` picks the next version by commit messages: a compatibility break (`!` or `BREAKING CHANGE`) gives MAJOR, `feat` gives MINOR, `fix` gives PATCH and documentation and service changes do not require a release. `sort_key` orders versions by SemVer rules including prereleases. `changelog` groups changes. The script `release.py` uses only the standard library (Python 3.13):

```python
import re

def parse(v):
    m = re.fullmatch(r"(\d+)\.(\d+)\.(\d+)(?:-([0-9A-Za-z.-]+))?", v)
    major, minor, patch, pre = m.groups()
    return int(major), int(minor), int(patch), pre

def bump(version, commits):
    """Pick the next version from Conventional Commits: breaking > feat > fix."""
    major, minor, patch, _ = parse(version)
    kinds = set()
    for c in commits:
        head = c.split(":")[0]
        if head.endswith("!") or "BREAKING CHANGE" in c:
            kinds.add("major")
        elif head.startswith("feat"):
            kinds.add("minor")
        elif head.startswith("fix"):
            kinds.add("patch")
    if "major" in kinds: return f"{major + 1}.0.0"
    if "minor" in kinds: return f"{major}.{minor + 1}.0"
    if "patch" in kinds: return f"{major}.{minor}.{patch + 1}"
    return version                      # docs/chore only: no release

def sort_key(v):
    major, minor, patch, pre = parse(v)
    # a prerelease sorts BEFORE the release it precedes; compare identifiers one by one
    pre_key = (1,) if pre is None else (0, *[(0, int(p), "") if p.isdigit() else (1, 0, p) for p in pre.split(".")])
    return (major, minor, patch, pre_key)

def changelog(version, commits):
    groups = {"feat": "Features", "fix": "Fixes"}
    lines = [f"## {version}"]
    for kind, title in groups.items():
        items = [c.split(": ", 1)[1] for c in commits if c.split(":")[0].rstrip("!").startswith(kind)]
        if items:
            lines += [f"### {title}"] + [f"- {i}" for i in items]
    return "\n".join(lines)

print(bump("1.4.2", ["fix: rounding", "docs: typo"]))
print(bump("1.4.2", ["fix: rounding", "feat: coupons"]))
print(bump("1.4.2", ["feat!: new totals API", "feat: coupons"]))
print(bump("1.4.2", ["docs: readme", "chore: bump ci"]))
order = ["1.10.0", "1.2.0", "1.2.0-rc.1", "1.2.0-beta.2", "1.2.0-beta.11", "1.9.9"]
print(sorted(order, key=sort_key))
print("as text:", sorted(order))
print(changelog("1.5.0", ["feat: coupons", "fix: rounding", "docs: readme"]))
```

```text
1.4.3
1.5.0
2.0.0
1.4.2
['1.2.0-beta.2', '1.2.0-beta.11', '1.2.0-rc.1', '1.2.0', '1.9.9', '1.10.0']
as text: ['1.10.0', '1.2.0', '1.2.0-beta.11', '1.2.0-beta.2', '1.2.0-rc.1', '1.9.9']
## 1.5.0
### Features
- coupons
### Fixes
- rounding
```

### Walkthrough

- Versions: a fix gives `1.4.3`, adding a feature gives `1.5.0`, an incompatible change gives `2.0.0` (the highest part wins) and only documentation and `chore` leave `1.4.2` and there is nothing to release. When a higher number rises lower ones are reset.
- Sorting: as strings `1.10.0` would come before `1.2.0` and prereleases after the final one. By the SemVer rules numbers are compared as numbers (`1.2.0` < `1.9.9` < `1.10.0`), `beta.2` < `beta.11` < `rc.1` and all of them are before `1.2.0`.
- The changelog is built from the same messages: `docs` did not get into the list because it does not affect the user. The Conventional Commits format makes history machine-readable and a release can be automated.

## When to use what

| Approach | Suits | Does not suit, better |
|---|---|---|
| SemVer | libraries and APIs that have consumers | an application with a release date: CalVer (`2026.12`) |
| Conventional Commits | automatic versions and a changelog | a team is not ready to follow the format: a manual changelog |
| a release by a tag | a clear release point and repeat by the tag | continuous deployment of every build |
| prerelease labels (`-rc.1`) | checking a candidate by users | an internal service with one consumer |

Comparison: SemVer promises compatibility within MAJOR but the decision about what is incompatible is made by a person. Calendar versioning (CalVer) is convenient for applications where the date matters. What and when to roll out to environments is in [deployment strategies](../11-deployment-strategies/basics.en.md).

## Try it yourself

1. Call `bump("1.4.2", ["fix!: drop old field"])`. Which version results?
2. What does `bump("0.9.0", ["feat: a"])` give and why are `0.x` versions special?
3. Why is `sorted(["1.10.0", "1.2.0"])` as strings wrong?

<details>
<summary>Answers</summary>

1. `2.0.0`: an exclamation mark after the type means an incompatible change no matter that the type is `fix`.
2. `0.10.0`. Formally before `1.0.0` the API is considered unstable and any change may break compatibility so many projects do not follow the scheme strictly.
3. Strings are compared character by character: `"1.1"` is less than `"1.2"` and `1.10.0` ends up before `1.2.0`. Versions are parsed into numbers.

</details>

## Summary

- SemVer: MAJOR is incompatible, MINOR is a new feature, PATCH is a fix.
- Conventional Commits make the type of change readable for a machine and allow choosing the version automatically.
- Versions are compared by numbers and prerelease labels go before the final release.
- A tag starts the release workflow that builds artifacts and creates a GitHub Release.

**Next:** the version is ready; how to safely deliver it to users without stopping the service is in the module [Deployment strategies](../11-deployment-strategies/basics.en.md).

## Related materials

- [Advanced theory](advanced.en.md): release-please, publishing to PyPI, manual releases
- [02 · Git for CI/CD](../02-git-workflows/overview.en.md) — tags and branches
- [08 · Containers in CI](../08-containers-in-ci/basics.en.md) — image tags from versions

## Sources

- [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [GitHub CLI: gh release create](https://cli.github.com/manual/gh_release_create)
- [GitHub Docs: Using GitHub CLI in workflows](https://docs.github.com/en/actions/using-workflows/using-github-cli-in-workflows)
