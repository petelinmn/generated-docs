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
updated: 2026-12-28
---

# Синтаксис workflow: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [03 · Основы GitHub Actions](../03-github-actions-basics/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`.

## О чём этот модуль

Статичный список команд не умеет различать ветку, событие и результат прошлых шагов, поэтому одну и ту же проверку нельзя применить и к PR, и к выпуску. В GitHub Actions для этого есть выражения `${{ … }}`, контексты (`github`, `env`, `matrix`, `secrets` и другие), функции и условия `if`. Модуль объясняет их и показывает, как они вычисляются; сквозной сценарий реализует на Python небольшой вычислитель выражений с подстановкой, сравнением, функциями статуса и пустой строкой для неизвестных ключей. Опирается на [модуль 03](../03-github-actions-basics/basics.ru.md) (структура workflow) и [модуль 04](../04-build-and-test/basics.ru.md), где уже встречались `${{ matrix.python }}` и ключи кэша.

К концу модуля читатель умеет:

- подставлять значения контекстов в команды и ключи;
- писать условия `if` с функциями статуса;
- объяснить, почему неизвестное свойство даёт пустую строку;
- помнить, что сравнение строк не учитывает регистр.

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

## Аналогия: бланк с подстановками

В бланке письма стоят поля «Уважаемый {имя}»: перед отправкой они заменяются данными адресата (контексты), а абзац «Если вы клиент с 2020 года…» печатается только при выполнении условия (`if`). Опечатка в названии поля не вызывает ошибку, а оставляет пустое место, поэтому её легко пропустить.

```mermaid
flowchart LR
  T["text with ${{ ... }}"] --> E[evaluator]
  C[contexts: github, env, matrix] --> E
  S[job status] --> E
  E --> R[substituted string or true/false]
```

## Сценарий: вычислитель выражений

`CTX` — набор контекстов. `lookup` ищет значение по пути и возвращает пустую строку для неизвестных свойств. `value` разбирает литерал, вызов функции или путь, `evaluate` обрабатывает `==`, `!=` и `&&`, а `interpolate` подставляет значения вместо `${{ … }}`. Это небольшая модель: настоящий язык выражений богаче (`||`, `!`, `format`, `hashFiles`, `fromJSON`). Скрипт `expr.py` использует только стандартную библиотеку (Python 3.13):

```python
import re

CTX = {
    "github": {"ref": "refs/heads/main", "event_name": "push", "actor": "ann"},
    "matrix": {"python": "3.13", "os": "ubuntu"},
    "env": {"LEVEL": "info"},
}

def lookup(path, ctx):
    cur = ctx
    for part in path.split("."):
        cur = cur.get(part, "") if isinstance(cur, dict) else ""   # unknown -> empty string
    return cur

def value(token, ctx, status):
    token = token.strip()
    if token.startswith("'") and token.endswith("'"):
        return token[1:-1]
    m = re.fullmatch(r"(\w+)\((.*)\)", token)
    if m:
        name, raw = m.groups()
        args = [value(a, ctx, status) for a in raw.split(",")] if raw.strip() else []
        funcs = {
            "startsWith": lambda s, p: str(s).lower().startswith(str(p).lower()),   # case-insensitive
            "contains": lambda s, p: str(p).lower() in str(s).lower(),
            "success": lambda: status == "success",
            "failure": lambda: status == "failure",
            "always": lambda: True,
        }
        return funcs[name](*args)
    return lookup(token, ctx)

def same(a, b):
    # GitHub compares strings ignoring case
    return str(a).lower() == str(b).lower() if isinstance(a, str) and isinstance(b, str) else a == b

def evaluate(expr, ctx, status="success"):
    """Supports: a == b, a != b, function calls, and && (a tiny subset of GitHub expressions)."""
    result = True
    for part in expr.split("&&"):
        if "==" in part:
            a, b = part.split("==")
            ok = same(value(a, ctx, status), value(b, ctx, status))
        elif "!=" in part:
            a, b = part.split("!=")
            ok = not same(value(a, ctx, status), value(b, ctx, status))
        else:
            ok = bool(value(part, ctx, status))
        result = result and ok
    return result

def interpolate(text, ctx):
    return re.sub(r"\$\{\{\s*(.*?)\s*\}\}", lambda m: str(value(m.group(1), ctx, "success")), text)

print(interpolate("py ${{ matrix.python }} on ${{ matrix.os }}, level ${{ env.LEVEL }}", CTX))
print("unknown key:", repr(interpolate("[${{ github.nothing }}]", CTX)))
print("main push:", evaluate("github.ref == 'refs/heads/main' && github.event_name == 'push'", CTX))
print("PR event:", evaluate("github.event_name == 'pull_request'", CTX))
print("branch prefix:", evaluate("startsWith(github.ref, 'refs/heads/')", CTX), "| case-insensitive:", evaluate("contains(github.actor, 'ANN')", CTX))
for status in ("success", "failure"):
    print(status, "-> default step runs:", evaluate("success()", CTX, status), "| cleanup always():", evaluate("always()", CTX, status), "| on failure:", evaluate("failure()", CTX, status))
print("case ignored:", evaluate("github.actor == 'ANN'", CTX))
```

