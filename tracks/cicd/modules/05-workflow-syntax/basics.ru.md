---
title: "Синтаксис workflow: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Синтаксис workflow: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Выражения

`${{ <выражение> }}` вычисляется GitHub **до** выполнения шага; в `run` результат подставляется прямо в текст скрипта.

| Что | Пример |
|---|---|
| Литералы | `true`, `null`, `42`, `'строка'` (только одинарные кавычки; `''` внутри — экранированная кавычка) |
| Доступ к свойствам | `github.ref`, `github.event.pull_request.number`, `matrix['python']` |
| Операторы | `( )`, `[ ]`, `.`, `!`, `<`, `<=`, `>`, `>=`, `==`, `!=`, `&&`, `\|\|` |
| Отсутствующее свойство | пустая строка, не ошибка |

## Контексты

| Контекст | Что содержит |
|---|---|
| `github` | событие и запуск: `event_name`, `ref`, `sha`, `actor`, `repository`, `event.*` |
| `env` | переменные из ключей `env` workflow, job, шага |
| `vars` | переменные конфигурации репозитория, организации, окружения ([06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md)) |
| `secrets` | секреты |
| `inputs` | параметры `workflow_dispatch` и reusable workflow |
| `job`, `runner` | статус job, сервисы; ОС, архитектура, временная папка раннера |
| `steps` | `outputs`, `outcome`, `conclusion` предыдущих шагов с `id` |
| `strategy`, `matrix` | настройки и текущая комбинация матрицы |
| `needs` | `outputs` и `result` jobs из `needs` |

## Переменные окружения и контекст env

```yaml
name: Expressions
on:
  workflow_dispatch:
    inputs:
      target:
        type: choice
        options: [staging, production]
        default: staging
      dry-run:
        type: boolean
        default: true
env:
  APP: shop
  LEVEL: workflow
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      LEVEL: job
    steps:
      - uses: actions/checkout@v7
      - name: Env precedence
        env:
          LEVEL: step
        run: echo "LEVEL=$LEVEL APP=$APP"
      - run: echo "LEVEL=$LEVEL"
      - name: Functions
        run: |
          echo "${{ format('{0}-{1}', env.APP, inputs.target) }}"
          echo "${{ startsWith(github.ref, 'refs/heads/') }}"
          echo "${{ contains(fromJSON('["staging", "production"]'), inputs.target) }}"
          echo "${{ join(fromJSON('[1, 2, 3]'), '+') }}"
          echo "${{ hashFiles('requirements-dev.txt') }}"
      - name: Ternary idiom
        run: echo "${{ inputs.dry-run && 'dry run' || 'real run' }}"
      - name: Boolean input
        if: inputs.dry-run
        run: echo "inputs.dry-run is true"
      - name: String input
        if: github.event.inputs.dry-run
        run: echo "github.event.inputs.dry-run is the string '${{ github.event.inputs.dry-run }}'"
      - name: Loose equality
        run: |
          echo "1 == '1': ${{ 1 == '1' }}"
          echo "'abc' == 'ABC': ${{ 'abc' == 'ABC' }}"
          echo "null == 0: ${{ null == 0 }}"
```

```console
$ act workflow_dispatch -W .github/workflows/expr.yml --input dry-run=false --input target=production
[Expressions/demo]   | LEVEL=step APP=shop
[Expressions/demo]   | LEVEL=job
[Expressions/demo]   | shop-production
[Expressions/demo]   | true
[Expressions/demo]   | true
[Expressions/demo]   | 1+2+3
[Expressions/demo]   | 55295285d9184d4a89c9557643c7065ca0d46f50f1f6034ddc6bd92b603ef40c
[Expressions/demo]   | real run
[Expressions/demo]   | github.event.inputs.dry-run is the string 'false'
[Expressions/demo]   | 1 == '1': true
[Expressions/demo]   | 'abc' == 'ABC': true
[Expressions/demo]   | null == 0: true
[Expressions/demo] 🏁  Job succeeded
```

- `env` объявляется на трёх уровнях; ближайший уровень побеждает: шаг → job → workflow.
- В `run` переменная читается оболочкой: `$LEVEL`. В выражении — через контекст: `${{ env.LEVEL }}`.
- Шаг `Boolean input` пропущен: `inputs.dry-run` — boolean `false`. Шаг `String input` выполнился — разбор в [продвинутой теории](advanced.ru.md#inputs-и-githubeventinputs).

## Функции

| Функция | Результат в примере |
|---|---|
| `format('{0}-{1}', env.APP, inputs.target)` | `shop-production` |
| `startsWith(github.ref, 'refs/heads/')` | `true`; есть и `endsWith` |
| `contains(fromJSON('["staging", "production"]'), inputs.target)` | `true` — поиск в массиве; для строк — поиск подстроки |
| `join(fromJSON('[1, 2, 3]'), '+')` | `1+2+3` |
| `hashFiles('requirements-dev.txt')` | SHA-256 файлов; основа ключей кэша ([04 · Сборка и тесты в CI](../04-build-and-test/advanced.ru.md#actionscache-key-и-restore-keys)) |
| `toJSON(value)`, `fromJSON(text)` | сериализация и разбор JSON |

Статусные функции для `if`: `success()` (неявно по умолчанию), `failure()`, `always()`, `cancelled()` — см. [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#условия-и-обработка-ошибок).

## Условия

```yaml
steps:
  - if: github.event_name == 'push' && github.ref == 'refs/heads/main'
    run: echo "push to main"
  - if: contains(github.event.pull_request.labels.*.name, 'skip-e2e') == false
    run: echo "e2e tests"
```

- `if` можно писать без `${{ }}`.
- `labels.*.name` — **фильтр объектов**: массив полей `name` всех меток.

## Фильтры событий

```yaml
on:
  push:
    branches: [main, "releases/**", "!releases/**-alpha"]
    tags: ["v*"]
    paths-ignore: ["docs/**", "**.md"]
  pull_request:
    paths: ["src/**", "tests/**", "requirements*.txt"]
```

| Фильтр | Смысл |
|---|---|
| `branches` / `branches-ignore` | имя ветки (для `pull_request` — целевой) по glob; `!` исключает; оба ключа вместе нельзя |
| `tags` / `tags-ignore` | имена тегов |
| `paths` / `paths-ignore` | хотя бы один изменённый файл совпал (или все совпали с `-ignore`) |
| `branches` + `paths` | workflow запускается, только если выполнены оба |

Glob: `*` — любые символы кроме `/`, `**` — любые символы включая `/`.

## Типичные ошибки новичков

- ❌ `if: ${{ inputs.x }} == 'a'` → ✅ всё выражение внутри скобок или без них.
- ❌ Двойные кавычки в выражениях → ✅ только `'одинарные'`.
- ❌ `branches` и `branches-ignore` в одном событии → ✅ `branches` с `!`-шаблонами.
- ❌ `${{ inputs.x }}` прямо в `run` → ✅ через `env` (инъекция в скрипт — тема [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md)

## Источники

- [GitHub Docs: Evaluate expressions in workflows and actions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions)
- [GitHub Docs: Contexts reference](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
