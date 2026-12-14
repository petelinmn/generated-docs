---
title: "GitHub CLI (gh)"
lang: ru
track: cicd
kind: library
doc: overview
slug: gh
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, github-cli, github-actions, automation, rest-api]
versions: "GitHub CLI 2.106.1"
status: draft
updated: 2026-12-07
---

# GitHub CLI (gh)

🌐 **Русский** · [English](overview.en.md)

> Официальный клиент командной строки GitHub: pull request, запуски workflow, релизы, секреты и любые вызовы API из терминала и скриптов.

## Коротко

`gh` делает то же, что веб-интерфейс, но из скриптов: у команд есть `--json`, `--jq` и коды возврата, а `gh api` даёт доступ к любому REST и GraphQL методу. В GitHub Actions он уже установлен и берёт токен из `GH_TOKEN`. Примеры `gh api` выполнены версией 2.106.1 против локальной заглушки API, а не настоящего GitHub; команды, меняющие репозиторий, не запускались.

## Ключевые идеи

- Одна команда на задачу, репозиторий берётся из git remote.
- `--json` и `--jq` вместо разбора текста.
- `gh api` закрывает всё, для чего нет команды.
- В Actions нужен `GH_TOKEN` и минимальные `permissions`.
- Коды возврата: 0, 1, 2 (отмена), 4 (нужен вход).

## Минимальный пример

```bash
gh auth login
gh pr create --fill
gh pr checks --watch
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Операции GitHub из терминала и скриптов | gh |
| Коммиты, ветки, история | git |
| Сложная интеграция в приложении | SDK Octokit |
| Проверить workflow до пуша | [actionlint](../actionlint/overview.ru.md), [act](../act/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вход, pull request, запуски workflow |
| [2. Продвинутая теория](advanced.ru.md) | gh api, форматирование, скрипты и использование в Actions |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd gh level 5` |
| 6. Тесты | пока не создан — `/learn cicd gh level 6` |

## Связанные материалы

- [02 · Git workflows](../../modules/02-git-workflows/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [10 · Релизы и версии](../../modules/10-releases-and-versioning/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [act](../../tools/act/overview.ru.md)
- [Git: удалённые репозитории](../../../git/modules/03-remotes/overview.ru.md)
