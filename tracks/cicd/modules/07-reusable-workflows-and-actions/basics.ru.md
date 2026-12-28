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
updated: 2026-12-28
---

# Переиспользование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [05 · Синтаксис workflow](../05-workflow-syntax/basics.ru.md) и [06 · Секреты и окружения](../06-secrets-and-environments/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## О чём этот модуль

Когда в двадцати репозиториях лежат копии одного и того же workflow, исправление ошибки превращается в двадцать правок. GitHub Actions предлагает два способа переиспользования: reusable workflow (целый workflow с `workflow_call`) и composite action (набор шагов). Модуль объясняет, чем они различаются, как передаются входные параметры и секреты и почему версию вызываемого кода нужно закреплять; сквозной сценарий моделирует проверку входных параметров, дробность журнала и перенос тега на Python. Опирается на [модуль 05](../05-workflow-syntax/basics.ru.md) (выражения и контексты) и [модуль 06](../06-secrets-and-environments/basics.ru.md) (секреты, которые передаются вызываемому workflow).

К концу модуля читатель умеет:

- выбрать между reusable workflow и composite action;
- описать входные параметры с обязательностью и значением по умолчанию;
- объяснить различие в журнале запусков;
- закрепить версию вызываемого кода.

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

## Аналогия: шаблон документа и макрос

Reusable workflow — шаблон договора целиком: подставляете стороны и сумму, получаете готовый документ со всеми разделами. Composite action — макрос «вставить подпись»: он заменяет один абзац внутри документа. Если шаблон по ссылке «последняя версия» кто-то правит, все договоры меняются без вашего ведома; ссылка на конкретную редакцию этого не допускает.

```mermaid
flowchart LR
  A[repo A: uses ci.yml python=3.13] --> W[reusable workflow]
  B[repo B: uses ci.yml python=3.12 coverage=90] --> W
  W --> S[steps with inputs substituted]
```

## Сценарий: входные параметры, журнал и версии

Класс `Reusable` моделирует reusable workflow: объявленные `inputs` (обязательные или со значением по умолчанию) и шаги, в которые они подставляются. Метод `call` отвергает неизвестные и пропущенные обязательные параметры. Затем сравнивается журнал для workflow и composite action, а в конце моделируется перенос тега версии. Скрипт `reuse.py` использует только стандартную библиотеку (Python 3.13):

```python
from dataclasses import dataclass, field

@dataclass
class Reusable:
    """A model of a reusable workflow: declared inputs, then steps that use them."""
    inputs: dict                      # name -> {"required": bool, "default": ...}
    steps: list = field(default_factory=list)

    def call(self, **given):
        unknown = set(given) - set(self.inputs)
        if unknown:
            raise ValueError(f"unexpected inputs: {sorted(unknown)}")
        resolved = {}
        for name, spec in self.inputs.items():
            if name in given:
                resolved[name] = given[name]
            elif spec.get("required"):
                raise ValueError(f"missing required input: {name}")
            else:
                resolved[name] = spec.get("default")
        return [step.format(**resolved) for step in self.steps]

ci = Reusable(
    inputs={"python": {"required": True}, "coverage": {"default": 80}},
    steps=["setup python {python}", "pytest --cov-fail-under={coverage}"],
)
print("repo A:", ci.call(python="3.13"))
print("repo B:", ci.call(python="3.12", coverage=90))
for bad in ({}, {"python": "3.13", "typo": 1}):
    try: ci.call(**bad)
    except ValueError as e: print("rejected:", e)

# Granularity in the log: workflow steps are visible one by one, a composite action is one step.
def log_as_workflow(steps): return [f"step: {s}" for s in steps]
def log_as_composite(name, steps): return [f"step: {name}"]
print("workflow log :", log_as_workflow(ci.call(python="3.13")))
print("composite log:", log_as_composite("ci-action", ci.call(python="3.13")))

# Versions: a moving tag changes what callers run; a commit SHA does not.
registry = {"v1": "steps-v1", "sha-3f2a": "steps-v1"}
print("before:", registry["v1"], registry["sha-3f2a"])
registry["v1"] = "steps-v2-with-a-bug"          # the tag was moved by the author
print("after tag moved:", registry["v1"], "|", registry["sha-3f2a"])
```

