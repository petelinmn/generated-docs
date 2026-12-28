---
title: "Синтаксис workflow: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Синтаксис workflow: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Результаты needs и статусные функции

```yaml
name: Pipeline
on: workflow_dispatch
jobs:
  plan:
    runs-on: ubuntu-latest
    outputs:
      shards: ${{ steps.plan.outputs.shards }}
    steps:
      - id: plan
        run: echo 'shards=["unit", "api", "ui"]' >> "$GITHUB_OUTPUT"
  test:
    needs: plan
    runs-on: ubuntu-latest
    strategy:
      fail-fast: false
      matrix:
        shard: ${{ fromJSON(needs.plan.outputs.shards) }}
    steps:
      - run: |
          echo "testing ${{ matrix.shard }}"
          if [ "${{ matrix.shard }}" = ui ]; then exit 1; fi
  report:
    needs: [plan, test]
    if: ${{ !cancelled() }}
    runs-on: ubuntu-latest
    steps:
      - run: echo "plan=${{ needs.plan.result }} test=${{ needs.test.result }}"
  deploy:
    needs: test
    if: github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    steps:
      - run: echo "deploying"
```

```console
$ act workflow_dispatch -W .github/workflows/pipeline.yml
[Pipeline/plan]   ⚙  ::set-output:: shards=["unit", "api", "ui"]
[Pipeline/plan] 🏁  Job succeeded
[Pipeline/test-1]   | testing unit
[Pipeline/test-2]   | testing api
[Pipeline/test-3]   | testing ui
[Pipeline/test-3]   ❌  Failure - Main echo "testing ui"
[Pipeline/report]   | plan=success test=failure
[Pipeline/report] 🏁  Job succeeded
Error: Job 'test' failed
```

- `needs.<id>.result` — `success`, `failure`, `cancelled` или `skipped`. Для матричного job результат общий: упал один шард — `failure`.
- `report` выполнился, хотя `test` упал: условие `!cancelled()` заменяет неявное `success()`. Без статусной функции в условии зависимый job пропускается при любом упавшем предке.
- `deploy` пропущен: его неявное условие — успех `test`, и `github.ref == …` к нему добавляется через «и».
- В act у матричного job строки `Job failed` выводятся для всех шардов, даже успешных; на GitHub зелёные шарды остаются зелёными.

| Условие job | Когда выполняется |
|---|---|
| (нет) | все `needs` успешны |
| `always()` | всегда, даже при отмене запуска |
| `!cancelled()` | если запуск не отменён |
| `failure()` | если упал любой предок |
| `needs.test.result == 'failure'` | только вместе со статусной функцией, например `always() && needs.test.result == 'failure'` |

## Динамическая матрица

Job `plan` пишет JSON-массив в `$GITHUB_OUTPUT`, job `test` разворачивает его через `fromJSON`. Так список шардов, пакетов монорепозитория или окружений вычисляется скриптом во время запуска. Ограничения: результат — тот же предел в 256 jobs, а пустой массив даёт ошибку матрицы — его защищают условием `if: needs.plan.outputs.shards != '[]'`.

## inputs и github.event.inputs

В примере из [основ](basics.ru.md#переменные-окружения-и-контекст-env) при `--input dry-run=false`:

| Выражение | Значение | `if` |
|---|---|---|
| `inputs.dry-run` | boolean `false` | ложно — шаг пропущен |
| `github.event.inputs.dry-run` | строка `'false'` | непустая строка — истинно, шаг выполнился |
| `inputs.dry-run && 'dry run' \|\| 'real run'` | `real run` | — |

Правило: в новых workflow читать параметры только из `inputs`. Он же работает в reusable workflows (`workflow_call`).

## Concurrency

```yaml
concurrency:
  group: ${{ github.workflow }}-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
```

| Ключ | Поведение |
|---|---|
| `group` | имя группы; в группе одновременно выполняется не больше одного запуска или job |
| без `cancel-in-progress` | новый запуск ждёт; ожидающий может быть только один — более старый ожидающий отменяется (`queue: single` по умолчанию) |
| `cancel-in-progress: true` | новый запуск отменяет выполняющийся |
| `queue: max` | до 100 ожидающих в порядке FIFO, лишние отменяются |

Здесь для PR новый push отменяет устаревший запуск, а push в `main` ждут друг друга — все коммиты `main` проверяются.

Развёртывания по одному, без потерь:

```yaml
jobs:
  deploy:
    runs-on: ubuntu-latest
    concurrency:
      group: production
      queue: max
    steps:
      - run: echo "deploying $GITHUB_SHA"
```

- `concurrency` бывает на уровне workflow и job; для развёртываний — на уровне job, чтобы не блокировать тесты.
- `queue: max` вместе с `cancel-in-progress: true` — ошибка валидации.
- `queue` появился недавно: actionlint 1.7.12 его ещё не знает:

```console
$ actionlint .github/workflows/deploy.yml
.github/workflows/deploy.yml:10:7: unexpected key "queue" for "concurrency" section. expected one of "cancel-in-progress", "group" [syntax-check]
```

act `concurrency` не реализует — поведение проверяется только на GitHub.

## Фильтры путей и обязательные проверки

- Workflow, пропущенный из-за `paths`/`paths-ignore` или `branches`, **не создаёт проверку**. Если эта проверка обязательна в защите ветки, она остаётся в статусе **Pending**, и PR нельзя слить.
- Обходы: не делать такой workflow обязательным; фильтровать на уровне job (`if` по результату job, который определяет изменённые файлы) — job со статусом skipped засчитывается как успешная проверка; или отдельный «итоговый» job, который всегда выполняется и проверяет `needs.*.result`.
- Список изменённых файлов: для PR — three-dot diff с базовой веткой, для push — two-dot diff между старым и новым коммитом. При push больше 1000 коммитов или тайм-ауте diff workflow запускается всегда.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- Защита веток и обязательные проверки: [02 · Git для CI/CD](../02-git-workflows/advanced.ru.md#защита-веток)
- Матрица: [04 · Сборка и тесты в CI](../04-build-and-test/advanced.ru.md#матрица-include-и-exclude)

## Источники

- [GitHub Docs: Workflow syntax — `jobs.<job_id>.needs`](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idneeds)
- [GitHub Docs: Control the concurrency of workflows and jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [GitHub Docs: Workflow syntax — concurrency](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#concurrency)
- [GitHub Docs: Contexts reference — needs](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#needs-context)
