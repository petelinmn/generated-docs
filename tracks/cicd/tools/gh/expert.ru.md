---
title: "GitHub CLI (gh): экспертная теория"
lang: ru
track: cicd
kind: library
doc: expert
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## gh в GitHub Actions

```yaml
permissions:
  contents: read
  pull-requests: write
steps:
  - uses: actions/checkout@v7
  - run: gh pr comment "$PR" --body "Build finished"
    env:
      GH_TOKEN: ${{ github.token }}
      PR: ${{ github.event.pull_request.number }}
```

- Права `GITHUB_TOKEN` задаются в `permissions`; перечисленные вы получаете, остальные становятся `none`.
- События, созданные с `GITHUB_TOKEN`, не запускают новые workflow (кроме `workflow_dispatch` и `repository_dispatch`).
- Для доступа к другим репозиториям нужен токен GitHub App или fine-grained token.
- Значения из события передавайте через `env`, а не подстановкой в `run`.

## Секреты и переменные

```bash
gh secret set API_KEY < key.txt
gh secret set -f .env.ci --env staging
gh variable set REGION --body eu-west-1
gh secret list
```

Без `--body` значение читается из stdin и не остаётся в истории shell. Прочитать значение секрета обратно нельзя.

## Релизы и аттестации

```bash
gh release create v1.2.0 dist/* --verify-tag --generate-notes
gh release download v1.2.0 --pattern '*.tar.gz'
gh attestation verify app.tar.gz --repo OWNER/REPO
```

`--verify-tag` прерывает команду, если тега нет в удалённом репозитории; без него тег может быть создан автоматически. `attestation verify` подтверждает происхождение артефакта; `--signer-workflow` сужает проверку до конкретного workflow.

## Переменные окружения для скриптов

| Переменная | Назначение |
|---|---|
| `GH_TOKEN`, `GITHUB_TOKEN` | токен для github.com, в этом порядке |
| `GH_ENTERPRISE_TOKEN` | токен для GitHub Enterprise Server |
| `GH_HOST` | хост по умолчанию |
| `GH_REPO` | репозиторий `[HOST/]OWNER/REPO` |
| `GH_DEBUG=api` | показать HTTP-обмен |
| `GH_PAGER` | программа постраничного вывода |
| `NO_COLOR` | без цвета |

Вывод `GH_DEBUG` может содержать чувствительные данные: не публикуйте его.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что означает код 4?</summary>

Нужна аутентификация.

→ [основы](basics.ru.md#вход)

</details>

<details><summary>2. Зачем `--exit-status`?</summary>

Чтобы провал запуска дал ненулевой код.

→ [основы](basics.ru.md#запуски-workflow)

</details>

<details><summary>3. Что вернёт запрос без `--paginate`?</summary>

Только первую страницу.

→ [продвинутая](advanced.ru.md#постраничные-ответы)

</details>

<details><summary>4. Чем `-f` отличается от `-F`?</summary>

`-F` преобразует типы и читает файлы.

→ [продвинутая](advanced.ru.md#поля-и-методы)

</details>

<details><summary>5. Что нужно `gh` в Actions?</summary>

`GH_TOKEN` и подходящие `permissions`.

→ [эксперт](expert.ru.md#gh-в-github-actions)

</details>

<details><summary>6. Запустит ли тег, созданный с `GITHUB_TOKEN`, другой workflow?</summary>

Нет.

→ [эксперт](expert.ru.md#gh-в-github-actions)

</details>

<details><summary>7. Можно ли прочитать секрет?</summary>

Нет.

→ [эксперт](expert.ru.md#секреты-и-переменные)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [10 · Релизы и версии](../../modules/10-releases-and-versioning/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [act](../../tools/act/overview.ru.md)

## Источники

- [GitHub CLI manual](https://cli.github.com/manual/)
- [gh api](https://cli.github.com/manual/gh_api)
- [Using GitHub CLI in workflows](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-github-cli)
- [Automatic token authentication](https://docs.github.com/en/actions/concepts/security/github_token)
