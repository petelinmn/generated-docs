---
title: "Автоматические релизы: экспертная теория"
lang: ru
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

# Автоматические релизы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Откуда берётся версия

```console
$ git describe --tags
v1.0.0-2-g…
$ git log v1.0.0..HEAD --format=%s
fix: b
feat: a
```

Всё после последнего тега релиза входит в следующий. Поэтому в CI нужны полная история и теги: при мелком клоне инструмент не увидит прошлый релиз.

## Публикация после релиза

Тег и релиз, созданные с `GITHUB_TOKEN`, не запускают workflow с `on: push: tags` или `on: release`. Надёжный вариант — продолжить в том же запуске:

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

- Права на запись есть только у job релиза.
- `concurrency` не даёт двум релизам идти одновременно.
- Если релиза не было, `version` пуста и `publish` пропускается.
- Другой путь — токен GitHub App: события от него запускают workflow.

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

release-please не выпускает сразу: он держит открытым release pull request с новой версией и changelog, а релиз создаётся после его слияния. Это даёт точку контроля. Настройки репозитория должны разрешать Actions создавать pull request.

## Граничные случаи

- Защищённая `main` не даст боту закоммитить `CHANGELOG.md`; проще хранить заметки только в релизе.
- Удалять и переставлять опубликованный тег нельзя: выпустите исправляющую версию.
- Откат делается новым коммитом `fix` или `revert`, а не удалением релиза.
- До `1.0.0` semantic-release не ведёт разработку: первая версия — `1.0.0`.
- Сторонние плагины получают токен записи: проверяйте и закрепляйте их версии через lock-файл.
- Современные выпуски semantic-release требуют свежего Node.js: 26.0 уже не запускается на Node 24, поэтому закрепляйте мажорную версию.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Какой будет первая версия?</summary>

`1.0.0`.

→ [основы](basics.ru.md#первый-релиз)

</details>

<details><summary>2. `fix` и `feat` вместе — что выйдет?</summary>

Minor.

→ [основы](basics.ru.md#следующий-релиз)

</details>

<details><summary>3. Даёт ли `feat!:` major по умолчанию?</summary>

Нет.

→ [продвинутая](advanced.ru.md#правила-пресета-по-умолчанию)

</details>

<details><summary>4. Что выпускает ветка вне `branches`?</summary>

Ничего.

→ [продвинутая](advanced.ru.md#ветки-предрелизов)

</details>

<details><summary>5. Почему проверяют название PR?</summary>

Оно станет сообщением при squash.

→ [продвинутая](advanced.ru.md#проверка-заголовка-pull-request)

</details>

<details><summary>6. Зачем `fetch-depth: 0`?</summary>

Нужны история и теги.

→ [эксперт](expert.ru.md#откуда-берётся-версия)

</details>

<details><summary>7. Запустит ли созданный тег другой workflow?</summary>

Нет, при `GITHUB_TOKEN`.

→ [эксперт](expert.ru.md#публикация-после-релиза)

</details>

<details><summary>8. Чем отличается release-please?</summary>

Релиз после слияния release PR.

→ [эксперт](expert.ru.md#release-please)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
