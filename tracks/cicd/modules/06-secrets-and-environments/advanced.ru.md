---
title: "Секреты и окружения: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 06-secrets-and-environments
part: 1
tags: [github-actions,secrets,environments,github-token,permissions,deployment]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Секреты и окружения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Пределы маскирования

Runner заменяет в выводе точные значения секретов текущего job на `***`. Всё, что получено из секрета преобразованием, маскироваться не будет: base64 и другие кодировки, URL-кодирование, часть строки, JSON с секретом внутри. Документация прямо говорит: маскирование не гарантировано, а структурированные данные (JSON, XML, YAML) в качестве значения секрета лучше не использовать.

Производное значение маскируют вручную **до** первого вывода:

```yaml
name: Mask
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - name: Mask a derived value
        env:
          API_TOKEN: ${{ secrets.API_TOKEN }}
        run: |
          ENCODED=$(printf %s "$API_TOKEN" | base64)
          echo "::add-mask::$ENCODED"
          echo "base64: $ENCODED"
```

```console
$ act workflow_dispatch -W .github/workflows/mask.yml --secret API_TOKEN=s3cr3t-value
[Mask/demo]   | base64: ***
```

Сравните с `base64: czNjcjN0LXZhbHVl` из [основ](basics.ru.md#секреты-и-переменные): тот же вывод, но после `::add-mask::`.

## Секреты в условиях

```yaml
name: Bad
on: workflow_dispatch
permissions:
  content: read
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - if: secrets.API_TOKEN != ''
        run: echo "deploying"
```

```console
$ actionlint .github/workflows/bad.yml
.github/workflows/bad.yml:4:3: unknown permission scope "content". all available permission scopes are "actions", "artifact-metadata", "attestations", "checks", "contents", "deployments", "discussions", "id-token", "issues", "models", "packages", "pages", "pull-requests", "repository-projects", "security-events", "statuses" [permissions]
  |
4 |   content: read
  |   ^~~~~~~~
.github/workflows/bad.yml:9:13: context "secrets" is not allowed here. available contexts are "env", "github", "inputs", "job", "matrix", "needs", "runner", "steps", "strategy", "vars". see https://docs.github.com/en/actions/learn-github-actions/contexts#context-availability for more details [expression]
  |
9 |       - if: secrets.API_TOKEN != ''
  |             ^~~~~~~~~~~~~~~~~
```

- `secrets` нельзя использовать в `if`: в `steps.if` доступны `env`, `github`, `inputs`, `job`, `matrix`, `needs`, `runner`, `steps`, `strategy`, `vars`.
- Обход — флаг в `env` job: `HAS_TOKEN: ${{ secrets.API_TOKEN != '' }}` и `if: env.HAS_TOKEN == 'true'` (пример в [основах](basics.ru.md#секреты-и-переменные)).
- Опечатку `content` вместо `contents` GitHub тоже не пропустит, но узнаете вы об этом только после push; actionlint находит её локально.

## Права GITHUB_TOKEN

```yaml
name: Release
on:
  push:
    tags: ["v*"]
permissions:
  contents: read
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: echo "tests"
  release:
    needs: test
    runs-on: ubuntu-latest
    permissions:
      contents: write
    environment:
      name: production
      url: https://example.com
    steps:
      - uses: actions/checkout@v7
      - env:
          GH_TOKEN: ${{ github.token }}
        run: gh release create "$GITHUB_REF_NAME" --generate-notes
```

- `permissions` на уровне workflow — значение для всех jobs; на уровне job — перекрывает его.
- Указали хотя бы одно право — все остальные становятся `none`. `permissions: {}` отключает всё.
- Сокращения: `read-all`, `write-all`.
- Job `test` получает только `contents: read`, право на запись есть лишь у job `release`, и только после прохождения правил окружения `production`.
- Без `permissions` права берутся из настроек репозитория или организации: permissive (чтение и запись везде) или restricted (только чтение `contents` и `packages`).

| Право | Что разрешает (примеры) |
|---|---|
| `contents` | читать код; `write` — push, теги, релизы |
| `pull-requests` | комментарии и метки PR |
| `issues` | issues и комментарии к ним |
| `packages` | GitHub Packages, в том числе GHCR |
| `actions` | запуски workflow, кэши, артефакты |
| `checks`, `statuses` | проверки и статусы коммитов |
| `deployments` | развёртывания |
| `id-token` | только `write`/`none`: OIDC-токен для облака (модуль 14) |
| `attestations`, `security-events`, `pages`, `discussions`, `models`, … | соответствующие API |

## Защита окружений

| Правило | Детали |
|---|---|
| Required reviewers | до 6 пользователей или команд; хватает одного одобрения; можно запретить одобрять свой же запуск (prevent self-review) |
| Wait timer | от 1 до 43 200 минут (30 дней); ожидание не тарифицируется |
| Deployment branches and tags | без ограничений, только защищённые ветки или выбранные шаблоны веток и тегов |
| Custom protection rules | внешние проверки через GitHub Apps |
| Обход администраторами | по умолчанию администраторы могут обходить правила; это можно запретить |

- Все правила должны пройти, **прежде чем** job уйдёт на раннер; секреты окружения до этого недоступны.
- Отклонённый job завершается неудачей.
- История развёртываний по окружениям видна на странице репозитория.

## Форки, Dependabot и reusable workflows

| Ситуация | Секреты | `GITHUB_TOKEN` |
|---|---|---|
| `pull_request` из ветки того же репозитория | есть | обычные права |
| `pull_request` из форка | нет (кроме `GITHUB_TOKEN`) | только чтение |
| События Dependabot | нет (есть отдельные секреты Dependabot) | только чтение |
| Reusable workflow | только переданные явно или через `secrets: inherit` | права вызывающего, можно сузить |

`pull_request_target` выполняется в контексте базовой ветки **с секретами** — опасный триггер, разбирается в [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Команды workflow и `::add-mask::`: [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#команды-workflow)
- Очередь развёртываний: [05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md#concurrency)

## Источники

- [GitHub Docs: Using secrets — limits and redaction](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/use-secrets)
- [GitHub Docs: Workflow syntax — permissions](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#permissions)
- [GitHub Docs: Deployments and environments](https://docs.github.com/en/actions/reference/workflows-and-actions/deployments-and-environments)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
