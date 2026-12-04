---
title: "Синтаксис workflow: экспертная теория"
lang: ru
track: cicd
kind: module
doc: expert
slug: 05-workflow-syntax
part: 1
tags: [github-actions,expressions,contexts,concurrency,path-filters,workflow]
versions: "GitHub Actions, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Синтаксис workflow: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## Справочник

### Операторы и приведение типов

| Правило | Значение |
|---|---|
| Приоритет (от высокого) | `( )`, `[ ]`, `.`, `!`, сравнения `<` `<=` `>` `>=`, `==` `!=`, `&&`, `\|\|` |
| `&&`, `\|\|` | возвращают операнд, а не boolean |
| Ложные значения | `false`, `0`, `-0`, `''`, `null` |
| Сравнение разных типов | оба приводятся к числу |
| `null` → | `0` |
| boolean → | `true` → `1`, `false` → `0` |
| строка → | число из JSON-записи; пустая строка → `0`; иначе `NaN` |
| массив, объект → | `NaN`; равны только как один и тот же экземпляр |
| `NaN` в `<`, `>`, `<=`, `>=` | всегда `false` |
| строки | сравниваются без учёта регистра |
| `steps.*.outputs.*` | всегда строки; для чисел — `fromJSON()` |

### Функции

| Функция | Назначение |
|---|---|
| `contains(search, item)` | подстрока в строке или элемент в массиве; без учёта регистра |
| `startsWith`, `endsWith` | префикс и суффикс; без учёта регистра |
| `format(str, v0, v1, …)` | `{0}`; фигурные скобки удваиваются: `{{` |
| `join(array, sep)` | склеить массив; `sep` по умолчанию `,` |
| `toJSON`, `fromJSON` | JSON в обе стороны; `fromJSON` превращает строку в число или boolean |
| `hashFiles(path, …)` | SHA-256 файлов в `GITHUB_WORKSPACE`; пусто, если ничего не найдено |
| `success()`, `failure()`, `always()`, `cancelled()` | статус; только в `if` |

### Где доступны контексты (часть таблицы)

| Ключ | Контексты | Функции |
|---|---|---|
| `run-name`, `concurrency` (workflow) | `github`, `inputs`, `vars` | — |
| `env` (workflow) | `github`, `secrets`, `inputs`, `vars` | — |
| `jobs.<id>.if` | `github`, `needs`, `vars`, `inputs` | статусные |
| `jobs.<id>.concurrency` | `github`, `needs`, `strategy`, `matrix`, `inputs`, `vars` | — |
| `jobs.<id>.steps.if` | `github`, `needs`, `strategy`, `matrix`, `job`, `runner`, `env`, `vars`, `steps`, `inputs` | статусные, `hashFiles` |
| `jobs.<id>.steps.run`, `env`, `with` | всё, включая `secrets` | `hashFiles` |

### Фильтры и concurrency

| Что | Значение |
|---|---|
| `branches` с `branches-ignore`, `paths` с `paths-ignore` | в одном событии нельзя |
| Порядок шаблонов | важен: `!шаблон` после совпадения исключает, положительный после исключения — возвращает |
| Push > 1000 коммитов, тайм-аут diff | workflow с `paths` запускается всегда |
| Diff > 3000 файлов | если совпавшие файлы не в первых 3000 — не запускается |
| `concurrency.group` | без учёта регистра; общая для всех workflow репозитория |
| `concurrency.queue` | `single` (по умолчанию) или `max` (до 100 ожидающих) |
| Порядок в группе | FIFO по времени начала ожидания |

## Внутреннее устройство

1. При событии GitHub выбирает workflow по `on` и фильтрам; пропущенный фильтром workflow не создаёт ни запуска, ни проверки.
2. Выражения уровня workflow (`run-name`, `concurrency`, `env`) вычисляются при создании запуска, поэтому там нет `needs`, `matrix`, `steps`.
3. `jobs.<id>.if` вычисляется, когда завершены все `needs`, **до** раскрытия матрицы — отсюда отсутствие `matrix` и `env`.
4. Неявное условие без статусной функции — `success() && (ваше условие)`. Статусная функция в условии отключает неявный `success()`.
5. Перед шагом раннер вычисляет `if`, затем `env`, `with` и текст `run`; подстановка в `run` — текстовая, до запуска оболочки.
6. `concurrency` обрабатывает сервис очереди: при `cancel-in-progress` выполняющийся запуск получает отмену, иначе новый становится ожидающим, а предыдущий ожидающий отменяется (при `queue: single`).

