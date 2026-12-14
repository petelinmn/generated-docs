---
title: "GitHub CLI (gh): базовая теория"
lang: ru
track: cicd
kind: library
doc: basics
slug: gh
part: 2
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-08
---

# GitHub CLI (gh): базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Ставится из пакетного менеджера или из релизов `cli/cli`. Версия, по которой проверялись флаги:

## Вход

```console
$ gh --version
gh version 2.106.1
https://github.com/cli/cli/releases/tag/v2.106.1
```

`gh auth login` открывает вход через браузер и сохраняет токен в системном хранилище. В скриптах и CI вместо этого задают переменную `GH_TOKEN`: она имеет приоритет над сохранёнными данными. Без входа команда завершается с кодом 4:

```console
$ gh pr list -R cli/cli
To get started with GitHub CLI, please run:  gh auth login
Alternatively, populate the GH_TOKEN environment variable with a GitHub API authentication token.
$ echo $?
4
```

## Pull request

```bash
gh pr create --base main --title "Add export" --body-file pr.md --draft
gh pr view --web
gh pr checkout 42
gh pr checks --watch --fail-fast
gh pr review 42 --approve
gh pr merge 42 --squash --delete-branch --auto
```

`--auto` включает слияние после выполнения требований ветки. `--dry-run` у `pr create` может всё же выполнить push.

## Запуски workflow

```bash
gh workflow run deploy.yml --ref main -f environment=staging
gh run list --workflow=ci.yml --limit 5
gh run watch --exit-status
gh run view 123456 --log-failed
gh run rerun 123456 --failed --debug
```

`gh workflow run` требует триггера `workflow_dispatch`. Без `--exit-status` команда `run watch` не сообщает о провале кодом возврата — в скриптах это важно.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