```text
repo A: ['setup python 3.13', 'pytest --cov-fail-under=80']
repo B: ['setup python 3.12', 'pytest --cov-fail-under=90']
rejected: missing required input: python
rejected: unexpected inputs: ['typo']
workflow log : ['step: setup python 3.13', 'step: pytest --cov-fail-under=80']
composite log: ['step: ci-action']
before: steps-v1 steps-v1
after tag moved: steps-v2-with-a-bug | steps-v1
```

### Разбор

- Параметры: репозиторий A передал только обязательный `python`, и `coverage` взял значение по умолчанию `80`; репозиторий B переопределил оба. Пропущенный `python` и лишний `typo` отвергнуты сразу — настоящий GitHub проверяет входные параметры так же, и ошибка видна до выполнения шагов.
- Журнал: у reusable workflow каждый шаг виден отдельно (две строки), у composite action — один шаг `ci-action`, внутри которого шаги не раскрыты. Для отладки подробный журнал удобнее; composite action — компактнее, но прячет детали.
- Версии: после переноса тега `v1` на новую редакцию все вызывающие его получили код с ошибкой (`steps-v2-with-a-bug`), а закреплённый на хэш коммита остался прежним. Закрепление по хэшу защищает от неожиданных изменений, цена — ручное обновление.

## Когда что использовать

| Способ | Подходит | Не подходит, лучше |
|---|---|---|
| reusable workflow | целый процесс: сборка, тесты, выпуск, нужны секреты | один-два шага: composite action |
| composite action | повторяющийся набор шагов внутри задания | процесс с несколькими заданиями и ОС |
| копирование файла | один раз, без развития | несколько репозиториев с общим развитием |
| ссылка на тег `@v1` | доверенный автор, удобство обновлений | сторонний автор и критичный выпуск: хэш коммита |

Сравнение: в GitLab общий код подключают через `include` и шаблоны `extends` ([модуль 12](../12-gitlab-ci/basics.ru.md)), в Jenkins — через общие библиотеки. Закрепление версий и риски сторонних действий разобраны в [безопасности конвейера](../14-pipeline-security/basics.ru.md).

## Попробуйте сами

1. Вызовите `ci.call(python="3.13", coverage=0)`. Подставится ли значение по умолчанию?
2. Что изменится, если тег `v1` перенесут на безопасную редакцию?
3. Когда журнал composite action мешает отладке?

<details>
<summary>Ответы</summary>

1. Нет: `0` — переданное значение, поэтому в шаге будет `--cov-fail-under=0`. Значение по умолчанию подставляется только при отсутствии параметра.
2. Все вызывающие по тегу автоматически получат исправление, а закреплённые на хэш — нет. Это обратная сторона закрепления: обновление выполняется вручную.
3. Когда упал один из внутренних шагов: в журнале виден только внешний шаг, а подробности приходится искать в развёрнутом выводе или в исходном коде действия.

</details>

## Итоги

- Reusable workflow подключается вместо задания и принимает входные параметры и секреты; composite action — вместо шага.
- Входные параметры объявляются: обязательные и со значением по умолчанию, лишние отвергаются.
- Версию вызываемого кода закрепляют: тег удобен, хэш коммита надёжен.

**Дальше:** шаги вызывали обычные команды; как собирать контейнерные образы и публиковать их — в модуле [«Контейнеры в CI»](../08-containers-in-ci/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Outputs jobs: [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#граф-jobs-и-outputs)

## Источники

- [GitHub Docs: Reuse workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
- [GitHub Docs: Reusing workflow configurations](https://docs.github.com/en/actions/reference/workflows-and-actions/reusing-workflow-configurations)
- [GitHub Docs: Metadata syntax for GitHub Actions](https://docs.github.com/en/actions/reference/workflows-and-actions/metadata-syntax)
