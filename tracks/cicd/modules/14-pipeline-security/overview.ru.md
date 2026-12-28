---
title: "Безопасность конвейера"
lang: ru
track: cicd
kind: module
doc: overview
slug: 14-pipeline-security
part: 3
levels: [1, 2, 3, 4]
tags: [ci,security,github-actions,script-injection,oidc,pull-request-target,sha-pinning,least-privilege]
versions: "GitHub Actions, actions/checkout v7.0.1, aws-actions/configure-aws-credentials@v6, actionlint 1.7.12, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Безопасность конвейера

🌐 **Русский** · [English](overview.en.md)

> Конвейер имеет доступ к коду, секретам и production — это цель атаки. Как не дать выполнить чужой код с вашими правами.

## Коротко

Главные угрозы для CI: **инъекция** недоверенных данных (заголовок PR, имя ветки) в скрипт, **чужой код с вашими секретами** (`pull_request_target`, `workflow_run`), **подменённая зависимость** (action по изменяемому тегу) и **долгоживущие ключи** в секретах. Защита — данные через `env`, минимальные права токена, actions по SHA, OIDC вместо ключей и осторожность с триггерами, которые дают права коду из форков.

## Ключевые идеи

- `${{ … }}` в `run` — подстановка текста, а не параметр: недоверенное значение передают через `env`.
- `permissions: {}` по умолчанию, нужные права — каждому job отдельно.
- Actions — по полному SHA коммита с комментарием версии.
- PR из форка не получает секретов при `pull_request`; `pull_request_target` их даёт — не запускайте в нём код из PR.
- OIDC: короткоживущий токен вместо ключа облака; доверие — по точному `sub`.
- Линтеры (actionlint, zizmor) ловят часть ошибок до слияния.

## Минимальный пример

```yaml
name: Greet PR
on: pull_request
permissions:
  contents: read
jobs:
  vulnerable:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: ${{ github.event.pull_request.title }}"
  safe:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "Thanks for the PR: $TITLE"
        env:
          TITLE: ${{ github.event.pull_request.title }}
```

Job `vulnerable` выполнит команды из заголовка PR, `safe` — просто напечатает его. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

Нужно всегда, когда у конвейера есть хоть что-то ценное: секреты, право записи в репозиторий, доступ к облаку или реестру. Особенно — в публичных репозиториях, где PR может открыть кто угодно.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | инъекции в `run`, минимальные права, закрепление по SHA, секреты и форки |
| [2. Продвинутая теория](advanced.ru.md) | OIDC вместо ключей, доверительные политики, `pull_request_target` и `workflow_run`, persist-credentials, политики организации |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 14-pipeline-security level 5` |
| 6. Тесты | пока не создан — `/learn cicd 14-pipeline-security level 6` |

## Связанные материалы

- Раньше: [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md), [13 · GitOps в конвейере](../13-gitops/overview.ru.md)
- Публикация без токенов: [10 · Релизы и версии](../10-releases-and-versioning/advanced.ru.md#публикация-в-pypi-без-токена)
- Безопасность образов: [Docker: углублённая безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md)
- Архитектура: [System design: архитектура безопасности](../../../system-design/modules/15-security-architecture/overview.ru.md)
- Дальше: [15 · Цепочка поставок](../15-supply-chain/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Preview-окружение для pull request](../../recipes/preview-environments/overview.ru.md)
- [Облака: безопасность](../../../cloud/modules/14-security/overview.ru.md)
- Как работает подпись артефактов: [цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md)
- Секреты и ключи: [управление ключами](../../../cryptography/modules/10-key-management/overview.ru.md)
