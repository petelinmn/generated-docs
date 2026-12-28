---
title: "Основы GitHub Actions: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Основы GitHub Actions: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Граф jobs и outputs

```yaml
name: Graph
on: workflow_dispatch
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - run: echo lint
  test:
    runs-on: ubuntu-latest
    steps:
      - run: echo test
  build:
    needs: [lint, test]
    runs-on: ubuntu-latest
    outputs:
      version: ${{ steps.ver.outputs.version }}
    steps:
      - id: ver
        run: echo "version=1.4.$GITHUB_RUN_NUMBER" >> "$GITHUB_OUTPUT"
      - run: echo "built ${{ steps.ver.outputs.version }}"
  deploy:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying ${{ needs.build.outputs.version }}"
```

```console
$ act -l -W .github/workflows/graph.yml
Stage  Job ID  Job name  Workflow name  Workflow file  Events
0      lint    lint      Graph          graph.yml      workflow_dispatch
0      test    test      Graph          graph.yml      workflow_dispatch
1      build   build     Graph          graph.yml      workflow_dispatch
2      deploy  deploy    Graph          graph.yml      workflow_dispatch
$ act workflow_dispatch -W .github/workflows/graph.yml
[Graph/lint]   | lint
[Graph/test]   | test
[Graph/test] 🏁  Job succeeded
[Graph/lint] 🏁  Job succeeded
[Graph/build]   ⚙  ::set-output:: version=1.4.1
[Graph/build]   | built 1.4.1
[Graph/build] 🏁  Job succeeded
[Graph/deploy]   | deploying 1.4.1
[Graph/deploy] 🏁  Job succeeded
```

- `lint` и `test` — стадия 0, идут параллельно; `build` ждёт обоих (`needs: [lint, test]`), `deploy` — `build`.
- Шаг пишет `имя=значение` в файл `$GITHUB_OUTPUT`; у шага должен быть `id`, тогда значение доступно как `steps.<id>.outputs.<имя>`.
- Чтобы передать значение в другой job, его объявляют в `jobs.<id>.outputs`, а читают через `needs.<id>.outputs.<имя>`.
- Если job из `needs` упал, зависимые jobs пропускаются.

## Файлы окружения

```yaml
name: Env files
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - run: |
          echo "BUILD_MODE=release" >> "$GITHUB_ENV"
          mkdir -p "$HOME/tools" && printf '#!/bin/sh\necho mytool ok\n' > "$HOME/tools/mytool" && chmod +x "$HOME/tools/mytool"
          echo "$HOME/tools" >> "$GITHUB_PATH"
          echo "mode in same step: ${BUILD_MODE:-unset}"
      - run: |
          echo "mode in next step: $BUILD_MODE"
          mytool
      - run: |
          echo "::group::Install details"
          echo "line 1"
          echo "::endgroup::"
          echo "::warning file=app.py,line=3::Deprecated call"
          TOKEN=s3cr3t-value
          echo "::add-mask::$TOKEN"
          echo "token is $TOKEN"
```

```console
$ act workflow_dispatch -W .github/workflows/envfiles.yml
[Env files/demo]   | mode in same step: unset
[Env files/demo]   ⚙  ::set-env:: BUILD_MODE=release
[Env files/demo]   ⚙  ::add-path:: /root/tools
[Env files/demo]   | mode in next step: release
[Env files/demo]   | mytool ok
[Env files/demo]   ❓  ::group::Install details
[Env files/demo]   | line 1
[Env files/demo]   ❓  ::endgroup::
[Env files/demo]   🚧  ::warning file=app.py,line=3::Deprecated call
[Env files/demo]   | token is ***
[Env files/demo] 🏁  Job succeeded
```

