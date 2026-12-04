---
title: "Переиспользование: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 07-reusable-workflows-and-actions
part: 2
tags: [github-actions,reusable-workflows,composite-actions,javascript-actions,docker-actions,workflow]
versions: "GitHub Actions (workflow_call, node24 actions), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Переиспользование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md) и [06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Два способа переиспользования

| | Reusable workflow | Composite action |
|---|---|---|
| Что это | workflow с `on: workflow_call` | `action.yml` с `runs.using: composite` |
| Где вызывается | `jobs.<id>.uses` — вместо job | `steps[*].uses` — вместо шага |
| Содержит | jobs со своими `runs-on` | только шаги, без jobs |
| Секреты | принимает `secrets` | не принимает; значения — через `inputs` |
| Лог | каждый шаг отдельно | один шаг, даже если внутри несколько |
| Вложенность | до 10 уровней workflow | до 10 composite actions в одном workflow |
| Marketplace | нельзя опубликовать | можно |

## Reusable workflow

Вызываемый файл `.github/workflows/test-python.yml`:

```yaml
name: Reusable tests
on:
  workflow_call:
    inputs:
      python:
        type: string
        default: "3.13"
    secrets:
      api-token:
        required: false
    outputs:
      summary:
        description: Test summary
        value: ${{ jobs.test.outputs.summary }}
jobs:
  test:
    runs-on: ubuntu-latest
    outputs:
      summary: ${{ steps.run.outputs.summary }}
    steps:
      - id: run
        env:
          API_TOKEN: ${{ secrets.api-token }}
          APP: ${{ env.APP }}
        run: |
          echo "python=${{ inputs.python }} token-set=${{ secrets.api-token != '' }} APP='$APP'"
          echo "summary=python ${{ inputs.python }} ok" >> "$GITHUB_OUTPUT"
```

| Ключ | Смысл |
|---|---|
| `on.workflow_call.inputs` | параметры: `type` — `boolean`, `number` или `string`, `default`, `required` |
| `on.workflow_call.secrets` | ожидаемые секреты; `required: true` проверяет только, что секрет передан |
| `on.workflow_call.outputs` | значение берётся из `jobs.<id>.outputs` вызываемого workflow |

Вызывающий workflow:

```yaml
name: CI
on: workflow_dispatch
env:
  APP: shop
jobs:
  test:
    strategy:
      matrix:
        python: ["3.12", "3.13"]
    uses: ./.github/workflows/test-python.yml
    with:
      python: ${{ matrix.python }}
    secrets:
      api-token: ${{ secrets.API_TOKEN }}
  report:
    needs: test
    runs-on: ubuntu-latest
    steps:
      - run: echo "summary=${{ needs.test.outputs.summary }}"
```

```console
$ act workflow_dispatch -W .github/workflows/ci.yml --secret API_TOKEN=s3cr3t-value
[test-1/Reusable tests/test]   | python=3.12 token-set=true APP=''
[test-2/Reusable tests/test]   | python=3.13 token-set=true APP=''
[test-1/Reusable tests/test] 🏁  Job succeeded
[test-2/Reusable tests/test] 🏁  Job succeeded
[CI/report]   | summary=python 3.13 ok
[CI/report] 🏁  Job succeeded
```

- Job `test` вызывающего workflow не имеет `runs-on` и `steps` — их задаёт вызываемый workflow.
- `strategy.matrix` у вызывающего job допустима: две версии — два вызова.
- Вызов из другого репозитория: `uses: org/ci-templates/.github/workflows/test-python.yml@v1`.

## Composite action

Файл `.github/actions/greet/action.yml`:

```yaml
name: Greet
description: Print a greeting and return it as an output
inputs:
  who:
    description: Who to greet
    required: false
    default: world
outputs:
  greeting:
    description: The greeting text
    value: ${{ steps.make.outputs.greeting }}
runs:
  using: composite
  steps:
    - id: make
      shell: bash
      env:
        WHO: ${{ inputs.who }}
      run: echo "greeting=Hello, $WHO!" >> "$GITHUB_OUTPUT"
    - shell: bash
      run: echo "${{ steps.make.outputs.greeting }}"
```

Использование:

```yaml
name: Actions
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: greet
        uses: ./.github/actions/greet
        with:
          who: Ann
      - run: echo "composite output=${{ steps.greet.outputs.greeting }}"
      - id: js
        uses: ./.github/actions/hello-js
        with:
          who: Bob
      - run: echo "js output length=${{ steps.js.outputs.length }}"
```

```console
$ act workflow_dispatch -W .github/workflows/actions.yml
[Actions/demo]   | Hello, Ann!
[Actions/demo]   | composite output=Hello, Ann!
[Actions/demo]   | Hello, Bob! (node v24.23.0)
[Actions/demo]   | js output length=27
[Actions/demo] 🏁  Job succeeded
```

- Обязательные ключи `action.yml`: `name`, `description`, `runs`.
- В composite у каждого шага с `run` обязателен `shell`.
- Output action объявляется в `outputs` и берёт значение из шага (`value: ${{ steps.make.outputs.greeting }}`).
- Локальный action `./.github/actions/greet` читается из рабочей папки — сначала нужен `actions/checkout`.

## Типичные ошибки новичков

- ❌ `runs-on` у job, вызывающего reusable workflow → ✅ раннер задаёт вызываемый workflow.
- ❌ Ждать, что `env` вызывающего workflow виден внутри вызываемого → ✅ передать через `inputs`.
- ❌ `run` без `shell` в composite → ✅ `shell: bash` у каждого шага.
- ❌ Локальный action без checkout → ✅ `actions/checkout` перед `uses: ./…`.
- ❌ Ссылка на чужой action через `@main` → ✅ тег версии или SHA.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Outputs jobs: [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#граф-jobs-и-outputs)

## Источники

- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Reusing workflow configurations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
