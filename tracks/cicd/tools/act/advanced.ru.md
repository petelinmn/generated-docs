---
title: "act: продвинутая теория"
lang: ru
track: cicd
kind: library
doc: advanced
slug: act
part: 2
tags: [cicd, act, github-actions, local-testing, docker]
versions: "act 0.2.99"
status: draft
updated: 2026-12-08
---

# act: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Секреты, переменные и ACT

`.github/workflows/deploy.yml`:

```yaml
on: push
jobs:
  deploy:
    runs-on: ubuntu-latest
    steps:
      - run: echo "token=$TOKEN region=$REGION var=${{ vars.STAGE }}"
        env:
          TOKEN: ${{ secrets.API_TOKEN }}
      - name: Publish
        if: ${{ !env.ACT }}
        run: echo "publishing"
      - name: Local only
        if: ${{ env.ACT }}
        run: echo "ACT=$ACT, publishing skipped"
```

```console
$ act push -s API_TOKEN=demo-not-a-secret --env REGION=eu --var STAGE=dev
[deploy.yml/deploy] ⭐ Run Set up job
[deploy.yml/deploy]   ✅  Success - Set up job
[deploy.yml/deploy] ⭐ Run Main echo "token=$TOKEN region=$REGION var=dev"
[deploy.yml/deploy]   | token=*** region=eu var=dev
[deploy.yml/deploy]   ✅  Success - Main echo "token=$TOKEN region=$REGION var=dev" [133.6067ms]
[deploy.yml/deploy] ⭐ Run Main Local only
[deploy.yml/deploy]   | ACT=true, publishing skipped
[deploy.yml/deploy]   ✅  Success - Main Local only [144.2693ms]
[deploy.yml/deploy] ⭐ Run Complete job
[deploy.yml/deploy]   ✅  Success - Complete job
[deploy.yml/deploy] 🏁  Job succeeded
```

Значение секрета в журнале заменено на `***`. Шаг публикации пропущен благодаря `if: ${{ !env.ACT }}`. Вместо флагов можно использовать файлы `.secrets`, `.vars`, `.env` — добавьте их в `.gitignore`. `-s NAME` без значения берёт его из окружения или спрашивает, и значение не попадает в историю shell.

## События и входы

`.github/workflows/event.yml`:

```yaml
on:
  pull_request:
  workflow_dispatch:
    inputs:
      name:
        type: string
        default: world
jobs:
  pr:
    if: github.event_name == 'pull_request'
    runs-on: ubuntu-latest
    steps:
      - run: echo "PR $NUMBER from $HEAD"
        env:
          NUMBER: ${{ github.event.pull_request.number }}
          HEAD: ${{ github.head_ref }}
  hello:
    if: github.event_name == 'workflow_dispatch'
    runs-on: ubuntu-latest
    steps:
      - run: echo "hello $WHO"
        env:
          WHO: ${{ inputs.name }}
```

`event.json`:

```json
{"pull_request": {"number": 7, "head": {"ref": "feature/x"}, "base": {"ref": "main"}}}
```

```console
$ act pull_request -e event.json
[event.yml/pr   ] ⭐ Run Set up job
[event.yml/pr   ]   ✅  Success - Set up job
[event.yml/pr   ] ⭐ Run Main echo "PR $NUMBER from $HEAD"
[event.yml/pr   ]   | PR 7 from feature/x
[event.yml/pr   ]   ✅  Success - Main echo "PR $NUMBER from $HEAD" [110.6347ms]
[event.yml/pr   ] ⭐ Run Complete job
[event.yml/pr   ]   ✅  Success - Complete job
[event.yml/pr   ] 🏁  Job succeeded
```

`github.head_ref` и номер берутся из переданного JSON. Ручной запуск с входом:

```console
$ act workflow_dispatch --input name=act
[event.yml/hello] ⭐ Run Set up job
[event.yml/hello]   ✅  Success - Set up job
[event.yml/hello] ⭐ Run Main echo "hello $WHO"
[event.yml/hello]   | hello act
[event.yml/hello]   ✅  Success - Main echo "hello $WHO" [138.1177ms]
[event.yml/hello] ⭐ Run Complete job
[event.yml/hello]   ✅  Success - Complete job
[event.yml/hello] 🏁  Job succeeded
```

## Упавший шаг

`.github/workflows/fail.yml`:

```yaml
on: push
jobs:
  t:
    runs-on: ubuntu-latest
    steps:
      - run: echo "before"
      - run: exit 3
      - run: echo "skipped"
      - if: failure()
        run: echo "collect logs"
```

```console
$ act push
[fail.yml/t] ⭐ Run Set up job
[fail.yml/t]   ✅  Success - Set up job
[fail.yml/t] ⭐ Run Main echo "before"
[fail.yml/t]   | before
[fail.yml/t]   ✅  Success - Main echo "before" [123.1699ms]
[fail.yml/t] ⭐ Run Main exit 3
[fail.yml/t]   ❌  Failure - Main exit 3 [125.2293ms]
[fail.yml/t] ⭐ Run Main echo "collect logs"
[fail.yml/t]   | collect logs
[fail.yml/t]   ✅  Success - Main echo "collect logs" [135.4307ms]
[fail.yml/t] ⭐ Run Complete job
[fail.yml/t]   ✅  Success - Complete job
[fail.yml/t] 🏁  Job failed
Error: Job 't' failed
```

Следующие шаги пропускаются, кроме условий `failure()` и `always()`; код возврата act — 1. `--rm` удаляет контейнеры и после неудачи; без него они остаются для разбора.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Основы GitHub Actions](../../modules/03-github-actions-basics/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [18 · Метрики и отладка](../../modules/18-metrics-and-troubleshooting/overview.ru.md)
- [actionlint](../../tools/actionlint/overview.ru.md)
- [Контейнеры и Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [act user guide](https://nektosact.com/usage/index.html)
- [act runners](https://nektosact.com/usage/runners.html)
- [act repository](https://github.com/nektos/act)
