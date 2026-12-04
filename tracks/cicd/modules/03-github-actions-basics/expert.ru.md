---
title: "Основы GitHub Actions: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 03-github-actions-basics
part: 1
tags: [github-actions,workflow,runner,ci,yaml,github-token]
versions: "GitHub Actions (actions/checkout@v7, setup-python@v7), act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Основы GitHub Actions: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### Верхний уровень workflow

| Ключ | Назначение |
|---|---|
| `name`, `run-name` | имя workflow и имя конкретного запуска |
| `on` | события и фильтры |
| `permissions` | права `GITHUB_TOKEN` ([06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md)) |
| `env` | переменные для всех jobs |
| `defaults.run` | `shell` и `working-directory` по умолчанию |
| `concurrency` | не запускать параллельно запуски одной группы (модуль 05) |
| `jobs` | задачи |

### Ключи job

| Ключ | Назначение |
|---|---|
| `runs-on` | метка раннера |
| `needs` | зависимости |
| `if` | условие запуска job |
| `outputs` | значения для зависимых jobs |
| `strategy.matrix` | матрица вариантов (модуль 04), до 256 jobs на запуск |
| `timeout-minutes` | лимит; по умолчанию 360 |
| `continue-on-error` | падение job не валит запуск |
| `env`, `defaults`, `permissions`, `environment`, `services`, `container` | окружение, права, окружения развёртывания, сервисы |

### Ключи шага

| Ключ | Назначение |
|---|---|
| `uses` + `with` | готовый action и его параметры |
| `run` + `shell`, `working-directory` | команды |
| `id`, `name` | идентификатор для `steps.<id>`, подпись |
| `if`, `continue-on-error`, `timeout-minutes`, `env` | условие, обработка ошибок, лимит, переменные |

### Оболочки `run`

| `shell` | Фактическая команда |
|---|---|
| не указан (Linux, macOS) | `bash -e {0}` |
| `bash` | `bash --noprofile --norc -eo pipefail {0}` |
| `sh` | `sh -e {0}` |
| не указан (Windows) | `pwsh -command ". '{0}'"` |
| `python` | `python {0}` |

### Часть стандартных переменных

| Переменная | Значение |
|---|---|
| `CI` | всегда `true` |
| `GITHUB_EVENT_NAME` | имя события |
| `GITHUB_SHA`, `GITHUB_REF`, `GITHUB_REF_NAME` | коммит, полная и короткая ссылка |
| `GITHUB_REPOSITORY`, `GITHUB_ACTOR` | `владелец/репозиторий`, кто запустил |
| `GITHUB_RUN_ID`, `GITHUB_RUN_NUMBER` | ID запуска и его номер (не меняются при перезапуске) |
| `GITHUB_WORKSPACE` | рабочая папка, куда `checkout` кладёт код |
| `RUNNER_OS`, `RUNNER_TEMP` | `Linux`/`Windows`/`macOS`, временная папка job |

### Ограничения (GitHub-hosted)

| Что | Лимит |
|---|---|
| Время job | 6 часов |
| Время запуска workflow | 35 дней |
| Jobs в матрице | 256 |
| `workflow_dispatch` inputs | 25 |
| `schedule` | не чаще раза в 5 минут |
| Параллельные jobs (Free) | 20, из них macOS — 5 |

## Внутреннее устройство

1. Событие (push, PR, cron) приходит в GitHub Actions; берутся workflow из коммита события, подписанные на него и прошедшие фильтры.
2. Для каждого job создаётся **токен `GITHUB_TOKEN`** с правами из `permissions`; в PR из форков он только для чтения, а секреты не передаются.
3. Выражения `${{ }}` в `runs-on`, `if`, `with`, `env`, `run` вычисляются **до** запуска шага: в `run` они подставляются в текст скрипта.
4. Job уходит на раннер — свежую VM (GitHub-hosted) или вашу машину. Агент раннера скачивает actions, создаёт файлы окружения и выполняет шаги.
5. **Actions бывают трёх видов:** JavaScript (выполняются на Node.js раннера), Docker (запускаются в контейнере) и composite (набор шагов).
6. После шага агент читает `GITHUB_OUTPUT`/`GITHUB_ENV`/`GITHUB_PATH` и применяет их к следующим шагам; строки `::команда::` обрабатываются по мере вывода.

