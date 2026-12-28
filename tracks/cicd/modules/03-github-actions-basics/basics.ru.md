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
updated: 2026-12-28
---

# Основы GitHub Actions: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [01 · Что такое CI/CD](../01-what-is-cicd/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## О чём этот модуль

Идея конвейера из [модуля 01](../01-what-is-cicd/basics.ru.md) в GitHub Actions записывается файлом в `.github/workflows/`: событие запускает рабочий процесс (workflow), он состоит из заданий (jobs), задания — из шагов (steps), а шаги выполняет раннер. Модуль объясняет эту структуру, события и их фильтры, зависимости между заданиями и готовые действия (actions); сквозной сценарий моделирует выбор workflow по событию и порядок заданий на Python, чтобы увидеть логику без запуска на GitHub. Опирается на [модуль 02](../02-git-workflows/basics.ru.md): события `push`, `pull_request` и теги берутся из репозитория, а фильтры по веткам зависят от схемы ветвления.

К концу модуля читатель умеет:

- прочитать файл workflow и назвать его части;
- задать события с фильтрами по веткам и путям;
- связать задания зависимостью `needs`;
- объяснить, почему независимые задания идут параллельно.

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

## Аналогия: диспетчерская службы доставки

Диспетчер реагирует на звонок (событие), выбирает подходящий сценарий (workflow), раздаёт работу бригадам (задания), а они по пунктам выполняют её (шаги) на своих машинах (раннеры). Бригады, не зависящие друг от друга, работают одновременно, а бригада «доставка» выезжает только после «упаковки» и «проверки».

```mermaid
flowchart LR
  E[event: push to main] --> W[workflow]
  W --> T[job test]
  W --> L[job lint]
  T --> D[job deploy]
  L --> D
```

## Сценарий: выбор workflow и порядок заданий

Workflow представлен словарём, повторяющим структуру YAML: блок `on` с событиями и фильтрами, задания `test`, `lint` и `deploy` с зависимостями `needs`. Функция `triggers` проверяет, запускает ли событие workflow; `run` исполняет задания слоями в порядке зависимостей и пропускает зависимые после сбоя. Фильтрация путей через `fnmatch` упрощена: настоящие шаблоны GitHub описаны в документации синтаксиса. Скрипт `engine.py` использует только стандартную библиотеку (Python 3.13):

```python
from fnmatch import fnmatch
from graphlib import TopologicalSorter

# A workflow as data, mirroring the YAML structure of a real file.
workflow = {
    "on": {"push": {"branches": ["main"], "paths": ["src/*", "tests/*"]},
           "pull_request": {"branches": ["main"]}},
    "jobs": {
        "test":   {"needs": [], "steps": [("checkout", True), ("pytest", True)]},
        "lint":   {"needs": [], "steps": [("checkout", True), ("ruff", True)]},
        "deploy": {"needs": ["test", "lint"], "steps": [("publish", True)]},
    },
}

def triggers(wf, event, branch, changed):
    """Does this event start the workflow? (fnmatch is a simplification of GitHub globs)"""
    rule = wf["on"].get(event)
    if rule is None:
        return False
    if branch not in rule.get("branches", [branch]):
        return False
    paths = rule.get("paths")
    return paths is None or any(fnmatch(f, p) for f in changed for p in paths)

def run(wf, failing=()):
    """Run jobs in dependency order; a failed step skips the rest, dependents are skipped."""
    deps = {name: set(job["needs"]) for name, job in wf["jobs"].items()}
    ts = TopologicalSorter(deps); ts.prepare()
    result = {}
    while ts.is_active():
        layer = sorted(ts.get_ready())            # these jobs may run in parallel
        print("  layer:", layer)
        for name in layer:
            if any(result[d] != "success" for d in deps[name]):
                result[name] = "skipped"
            else:
                result[name] = "success"
                for step, _ in wf["jobs"][name]["steps"]:
                    if step in failing:
                        result[name] = "failure"
                        break
            ts.done(name)
    return result

print("push src:", triggers(workflow, "push", "main", ["src/app.py"]))
print("push docs only:", triggers(workflow, "push", "main", ["README.md"]))
print("push other branch:", triggers(workflow, "push", "dev", ["src/app.py"]))
print("PR to main:", triggers(workflow, "pull_request", "main", ["README.md"]))
print("green:", run(workflow))
print("red:", run(workflow, failing={"pytest"}))
```