## Подвохи

### `if` начинается с `!`

```yaml
jobs:
  report:
    if: !cancelled()
```

```console
$ actionlint .github/workflows/bang.yml
.github/workflows/bang.yml:5:9: string should not be empty [syntax-check]
  |
5 |     if: !cancelled()
  |         ^~~~~~~~~~~~
```

В YAML `!` начинает тег, и значение становится пустым. Правильно: `if: ${{ !cancelled() }}`.

### matrix и env в условии job

```yaml
jobs:
  test:
    if: matrix.os == 'linux'
    strategy:
      matrix:
        os: [linux]
```

```console
$ actionlint .github/workflows/jobif.yml
.github/workflows/jobif.yml:5:9: context "matrix" is not allowed here. available contexts are "github", "inputs", "needs", "vars". see https://docs.github.com/en/actions/learn-github-actions/contexts#context-availability for more details [expression]
  |
5 |     if: matrix.os == 'linux'
  |         ^~~~~~~~~
```

Условие job вычисляется до раскрытия матрицы. Условие по матрице ставят на шаги или исключают комбинацию через `exclude`.

### Тернарная идиома и пустая строка

```yaml
name: Pitfall
on: workflow_dispatch
jobs:
  demo:
    runs-on: ubuntu-latest
    env:
      FLAG: "false"
    steps:
      - name: Empty string in the ternary idiom
        run: echo "suffix=[${{ true && '' || 'fallback' }}]"
      - name: A string "false" is truthy
        if: env.FLAG
        run: echo "env.FLAG is the non-empty string '$FLAG', so the step runs"
      - name: Compare explicitly
        if: env.FLAG == 'true'
        run: echo "not printed"
      - name: Number coercion
        run: |
          echo "'1.0' == 1: ${{ '1.0' == 1 }}"
          echo "'' == 0: ${{ '' == 0 }}"
```

```console
$ act workflow_dispatch -W .github/workflows/pitfall.yml
[Pitfall/demo]   | suffix=[fallback]
[Pitfall/demo]   | env.FLAG is the non-empty string 'false', so the step runs
[Pitfall/demo]   | '1.0' == 1: true
[Pitfall/demo]   | '' == 0: true
[Pitfall/demo] 🏁  Job succeeded
```

- `true && '' || 'fallback'` даёт `fallback`: `''` ложно, и `||` берёт правый операнд. Идиома `a && b || c` работает, только если `b` истинно.
- `if: env.FLAG` с `FLAG: "false"` истинно: непустая строка. Сравнивайте явно: `env.FLAG == 'true'`.
- `'1.0' == 1` и `'' == 0` истинны из-за приведения к числу.

### Сравнение без учёта регистра

