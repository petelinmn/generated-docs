---
title: "Exercises: Releases and versioning"
lang: en
track: cicd
kind: module
doc: exercises
slug: 10-releases-and-versioning
part: 2
tags: [ci,cd,releases,semver,conventional-commits,changelog,release-please,trusted-publishing]
versions: "GitHub Actions, SemVer 2.0.0, Conventional Commits 1.0.0, release-please-action@v5, gh CLI, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Exercises: Releases and versioning

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 A tag release

**Task:** a workflow that, on a `vX.Y.Z` tag, checks that it matches the version in `pyproject.toml`, builds the package and creates a GitHub Release with files and automatic release notes. Write access only for the release job.

**Expected result:** with tag `v1.5.0` and version `1.4.2` — `::error::tag v1.5.0 does not match version 1.4.2`; after the fix — `Successfully built learn_calc-1.5.0…`.

<details><summary>Hint</summary>

`tomllib`, `$GITHUB_REF_NAME`, an artifact between jobs, `gh release create --generate-notes --verify-tag`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. 🟡 A changelog from commits

**Task:** a script that prints a Markdown changelog section from the commits since the previous tag: "⚠ BREAKING CHANGES", "Features", "Bug Fixes", with the scope in bold and a short SHA. Other types are skipped.

**Expected result:** for the history from the basic theory — Features (`**cli:** add --json flag`) and Bug Fixes sections.

<details><summary>Hint</summary>

`git log v1.4.2..HEAD --format=%h%x1f%B%x00`, a regular expression for the header.

</details>

<details><summary>Solution</summary>

```python
"""Print a Markdown changelog section from Conventional Commits since the last tag."""
import re
import subprocess
import sys

HEADER = re.compile(r"^(?P<type>\w+)(?:\((?P<scope>[^)]*)\))?(?P<bang>!)?: (?P<desc>.+)$")
SECTIONS = {"breaking": "⚠ BREAKING CHANGES", "feat": "Features", "fix": "Bug Fixes"}


def git(*args):
    return subprocess.run(["git", *args], check=True, capture_output=True, text=True).stdout


def changelog(version, records):
    groups = {key: [] for key in SECTIONS}
    for sha, msg in records:
        header, _, body = msg.partition("\n")
        m = HEADER.match(header)
        if not m:
            continue
        scope = f"**{m['scope']}:** " if m["scope"] else ""
        line = f"- {scope}{m['desc']} ({sha})"
        if m["bang"] or re.search(r"^BREAKING[ -]CHANGE: ", body, re.M):
            groups["breaking"].append(line)
        if m["type"] in groups:
            groups[m["type"]].append(line)
    out = [f"## {version}"]
    for key, title in SECTIONS.items():
        if groups[key]:
            out += ["", f"### {title}", "", *groups[key]]
    return "\n".join(out)


if __name__ == "__main__":
    last = git("describe", "--tags", "--abbrev=0").strip()
    log = git("log", f"{last}..HEAD", "--format=%h%x1f%B%x00")
    records = [tuple(r.strip().split("\x1f", 1)) for r in log.split("\x00") if r.strip()]
    print(changelog(sys.argv[1], records))
```

```console
$ python scripts/changelog.py 1.5.0
## 1.5.0

### Features

- **cli:** add --json flag (f2078e0)

### Bug Fixes

- handle negative zero (38ca1a1)
```

</details>

## 3. 🟡 A release by button

**Task:** a workflow with `workflow_dispatch`: inputs `version` (a string) and `prerelease` (a boolean). Check that the version is semver without `v` and create a release with tag `v<version>`.

**Expected result:** `1.6.0` and `1.6.0-rc.1` pass; `01.6.0`, `1.6`, `v1.6.0` — `::error::not a semver`.

<details><summary>Hint</summary>

Inputs through `env`; a regular expression in `[[ =~ ]]`; an array of flags for `gh`.

</details>

<details><summary>Solution</summary>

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

</details>

## 4. 🔴 Release-please and PyPI

**Task:** set up release-please for a Python package and publishing to PyPI via trusted publishing only in the run that created the release. Publish permissions only for the publish job, with the `pypi` environment.

**Expected result:** no actionlint findings; the `publish` job has an `if` on `release_created` and `id-token: write`.

<details><summary>Hint</summary>

Step outputs → job outputs → `needs.<job>.outputs`; checkout by `tag_name`.

</details>

<details><summary>Solution</summary>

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

</details>
