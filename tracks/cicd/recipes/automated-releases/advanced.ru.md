---
title: "Автоматические релизы: продвинутая теория"
lang: ru
track: cicd
kind: recipe
doc: advanced
slug: automated-releases
part: 2
tags: [cicd, releases, semantic-versioning, conventional-commits, changelog, github-actions]
versions: "semantic-release 25.0.9, Node.js 24, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# Автоматические релизы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Правила пресета по умолчанию

Использованная конфигурация:

`.releaserc.json`:

```json
{
  "branches": [
    "main",
    {
      "name": "beta",
      "prerelease": true
    }
  ],
  "plugins": [
    "@semantic-release/commit-analyzer",
    "@semantic-release/release-notes-generator"
  ]
}
```

| Коммиты после `v1.0.0` | Следующая версия |
|---|---|
| `fix: …` | `1.0.1` |
| `perf: …` | `1.0.1` |
| `feat: …` | `1.1.0` |
| `fix: …` + `feat: …` | `1.1.0` |
| `docs: …`, `chore: …`, `refactor: …` | релиза нет |
| `update stuff` | релиза нет |
| `feat: …` + `BREAKING CHANGE:` в теле | `2.0.0` |
| `feat!: …` | релиза нет |

Последняя строка — ловушка: пресет по умолчанию (`angular`) не распознаёт заголовок с `!`, и несовместимое изменение не только не становится major, но и не выпускается вовсе.

## Пресет conventionalcommits

`.releaserc.json`:

```json
{
  "branches": [
    "main"
  ],
  "plugins": [
    [
      "@semantic-release/commit-analyzer",
      {
        "preset": "conventionalcommits"
      }
    ],
    [
      "@semantic-release/release-notes-generator",
      {
        "preset": "conventionalcommits"
      }
    ]
  ]
}
```

| Коммиты после `v1.0.0` | Следующая версия |
|---|---|
| `feat!: …` | `2.0.0` |
| `fix!: …` | `2.0.0` |
| `refactor!: …` | `2.0.0` |

Пресет требует пакета `conventional-changelog-conventionalcommits` в зависимостях. Следите за совместимостью: с semantic-release 25.0.9 мажорная версия 10 этого пакета падает на генерации заметок с сообщением `requires conventional-changelog-writer@9 or newer`; работает версия 9.

## Ветки предрелизов

Конфигурация объявляет `beta` веткой предрелиза. После `v1.1.0` в ней появился `feat`:

```console
$ git switch beta
$ npx semantic-release --dry-run --no-ci
The next release version is 1.2.0-beta.1
```

Ветка, не перечисленная в `branches`, ничего не выпускает:

```console
$ git switch feature/x
$ npx semantic-release --dry-run --no-ci
This test run was triggered on the branch feature/x, while semantic-release is configured to only publish from main, therefore a new version won’t be published.
```

## Проверка заголовка pull request

При squash-слиянии в `main` попадает один коммит, и его заголовок обычно берётся из названия pull request. Проверяйте название:

`.github/workflows/pr-title.yml`:

```yaml
name: pr-title
on:
  pull_request:
    types: [opened, edited, synchronize, reopened]
permissions: {}
jobs:
  check:
    runs-on: ubuntu-latest
    steps:
      - run: |
          pattern='^(feat|fix|perf|docs|style|refactor|test|build|ci|chore|revert)(\([a-z0-9-]+\))?!?: .+'
          [[ "$TITLE" =~ $pattern ]] || { echo "::error::title does not follow Conventional Commits"; exit 1; }
        env:
          TITLE: ${{ github.event.pull_request.title }}
```

Тот же шаблон локально:

```bash
pattern='^(feat|fix|perf|docs|style|refactor|test|build|ci|chore|revert)(\([a-z0-9-]+\))?!?: .+'
for title in "feat(api): add export" "Fix: bug" "fix!: drop v1" "update readme"; do
  if [[ "$title" =~ $pattern ]]; then echo "ok    $title"; else echo "bad   $title"; fi
done
```

```text
ok    feat(api): add export
bad   Fix: bug
ok    fix!: drop v1
bad   update readme
```

Шаблон пропускает `!`, поэтому вместе с ним используйте пресет conventionalcommits. Заголовок передан через `env`, а не подставлен в скрипт. В репозитории настройте, чтобы при squash использовалось именно название pull request: при одном коммите GitHub по умолчанию берёт сообщение коммита.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
