---
title: "Основы GitHub Actions: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Основы GitHub Actions: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Где живут workflow

- Файлы `.github/workflows/*.yml` (или `.yaml`) в репозитории; каждый файл — отдельный workflow.
- GitHub читает workflow из коммита, на котором произошло событие. Ручной запуск (`workflow_dispatch`) и расписание (`schedule`) работают, только когда файл есть в ветке по умолчанию.
- Результаты — на вкладке **Actions** репозитория и в виде проверок у коммита и PR.

## Структура workflow

```yaml
name: Hello
on:
  push:
    branches: [main]
  workflow_dispatch:
    inputs:
      who:
        description: Who to greet
        type: string
        default: world
jobs:
  greet:
    runs-on: ubuntu-latest
    steps:
      - name: Greet
        env:
          WHO: ${{ inputs.who }}
        run: echo "Hello, ${WHO:-push}!"
      - name: Show context
        run: |
          echo "event=$GITHUB_EVENT_NAME ref=$GITHUB_REF_NAME"
          echo "os=$RUNNER_OS ci=$CI"
```

| Ключ | Смысл |
|---|---|
| `name` | имя workflow в интерфейсе |
| `on` | события-триггеры и их фильтры |
| `jobs.<id>` | задача; `greet` — её идентификатор |
| `runs-on` | метка раннера |
| `steps` | шаги по порядку; `name` — подпись в логе |
| `env` | переменные окружения шага, job или workflow |
| `${{ … }}` | выражение, вычисляется до запуска шага |

```console
$ act push -W .github/workflows/hello.yml
[Hello/greet]   | Hello, push!
[Hello/greet]   ✅  Success - Main Greet
[Hello/greet]   | event=push ref=main
[Hello/greet]   | os=Linux ci=true
[Hello/greet]   ✅  Success - Main Show context
[Hello/greet] 🏁  Job succeeded
$ act workflow_dispatch -W .github/workflows/hello.yml --input who=Ann
[Hello/greet]   | Hello, Ann!
[Hello/greet]   | event=workflow_dispatch ref=main
[Hello/greet]   | os=Linux ci=true
[Hello/greet] 🏁  Job succeeded
```

Значение `inputs.who` передано в шаг через `env`, а не подставлено прямо в скрипт: так безопаснее (подробно — в [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)).

## События

| Событие | Когда | Частые фильтры |
|---|---|---|
| `push` | push в ветку или тег | `branches`, `tags`, `paths` |
| `pull_request` | действия с PR: по умолчанию `opened`, `synchronize`, `reopened` | `branches` (целевые), `paths`, `types` |
| `workflow_dispatch` | ручной запуск из интерфейса, CLI или API | `inputs` |
| `schedule` | по cron в UTC (можно задать `timezone`), не чаще раза в 5 минут | — |
| `release`, `issues`, `workflow_run`, … | другие события GitHub | `types` |

```yaml
on:
  push:
    branches: [main]
    paths: ["src/**", "tests/**"]
  schedule:
    - cron: "0 3 * * 1-5"   # 03:00 UTC on weekdays
```

## Jobs, steps и раннеры

- Jobs workflow по умолчанию выполняются **параллельно**, каждый на своей чистой машине.
- Шаги одного job выполняются **по очереди** на одной машине и видят общую рабочую папку `$GITHUB_WORKSPACE`.
- Раннер выбирается меткой `runs-on`:

| Метка | Что это |
|---|---|
| `ubuntu-latest` | последний стабильный образ Ubuntu (сейчас 24.04) |
| `ubuntu-24.04`, `ubuntu-22.04`, `ubuntu-26.04` | конкретная версия Ubuntu x64 |
| `ubuntu-24.04-arm` | Ubuntu на arm64 |
| `windows-latest`, `macos-latest` | Windows и macOS |
| `ubuntu-slim` | облегчённый раннер на 1 vCPU (лимит job — 15 минут) |
| `self-hosted` и свои метки | ваши машины |

Для публичных репозиториев стандартные раннеры GitHub бесплатны и без лимита минут.

## Готовые actions

`uses: владелец/репозиторий@версия` подключает готовое действие:

| Action | Назначение |
|---|---|
| `actions/checkout@v7` | получить код репозитория |
| `actions/setup-python@v7`, `setup-node@v7`, `setup-dotnet@v6` | установить нужную версию языка |
| `actions/cache@v6` | кэш зависимостей между запусками |
| `actions/upload-artifact@v7`, `download-artifact@v8` | артефакты между jobs и для скачивания |

Параметры передаются через `with:`. Без `checkout` рабочая папка пуста — кода репозитория там нет.

## Логи и статус

- Каждый шаг — раскрываемый блок лога; упавший шаг подсвечен.
- Итог job публикуется как **проверка** (check) у коммита и PR — на неё ссылаются обязательные проверки ([02 · Git для CI/CD](../02-git-workflows/advanced.ru.md#защита-веток)).
- Упавший запуск можно перезапустить целиком или только упавшие jobs.

## Типичные ошибки новичков

- ❌ Забыть `actions/checkout` → ✅ первый шаг почти любого job.
- ❌ Ждать, что файл из job A появится в job B → ✅ артефакты или `outputs`.
- ❌ Положить workflow не в `.github/workflows/` → ✅ GitHub его просто не увидит.
- ❌ `workflow_dispatch` в ветке фичи и кнопки нет → ✅ файл должен быть в ветке по умолчанию.
- ❌ Ошибки отступов YAML → ✅ actionlint перед коммитом.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)

## Источники

- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Docs: Events that trigger workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows)
- [GitHub Docs: GitHub-hosted runners](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)
- [GitHub Docs: Billing for GitHub Actions](https://docs.github.com/en/billing/concepts/product-billing/github-actions)