| Файл | Что делает | Когда видно |
|---|---|---|
| `GITHUB_OUTPUT` | выход шага `имя=значение` | в следующих шагах через `steps.<id>.outputs` |
| `GITHUB_ENV` | переменная окружения | со **следующего** шага job |
| `GITHUB_PATH` | каталог в начало `PATH` | со следующего шага |
| `GITHUB_STEP_SUMMARY` | Markdown-сводка запуска | на странице запуска (до 1 МиБ на шаг) |

Переменные `GITHUB_*` и `RUNNER_*` перезаписать нельзя.

## Команды workflow

Специальные строки в выводе шага:

| Команда | Действие |
|---|---|
| `::group::Заголовок` … `::endgroup::` | сворачиваемый блок лога |
| `::error file=f,line=N::текст`, `::warning …`, `::notice …` | аннотации, видны в PR у строки файла |
| `::add-mask::значение` | заменять значение на `***` в логе до конца job |
| `::debug::текст` | видно при включённом отладочном логировании |

## Условия и обработка ошибок

```yaml
name: Conditions
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    steps:
      - run: echo "step 1"
      - run: exit 1
        continue-on-error: true
      - run: echo "step 3 runs, continue-on-error kept the job green"
      - run: exit 2
      - run: echo "skipped after failure"
      - if: failure()
        run: echo "failure() step runs"
      - if: always()
        run: echo "always() step runs"
```

```console
$ act workflow_dispatch -W .github/workflows/conditions.yml
[Conditions/demo]   | step 1
[Conditions/demo]   ❌  Failure - Main exit 1
[Conditions/demo]   | step 3 runs, continue-on-error kept the job green
[Conditions/demo]   ❌  Failure - Main exit 2
[Conditions/demo]   | failure() step runs
[Conditions/demo]   | always() step runs
[Conditions/demo] 🏁  Job failed
```

- По умолчанию у шага неявное условие `success()`: после первого упавшего шага остальные пропускаются (`skipped after failure` не выполнился).
- `continue-on-error: true` — падение шага не валит job.
- `failure()` — истинно, если упал предыдущий шаг (или job из цепочки `needs`); `always()` — выполняется всегда, даже при отмене; `cancelled()` — при отмене.
- Условие можно задать и job целиком: `if: github.ref == 'refs/heads/main'`.

## Оболочка и рабочая папка

| Настройка | Пример |
|---|---|
| `shell` у шага | `shell: bash`, `pwsh`, `python`, `sh` |
| `defaults.run.shell` | оболочка для всех шагов workflow или job |
| `working-directory` | папка для `run` |
| `timeout-minutes` | лимит job или шага; по умолчанию у job — 360 минут |

Разница между оболочкой по умолчанию и явным `shell: bash` — главный подвох модуля, см. [экспертную теорию](expert.ru.md#подвохи).

## Лучшие практики

- `defaults.run.shell: bash` в каждом workflow — чтобы работал `pipefail`.
- `timeout-minutes` у jobs: зависший тест не съест 6 часов.
- Дорогие jobs — через `needs` после дешёвых.
- Входные данные (`inputs`, заголовки PR) — в шаги через `env`, а не прямой подстановкой.
- `name` у шагов: лог читается без расшифровки команд.

## Частые ошибки

- ❌ Читать `GITHUB_ENV` в том же шаге → ✅ значение видно со следующего.
- ❌ `steps.ver.outputs.version` без `id: ver` → ✅ пустая строка без ошибки.
- ❌ Шаг уведомления без `if: failure()` → ✅ иначе он не запустится после падения.
- ❌ `continue-on-error` на тестах → ✅ красное должно оставаться красным.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Зачем граф и артефакты: [01 · Что такое CI/CD](../01-what-is-cicd/advanced.ru.md#собрать-один-раз)

## Источники

- [GitHub Docs: Workflow commands](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-commands)
- [GitHub Docs: Expressions — status check functions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions#status-check-functions)
- [GitHub Docs: Passing information between jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-what-workflows-do/pass-job-outputs)
- [GitHub Docs: Workflow syntax — defaults.run](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#defaultsrun)