```text
push src: True
push docs only: False
push other branch: False
PR to main: True
  layer: ['lint', 'test']
  layer: ['deploy']
green: {'lint': 'success', 'test': 'success', 'deploy': 'success'}
  layer: ['lint', 'test']
  layer: ['deploy']
red: {'lint': 'success', 'test': 'failure', 'deploy': 'skipped'}
```

### Разбор

- События: `push` в `main` с изменением `src/app.py` запускает workflow (`True`), а только `README.md` не подходит под фильтр `paths` (`False`), как и `push` в ветку `dev`. Для `pull_request` фильтра путей нет, поэтому изменение README в PR всё равно запускает проверки (`PR to main: True`).
- Слои: `lint` и `test` не зависят друг от друга и попали в один слой (`layer: ['lint', 'test']`) — на GitHub они идут параллельно на разных раннерах; `deploy` ждёт обоих. Это ускоряет конвейер: время слоя равно самому долгому заданию.
- Сбой: когда шаг `pytest` падает, задание `test` получает `failure`, а `deploy` — `skipped`. Без зелёных зависимостей публикация не начинается.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| несколько заданий | независимые проверки, разные ОС | шаги сильно зависят от общих файлов: один job |
| `needs` | публикация после проверок | независимые проверки: параллельно |
| фильтр `paths` | монорепозиторий, документация отдельно | обязательная проверка PR: фильтр может пропустить её |
| готовое действие (`uses`) | типовая операция: checkout, кэш | тривиальная команда: проще `run` |

Сравнение: GitLab CI/CD строит такой же граф через `stages` и `needs` ([модуль 12](../12-gitlab-ci/basics.ru.md)); Jenkins описывает его в `Jenkinsfile`. Все системы делят работу на независимые единицы и порядок зависимостей. Пример реального файла и его проверка на ошибки — в разделах ниже и в [модуле 04](../04-build-and-test/basics.ru.md).

## Попробуйте сами

1. Измените `deploy` так, чтобы он зависел только от `test`, и сделайте сбой в шаге `ruff`. Что станет с `deploy`?
2. Вызовите `triggers` для события `workflow_dispatch`, которого нет в `on`. Что вернётся?
3. Почему обязательную проверку PR не стоит ограничивать фильтром `paths`?

<details>
<summary>Ответы</summary>

1. `deploy` выполнится (`success`), хотя `lint` упал: зависимость описывает, что проверяет конвейер. Нужно перечислить в `needs` все задания, от которых зависит выпуск.
2. `False`: workflow запускается только событиями из блока `on`. Ручной запуск требует добавить `workflow_dispatch`.
3. Если фильтр пропустит изменения, обязательная проверка не запустится, и PR останется в ожидании: GitHub ждёт статус, который не придёт.

</details>

## Итоги

- Workflow — файл в `.github/workflows/`; событие запускает его, задания идут на раннерах, шаги внутри задания — по порядку.
- Фильтры `branches` и `paths` ограничивают запуски.
- `needs` задаёт порядок, независимые задания идут параллельно.
- Упавший шаг останавливает задание, а зависимые задания пропускаются.

**Дальше:** структура понятна; как собрать и проверить настоящий проект — зависимости, матрица версий, кэш — в модуле [«Сборка и тесты»](../04-build-and-test/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Git для CI/CD](../02-git-workflows/overview.ru.md)

## Источники

- [GitHub Docs: Workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub Docs: Events that trigger workflows](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows)
- [GitHub Docs: GitHub-hosted runners](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)
- [GitHub Docs: Billing for GitHub Actions](https://docs.github.com/en/billing/concepts/product-billing/github-actions)