`'abc' == 'ABC'` — `true` (пример из [основ](basics.ru.md#переменные-окружения-и-контекст-env)). Для проверки точного регистра выражения не подходят — нужен шаг со скриптом.

### Общие группы concurrency

Группа `${{ github.ref }}` в двух workflow — одна группа: запуск CI отменит запуск линтера на той же ветке. Добавляйте `${{ github.workflow }}`. А `cancel-in-progress: true` без условия отменяет и проверки коммитов `main` — часть коммитов останется без проверки.

### `paths` и обязательные проверки

Подробно — в [продвинутой теории](advanced.ru.md#фильтры-путей-и-обязательные-проверки): PR, затронувший только документацию, навсегда ждёт пропущенную обязательную проверку.

## Компромиссы и альтернативы

- **Фильтр `paths` на уровне `on` или на уровне job:** `on` экономит запуск целиком, но ломает обязательные проверки; job-уровень (определение изменённых файлов отдельным job) сложнее, но проверка всегда есть.
- **Логика в выражениях или в скрипте:** выражения видны в графе и пропускают jobs без раннера, но слабо типизированы; скрипт тестируем и понятен, но запускает раннер.
- **`cancel-in-progress` или очередь:** отмена экономит минуты на PR; для развёртываний нужна очередь, иначе отменённый деплой может оставить окружение в промежуточном состоянии.
- **Динамическая матрица или статическая:** динамическая точнее (только затронутые пакеты), но добавляет job `plan` и усложняет отладку.

## Вопросы с собеседований

<details><summary>1. Где можно писать `if` без `${{ }}`?</summary>

В `jobs.<id>.if` и `steps[*].if` значение всегда вычисляется как выражение, поэтому скобки можно опустить. Исключение — выражение, начинающееся с `!`: в YAML это тег, поэтому нужно `${{ !cancelled() }}`.

→ [expert](expert.ru.md#if-начинается-с-)

</details>

<details><summary>2. Какой приоритет у `env` разных уровней?</summary>

Шаг перекрывает job, job — workflow: в примере `LEVEL=step`, затем `LEVEL=job`.

→ [basics](basics.ru.md#переменные-окружения-и-контекст-env)

</details>

<details><summary>3. Чем `inputs` отличается от `github.event.inputs`?</summary>

Контекст `inputs` сохраняет типы (boolean остаётся boolean), в `github.event.inputs` все значения — строки. `if: github.event.inputs.dry-run` истинно и при `'false'`.

→ [advanced](advanced.ru.md#inputs-и-githubeventinputs)

</details>

<details><summary>4. Как работает идиома `cond && 'a' || 'b'` и где она ломается?</summary>

`&&` и `||` возвращают операнд, а не boolean. Если `'a'` — пустая строка (ложное значение), результат всегда `'b'`.

→ [expert](expert.ru.md#тернарная-идиома-и-пустая-строка)

</details>

<details><summary>5. Как сравниваются значения разных типов?</summary>

Нестрогое равенство: при разных типах оба приводятся к числу (`null` → 0, `true` → 1, `''` → 0, строка — как JSON-число или NaN). Строки сравниваются без учёта регистра.

→ [expert](expert.ru.md#справочник)

</details>

<details><summary>6. Как запустить job, даже если зависимость упала, но не при отмене?</summary>

`if: ${{ !cancelled() }}` или `if: always()`. Первый вариант не запускает job, если запуск отменили.

→ [advanced](advanced.ru.md#результаты-needs-и-статусные-функции)

</details>

<details><summary>7. Какие значения у `needs.<id>.result`?</summary>

`success`, `failure`, `cancelled`, `skipped`.

→ [advanced](advanced.ru.md#результаты-needs-и-статусные-функции)

</details>

<details><summary>8. Как сделать матрицу, которая вычисляется во время запуска?</summary>

Job пишет JSON-массив в `$GITHUB_OUTPUT` и отдаёт его через `outputs`; следующий job задаёт `matrix.<ключ>: ${{ fromJSON(needs.plan.outputs.x) }}`.

→ [advanced](advanced.ru.md#динамическая-матрица)

</details>

<details><summary>9. Почему `matrix` нельзя использовать в `jobs.<id>.if`?</summary>

Условие job вычисляется до раскрытия матрицы; там доступны только `github`, `needs`, `vars`, `inputs`. Условие по матрице ставят на шаги.

→ [expert](expert.ru.md#matrix-и-env-в-условии-job)

</details>

<details><summary>10. Чем опасен фильтр `paths` для обязательных проверок?</summary>

Если workflow пропущен из-за фильтра, его проверка остаётся в статусе Pending, и PR с обязательной проверкой нельзя слить.

→ [advanced](advanced.ru.md#фильтры-путей-и-обязательные-проверки)

</details>

<details><summary>11. Что делает `concurrency` с `cancel-in-progress: true`?</summary>

В группе выполняется не больше одного запуска; новый запуск отменяет выполняющийся. Без `cancel-in-progress` новый ждёт, а более старый ожидающий заменяется новым.

→ [advanced](advanced.ru.md#concurrency)

</details>

<details><summary>12. Как поставить развёртывания в очередь, а не отменять?</summary>

`concurrency.queue: max` — до 100 ожидающих запусков в порядке FIFO. Вместе с `cancel-in-progress: true` это ошибка валидации.

→ [advanced](advanced.ru.md#concurrency)

</details>

<details><summary>13. Почему concurrency-группа `${{ github.ref }}` может отменять запуски другого workflow?</summary>

Имена групп общие для репозитория. В имя добавляют `github.workflow`.

→ [expert](expert.ru.md#общие-группы-concurrency)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Дальше: [06 · Секреты и окружения](../06-secrets-and-environments/overview.ru.md)
- Условия шагов и статусные функции: [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#условия-и-обработка-ошибок)

## Источники

- [GitHub Docs: Expressions — operators and comparisons](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions#operators)
- [GitHub Docs: Contexts reference — context availability](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts#context-availability)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Control the concurrency of workflows and jobs](https://docs.github.com/en/actions/how-tos/write-workflows/choose-when-workflows-run/control-workflow-concurrency)
- [actionlint: checks](https://github.com/rhysd/actionlint/blob/main/docs/checks.md)