## Подвохи

### Пайп без `pipefail` в оболочке по умолчанию

```yaml
name: Shell
on: workflow_dispatch
jobs:
  default-shell:
    runs-on: ubuntu-latest
    steps:
      - run: |
          false | echo "pipe hides the failure"
          echo "still running"
  explicit-bash:
    runs-on: ubuntu-latest
    steps:
      - shell: bash
        run: |
          false | echo "pipe hides the failure?"
          echo "still running"
```

```console
$ act workflow_dispatch -W .github/workflows/shell.yml
[Shell/explicit-bash]   | pipe hides the failure?
[Shell/explicit-bash]   ❌  Failure - Main false | echo "pipe hides the failure?"
[Shell/default-shell]   | pipe hides the failure
[Shell/default-shell]   | still running
[Shell/default-shell]   ✅  Success - Main false | echo "pipe hides the failure"
[Shell/explicit-bash] 🏁  Job failed
[Shell/default-shell] 🏁  Job succeeded
```

Без `shell` шаг запускается как `bash -e {0}`: код выхода пайпа — код последней команды, поэтому `false | echo` «успешен». С явным `shell: bash` добавляется `-o pipefail`, и шаг падает. Исправление на уровне workflow:

```yaml
name: Shell fixed
on: workflow_dispatch
defaults:
  run:
    shell: bash
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - run: |
          false | tee build.log
          echo "not reached"
```

```console
$ act workflow_dispatch -W .github/workflows/shell2.yml
[Shell fixed/build]   ❌  Failure - Main false | tee build.log
[Shell fixed/build] 🏁  Job failed
```

### `3.10` превращается в `3.1`

```yaml
name: YAML numbers
on: workflow_dispatch
jobs:
  show:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: [3.9, 3.10, "3.11"]
    steps:
      - run: echo "python=${{ matrix.python }}"
```

```console
$ act workflow_dispatch -W .github/workflows/yamlnum.yml
[YAML numbers/show-1]   | python=3.9
[YAML numbers/show-3]   | python=3.11
[YAML numbers/show-2]   | python=3.1
```

YAML читает `3.10` как число 3.1. `setup-python` с такой «версией» поставит не тот Python. Версии всегда пишут строками: `"3.10"`. actionlint, кстати, считает `3.10` и `"3.10"` одинаковым значением и ругается на дубликат.

### Ручной запуск и расписание — только из ветки по умолчанию

`workflow_dispatch` и `schedule` берут workflow из ветки по умолчанию. Добавили `workflow_dispatch` в ветку фичи — кнопки не будет, пока не сольёте. Расписание в публичном репозитории отключается после 60 дней без активности и может запускаться с задержкой (особенно в начале часа).

### `GITHUB_ENV` действует со следующего шага

