---
title: "Упражнения: Релизы и версии"
lang: ru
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

# Упражнения: Релизы и версии

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Релиз по тегу

**Задача:** workflow, который на тег `vX.Y.Z` проверяет совпадение с версией в `pyproject.toml`, собирает пакет и создаёт GitHub Release с файлами и автоматическими release notes. Права на запись — только у job релиза.

**Ожидаемый результат:** с тегом `v1.5.0` и версией `1.4.2` — `::error::tag v1.5.0 does not match version 1.4.2`; после исправления — `Successfully built learn_calc-1.5.0…`.

<details><summary>Подсказка</summary>

`tomllib`, `$GITHUB_REF_NAME`, артефакт между jobs, `gh release create --generate-notes --verify-tag`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Changelog из коммитов

**Задача:** скрипт, который печатает раздел changelog в Markdown по коммитам с прошлого тега: «⚠ BREAKING CHANGES», «Features», «Bug Fixes», с областью жирным и коротким SHA. Остальные типы пропускаются.

**Ожидаемый результат:** для истории из базовой теории — разделы Features (`**cli:** add --json flag`) и Bug Fixes.

<details><summary>Подсказка</summary>

`git log v1.4.2..HEAD --format=%h%x1f%B%x00`, регулярное выражение для заголовка.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Релиз по кнопке

**Задача:** workflow с `workflow_dispatch`: входы `version` (строка) и `prerelease` (boolean). Проверить, что версия — semver без `v`, и создать релиз с тегом `v<version>`.

**Ожидаемый результат:** `1.6.0` и `1.6.0-rc.1` проходят; `01.6.0`, `1.6`, `v1.6.0` — `::error::not a semver`.

<details><summary>Подсказка</summary>

Входы — через `env`; регулярное выражение в `[[ =~ ]]`; массив флагов для `gh`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Release-please и PyPI

**Задача:** настройте release-please для Python-пакета и публикацию в PyPI через trusted publishing только в запуске, который создал релиз. Права публикации — только у job публикации, с окружением `pypi`.

**Ожидаемый результат:** actionlint без замечаний; job `publish` имеет `if` по `release_created` и `id-token: write`.

<details><summary>Подсказка</summary>

Выходы step → выходы job → `needs.<job>.outputs`; checkout по `tag_name`.

</details>

<details><summary>Решение</summary>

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