```text
py 3.13 on ubuntu, level info
unknown key: '[]'
main push: True
PR event: False
branch prefix: True | case-insensitive: True
success -> default step runs: True | cleanup always(): True | on failure: False
failure -> default step runs: False | cleanup always(): True | on failure: True
case ignored: True
```

### Разбор

- Подстановка: `${{ matrix.python }}` заменено на `3.13`, `${{ env.LEVEL }}` — на `info`. Неизвестное `github.nothing` не вызвало ошибки, а дало пустую строку (`'[]'`): опечатка в имени тихо превращается в пустое значение, поэтому имена нужно проверять по документации контекстов.
- Условия: `push` в `main` даёт `True`, событие `pull_request` — `False`. Сравнение строк не различает регистр (`case ignored: True`): `ann` и `ANN` считаются равными, как в настоящих выражениях. `startsWith` и `contains` тоже без учёта регистра.
- Статус: в `success` шаг без `if` выполняется, а при `failure` — пропускается (`default step runs: False`); `always()` выполняется в обоих случаях, поэтому его используют для очистки и отправки отчётов. `failure()` истинна только после сбоя.

## Когда что использовать

| Конструкция | Подходит | Не подходит, лучше |
|---|---|---|
| `${{ … }}` в `run` | значения, не зависящие от пользователя | данные из PR/issue (`github.event.*`): передавайте через `env` |
| `if:` на шаге | пропуск шага по условию | сложная логика: вынести в скрипт |
| `always()` | очистка, отчёты | шаг, который не должен выполняться при отмене: `if: success() \|\| failure()` |
| `matrix.*` | значения матрицы | значения, которых нет в матрице: пустая строка |

Сравнение: в GitLab CI условия задаются через `rules:` ([модуль 12](../12-gitlab-ci/basics.ru.md)), а в Jenkins — кодом Groovy. Подстановка значений напрямую в `run` опасна для данных из PR: они превращаются в команды ([безопасность конвейера, модуль 14](../14-pipeline-security/basics.ru.md)).

## Попробуйте сами

1. Вычислите `github.actor == 'ANN'`. Что вернёт сравнение?
2. Вычислите `evaluate("failure()", CTX, "success")`. Когда это условие истинно?
3. Почему опечатка `${{ github.evnt_name }}` опасна?

<details>
<summary>Ответы</summary>

1. `True`: строки сравниваются без учёта регистра. Для регистрозависимой проверки нужен другой способ (например, команда в `run`).
2. `False`: функция истинна, только когда предыдущий шаг упал. Она нужна для уведомлений о сбое.
3. Ошибки нет: ключ даст пустую строку, условие `== 'push'` станет ложным, и шаг молча пропустится, а сборка будет выглядеть зелёной.

</details>

## Итоги

- Выражения `${{ … }}` подставляют значения контекстов и вычисляют условия.
- Неизвестное свойство даёт пустую строку, а не ошибку.
- Сравнения строк не учитывают регистр.
- `success()`, `failure()`, `always()` управляют шагами по результату предыдущих.

**Дальше:** значения бывают не только открытыми: пароли и токены требуют отдельного хранения — в модуле [«Секреты и окружения»](../06-secrets-and-environments/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md)

## Источники

- [GitHub Docs: Evaluate expressions in workflows and actions](https://docs.github.com/en/actions/reference/workflows-and-actions/expressions)
- [GitHub Docs: Contexts reference](https://docs.github.com/en/actions/reference/workflows-and-actions/contexts)
- [GitHub Docs: Workflow syntax — on.push.paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [GitHub Docs: Variables reference](https://docs.github.com/en/actions/reference/workflows-and-actions/variables)
