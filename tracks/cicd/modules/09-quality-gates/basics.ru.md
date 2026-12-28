---
title: "Quality gates: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-28
---

# Quality gates: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. Пример — проект `shop` из модуля 04 с намеренными проблемами.

## О чём этот модуль

Зелёный конвейер должен значить больше, чем «код запускается»: стиль, очевидные ошибки и покрытие тестами проверяют автоматически и без споров на ревью. Такая проверка, блокирующая слияние, называется контролем качества (quality gate). Модуль объясняет линтер и форматтер, порог покрытия, порядок проверок в PR и обязательные проверки защищённой ветки; сквозной сценарий реализует маленькие версии этих проверок на Python. Опирается на [модуль 04](../04-build-and-test/basics.ru.md) (задание с тестами) и [модуль 02](../02-git-workflows/basics.ru.md) (защищённая ветка и обязательные проверки).

К концу модуля читатель умеет:

- различать линтер и форматтер;
- задать порог покрытия и «храповик» (ratchet), не дающий качеству падать;
- расположить проверки от дешёвых к дорогим;
- сделать проверку обязательной для слияния.

## Что такое quality gate

Gate — job, который падает, если изменение не соответствует правилу. Сам по себе красный job ничего не запрещает: блокировку даёт **обязательная проверка** (required status check) в защите ветки или ruleset ([02 · Git для CI/CD](../02-git-workflows/advanced.ru.md#защита-веток)). Имя обязательной проверки — имя job (`lint`, `test`).

## Линтер и форматтер

Исходное состояние: в `price.py` лишний импорт, тесты без пустой строки между сторонними и своими импортами, покрытие не дотягивает.

```python
# price.py
import os


def total(items, discount=0.0):
    """Sum price * qty for (price, qty) pairs and apply a discount."""
    if not 0 <= discount < 1:
        raise ValueError("discount must be in [0, 1)")
    subtotal = sum(price * qty for price, qty in items)
    return round(subtotal * (1 - discount), 2)
```

```yaml
name: Quality gates
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
jobs:
  lint:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install ruff==0.17.6
      - run: ruff check --output-format=github .
      - run: ruff format --check .
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

```console
$ act push -W .github/workflows/gates.yml        # run 1
[Quality gates/lint]   ❗  ::error title=ruff (F401),file=…/price.py,line=1,col=8,endLine=1,endColumn=10::price.py:1:8: F401 `os` imported but unused%0A  help: Remove unused import: `os`
[Quality gates/lint]   ❗  ::error title=ruff (I001),file=…/tests/test_price.py,line=1,endLine=2::tests/test_price.py:1:1: I001 Import block is un-sorted or un-formatted%0A  help: Organize imports
[Quality gates/lint]   ❌  Failure - Main ruff check --output-format=github .
[Quality gates/test]   | Name       Stmts   Miss  Cover   Missing
[Quality gates/test]   | ----------------------------------------
[Quality gates/test]   | price.py       6      1    83%   7
[Quality gates/test]   | ----------------------------------------
[Quality gates/test]   | TOTAL          6      1    83%
[Quality gates/test]   | FAIL Required test coverage of 90% not reached. Total coverage: 83.33%
[Quality gates/test]   | 3 passed in 0.03s
[Quality gates/test]   ❌  Failure - Main pytest -q --cov=price --cov-report=term-missing --cov-fail-under=90
```

- `ruff check` — линтер: F401 (неиспользуемый импорт) и I001 (порядок импортов).
- `--output-format=github` печатает ошибки командами `::error file=…,line=…::` — на GitHub они становятся аннотациями в diff PR.
- Версия ruff закреплена: новая версия линтера с новыми правилами не должна внезапно ломать CI.

## Порог покрытия

`--cov-fail-under=90` делает код выхода ненулевым, если покрытие ниже 90%. В первом запуске не покрыта строка 7 — ветка `raise ValueError`. После удаления импорта и теста на неверную скидку:

```python
# tests/test_price.py
import pytest

from price import total


@pytest.mark.parametrize(
    "items, discount, expected",
    [
        ([(10.0, 2)], 0.0, 20.0),
        ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
        ([], 0.0, 0.0),
    ],
)
def test_total(items, discount, expected):
    assert total(items, discount) == expected


def test_discount_out_of_range():
    with pytest.raises(ValueError):
        total([(10.0, 1)], 1.5)
```

```console
$ act push -W .github/workflows/gates.yml        # run 2
[Quality gates/lint]   | 5  |
[Quality gates/lint]   |    - @pytest.mark.parametrize("items, discount, expected", [
[Quality gates/lint]   |    -     ([(10.0, 2)], 0.0, 20.0),
[Quality gates/lint]   |    -     ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
[Quality gates/lint]   |    -     ([], 0.0, 0.0),
[Quality gates/lint]   |    - ])
[Quality gates/lint]   | 6  + @pytest.mark.parametrize(
[Quality gates/lint]   | 7  +     "items, discount, expected",
[Quality gates/lint]   | 8  +     [
[Quality gates/lint]   | 9  +         ([(10.0, 2)], 0.0, 20.0),
[Quality gates/lint]   | 10 +         ([(10.0, 2), (5.5, 1)], 0.1, 22.95),
[Quality gates/lint]   | 11 +         ([], 0.0, 0.0),
[Quality gates/lint]   | 12 +     ],
[Quality gates/lint]   | 13 + )
[Quality gates/lint]   | 1 file would be reformatted, 1 file already formatted
[Quality gates/lint]   ❌  Failure - Main ruff format --check .
[Quality gates/test]   | Required test coverage of 90% reached. Total coverage: 100.00%
[Quality gates/test]   | 4 passed in 0.03s
[Quality gates/test] 🏁  Job succeeded
```

Тесты прошли с покрытием 100%, но упал форматтер: `ruff format --check` не меняет файлы, а показывает diff и падает. Это и было в тестах — ручное форматирование списка. После форматирования (файл выше уже в нужном виде):

```console
$ act push -W .github/workflows/gates.yml        # run 3
[Quality gates/test]   | price.py       5      0   100%
[Quality gates/test]   | Required test coverage of 90% reached. Total coverage: 100.00%
[Quality gates/test]   | 4 passed in 0.04s
[Quality gates/test] 🏁  Job succeeded
[Quality gates/lint]   | 2 files already formatted
[Quality gates/lint] 🏁  Job succeeded
```

## Порядок гейтов в PR

| Проверка | Быстро? | На каждом PR |
|---|---|---|
| Форматтер, линтер | секунды | да |
| Юнит-тесты + покрытие | секунды-минуты | да |
| Сборка образа | минуты | да, без публикации ([08 · Контейнеры в CI](../08-containers-in-ci/basics.ru.md#публикация-в-ghcr)) |
| CodeQL, аудит зависимостей | минуты | да + по расписанию |

## Типичные ошибки новичков

- ❌ Гейт не отмечен обязательным → ✅ required status check с именем job.
- ❌ Незакреплённая версия линтера → ✅ `ruff==0.17.6` или lock-файл.
- ❌ Порог покрытия 100% → ✅ чуть ниже текущего уровня, повышать постепенно.
- ❌ `ruff format` в CI (меняет файлы и «проходит») → ✅ `ruff format --check`.
- ❌ Всё в одном job → ✅ отдельные `lint` и `test`: видно, что именно упало.

## Аналогия: контроль на входе в цех

Контролёр на входе проверяет пропуск (быстро), спецодежду (быстро), и только потом отправляет на медосмотр (долго). Если нет пропуска, медосмотр не нужен. Порог — «не меньше 80% инструкций прочитано»; храповик — «не меньше, чем было вчера», чтобы уровень только рос.

```mermaid
flowchart LR
  P[PR] --> F[format check: seconds]
  F --> L[lint: seconds]
  L --> U[unit tests: minutes]
  U --> I[integration: long]
  I --> M[merge allowed]
```

## Сценарий: три проверки и порядок

`lint_unused_imports` разбирает код через `ast` и находит неиспользуемые импорты — это работа линтера. `format_long_lines` проверяет длину строк — упрощённый форматтер. `coverage_gate` применяет порог и храповик. `pipeline_minutes` сравнивает время до обнаружения ошибки при разном порядке проверок. Скрипт `gates.py` использует только стандартную библиотеку (Python 3.13); реальные проверки выполняют `ruff` и `coverage.py`:

```python
import ast

SOURCE = (
    "import os\n"
    "import sys\n"
    "\n"
    "def total(items):\n"
    "    return sum(items)  # " + "x" * 80 + "\n"
)

def lint_unused_imports(src):
    tree = ast.parse(src)
    imported = {a.asname or a.name for n in ast.walk(tree) if isinstance(n, ast.Import) for a in n.names}
    used = {n.id for n in ast.walk(tree) if isinstance(n, ast.Name)}
    return sorted(imported - used)

def format_long_lines(src, limit=88):
    return [i for i, line in enumerate(src.splitlines(), 1) if len(line) > limit]

def coverage_gate(percent, threshold, baseline=None):
    if percent < threshold:
        return f"FAIL: {percent}% < threshold {threshold}%"
    if baseline is not None and percent < baseline:
        return f"FAIL: {percent}% fell below the baseline {baseline}% (ratchet)"
    return "ok"

print("unused imports:", lint_unused_imports(SOURCE))
print("long lines:", format_long_lines(SOURCE))
print("coverage 79 / threshold 80:", coverage_gate(79, 80))
print("coverage 85 / baseline 90 :", coverage_gate(85, 80, baseline=90))
print("coverage 91 / baseline 90 :", coverage_gate(91, 80, baseline=90))

# Ordering: cheap checks first give feedback sooner and waste fewer minutes.
def pipeline_minutes(gates, failing):
    spent = 0
    for name, minutes in gates:
        spent += minutes
        if name == failing:
            return spent
    return spent
slow_first = [("integration", 12), ("tests", 4), ("lint", 1)]
fast_first = [("lint", 1), ("tests", 4), ("integration", 12)]
print("lint fails, slow first:", pipeline_minutes(slow_first, "lint"), "min | fast first:", pipeline_minutes(fast_first, "lint"), "min")
```

```text
unused imports: ['os', 'sys']
long lines: [5]
coverage 79 / threshold 80: FAIL: 79% < threshold 80%
coverage 85 / baseline 90 : FAIL: 85% fell below the baseline 90% (ratchet)
coverage 91 / baseline 90 : ok
lint fails, slow first: 17 min | fast first: 1 min
```

### Разбор

- Линтер нашёл `os` и `sys`: они импортированы, но не используются. Линтер ищет вероятные ошибки и плохие практики, а форматтер лишь приводит вид к единому: найденная пятая строка длиннее 88 символов.
- Покрытие: 79% при пороге 80% — отказ. Второй случай интереснее: 85% выше порога 80%, но ниже достигнутых 90% — храповик отклоняет изменение, потому что покрытие упало. Так порог со временем растёт сам, а не остаётся на уровне, выбранном при внедрении.
- Порядок: если упала проверка `lint`, при порядке «дорогие первыми» до ответа проходит 17 минут (12 + 4 + 1), а при «дешёвые первыми» — одна. Быстрая обратная связь экономит и время разработчика, и ресурсы раннеров.

## Когда что использовать

| Проверка | Подходит | Не подходит, лучше |
|---|---|---|
| форматтер в CI (`--check`) | единый стиль без споров | форматирует локально: достаточно хука перед коммитом |
| линтер | типичные ошибки, неиспользуемые имена | решения о дизайне: ревью людей |
| порог покрытия | защита от падения тестов | цель «100%»: стимулирует пустые тесты |
| храповик покрытия | постепенный рост в старом проекте | новый проект с высоким порогом сразу |

Сравнение: покрытие измеряет, какие строки выполнены, а не проверены, поэтому оно дополняет, но не заменяет хорошие тесты; для оценки качества тестов используют мутационное тестирование. Наборы проверок безопасности — в [безопасности конвейера](../14-pipeline-security/basics.ru.md).

## Попробуйте сами

1. Измените порог в `coverage_gate(79, 70)`. Что вернётся?
2. Уберите импорт `sys` из `SOURCE`. Что найдёт линтер?
3. Почему «100% покрытия» плохая цель?

<details>
<summary>Ответы</summary>

1. `ok`: 79% не ниже порога 70%, а храповик не задан.
2. Только `['os']`.
3. Покрытие можно набрать тестами без проверок (`assert`): строки выполнены, но ошибки не ловятся. Метрика, ставшая целью, перестаёт отражать качество.

</details>

## Итоги

- Quality gate — автоматическая проверка, блокирующая слияние.
- Форматтер приводит вид к единому, линтер ищет вероятные ошибки.
- Порог покрытия защищает от падения, храповик — от медленного ухудшения.
- Дешёвые проверки идут первыми, чтобы ошибка находилась быстро.

**Дальше:** изменение принято; как пометить версию и выпустить её с понятным номером — в модуле [«Выпуски и версионирование»](../10-releases-and-versioning/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Тесты и матрица: [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md)
- Аннотации и команды workflow: [03 · Основы GitHub Actions](../03-github-actions-basics/advanced.ru.md#команды-workflow)

## Источники

- [Ruff: The Ruff Linter](https://docs.astral.sh/ruff/linter/)
- [Ruff: The Ruff Formatter](https://docs.astral.sh/ruff/formatter/)
- [pytest-cov: configuration](https://pytest-cov.readthedocs.io/en/latest/config.html)
- [GitHub Docs: About protected branches — required status checks](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches#require-status-checks-before-merging)