В примере [файлов окружения](advanced.ru.md#файлы-окружения) первый шаг печатает `mode in same step: unset`, следующий — `release`.

### act ≠ GitHub

act запускает те же шаги, но отличается: другие значения `GITHUB_RUN_NUMBER` и путей, checkout копирует рабочую папку с незакоммиченными файлами, `upload-artifact@v7` не работает (см. [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md#подвохи)).

## Компромиссы и альтернативы

- **actionlint + act или только push в тестовую ветку:** локальная проверка быстрее, но не повторяет GitHub на 100%; окончательная проверка — запуск на GitHub.
- **Один большой job или много маленьких:** один быстрее стартует (нет повторного checkout), много — параллельность и понятные проверки в PR.
- **Готовый action или скрипт в `run`:** action короче и переиспользуем, но это чужой код — версии закрепляют (модуль 14).
- **GitHub-hosted или self-hosted раннеры:** без обслуживания против доступа к внутренней сети и своего железа (модуль 16).

## Вопросы с собеседований

<details><summary>1. Как jobs workflow выполняются по умолчанию и как задать порядок?</summary>

Параллельно, каждый на своей машине; порядок — через `needs`.

→ [Основы](basics.ru.md#jobs-steps-и-раннеры)

</details>

<details><summary>2. Как передать значение из одного job в другой?</summary>

Шаг пишет в `$GITHUB_OUTPUT`, job объявляет `outputs`, зависимый job читает `needs.<id>.outputs.<name>`; файлы — через артефакты.

→ [Продвинутый](advanced.ru.md#граф-jobs-и-outputs)

</details>

<details><summary>3. Почему переменная из `GITHUB_ENV` пустая в том же шаге?</summary>

Файл окружения применяется со следующего шага job.

→ [Продвинутый](advanced.ru.md#файлы-окружения)

</details>

<details><summary>4. Чем `bash -e {0}` отличается от `bash --noprofile --norc -eo pipefail {0}`?</summary>

Первое — оболочка по умолчанию без `pipefail`: ошибка в начале пайпа не валит шаг. Второе — при явном `shell: bash`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>5. Почему матрица `python: [3.10]` ставит Python 3.1?</summary>

YAML читает `3.10` как число 3.1; версии пишут строками `"3.10"`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>6. Что делает `if: failure()` и `if: always()`?</summary>

`failure()` — шаг выполняется, если упал предыдущий шаг или job из `needs`; `always()` — всегда, даже при отмене.

→ [Продвинутый](advanced.ru.md#условия-и-обработка-ошибок)

</details>

<details><summary>7. Почему кнопка Run workflow не появилась?</summary>

`workflow_dispatch` работает, только когда файл workflow есть в ветке по умолчанию.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>8. Как скрыть секрет, полученный во время выполнения?</summary>

`echo "::add-mask::$VALUE"` — дальше в логе job значение заменяется на `***`.

→ [Продвинутый](advanced.ru.md#команды-workflow)

</details>

<details><summary>9. Какие ограничения у `schedule`?</summary>

Не чаще раза в 5 минут, только ветка по умолчанию, UTC (можно `timezone`), возможны задержки; в публичных репозиториях отключается после 60 дней без активности.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>10. Сколько может выполняться job на раннере GitHub?</summary>

До 6 часов; по умолчанию `timeout-minutes` = 360.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>11. Какие права у `GITHUB_TOKEN` в PR из форка?</summary>

Только чтение; секреты репозитория в такие запуски не передаются.

→ [Экспертный](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>12. Зачем передавать `inputs` в скрипт через `env`?</summary>

Прямая подстановка `${{ }}` вставляет текст в скрипт до запуска — это путь к инъекции команд; `env` передаёт значение как данные.

→ [Основы](basics.ru.md#структура-workflow)

</details>

<details><summary>13. Чем `uses` отличается от `run`?</summary>

`uses` подключает готовый action (JavaScript, Docker или composite), `run` выполняет команды в оболочке.

→ [Основы](basics.ru.md#готовые-actions)

</details>

<details><summary>14. Как проверить workflow до push?</summary>

actionlint (статически) и act (локальный запуск в Docker с оговорками).

→ [Экспертный](expert.ru.md#компромиссы-и-альтернативы)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Подвохи конвейеров в целом: [01 · Что такое CI/CD](../01-what-is-cicd/expert.ru.md)
- Пайпы и коды выхода: [Linux: Bash-скрипты](../../../linux/modules/09-bash-scripting/overview.ru.md)

## Источники

- [GitHub Docs: Workflow syntax — defaults.run.shell](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#defaultsrunshell)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
- [GitHub Docs: Actions limits](https://docs.github.com/en/actions/reference/limits)
- [GitHub Docs: GITHUB_TOKEN](https://docs.github.com/en/actions/concepts/security/github_token)
- [GitHub Docs: Events — schedule](https://docs.github.com/en/actions/reference/workflows-and-actions/events-that-trigger-workflows#schedule)
- [actionlint](https://github.com/rhysd/actionlint), [act](https://nektosact.com/)
