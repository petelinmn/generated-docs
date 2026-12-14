---
title: "Автоматические релизы: базовая теория"
lang: ru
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

# Автоматические релизы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение: писать коммиты по соглашению и запускать semantic-release после слияния в `main`.

## Формат сообщения

```text
type(optional-scope): short description

optional body

BREAKING CHANGE: what breaks
```

`fix` — исправление, `feat` — новая возможность, остальные типы (`docs`, `chore`, `ci`, …) релиза сами по себе не вызывают.

## Первый релиз

```console
$ npx semantic-release --dry-run --no-ci
No git tag version found on branch main
The release type for the commit is patch
There is no previous release, the next release version is 1.0.0
Skip v1.0.0 tag creation in dry-run mode
```

Без тегов первая версия — `1.0.0`, даже если в истории только `fix`.

## Следующий релиз

Коммиты после `v1.0.0`: `fix: handle empty input`, `feat(export): add CSV export`, `docs: describe export`.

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

Побеждает самое значимое изменение. `--dry-run` ничего не создаёт и не публикует.

## Workflow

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

Без конфигурации semantic-release использует набор плагинов по умолчанию, включая публикацию в npm: для не-npm проекта задайте `plugins` явно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [10 · Релизы и версии](../../modules/10-releases-and-versioning/overview.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)
- [GitHub CLI](../../tools/gh/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [semantic-release documentation](https://semantic-release.org/)
- [commit-analyzer](https://github.com/semantic-release/commit-analyzer/blob/master/README.md)
- [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/)
- [release-please-action](https://github.com/googleapis/release-please-action/blob/v5/README.md)
- [Triggering a workflow](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/trigger-a-workflow)
