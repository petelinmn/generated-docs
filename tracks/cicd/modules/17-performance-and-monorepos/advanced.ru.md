---
title: "Скорость и монорепозитории: продвинутая теория"
lang: ru
track: cicd
kind: module
doc: advanced
slug: 17-performance-and-monorepos
part: 3
tags: [ci,github-actions,ci-performance,caching,monorepo,test-sharding,flaky-tests]
versions: "GitHub Actions, actions/cache@v6, act 0.2, Python 3.13"
status: draft
updated: 2026-12-28
---

# Скорость и монорепозитории: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md). Workflow монорепозитория запускался в act 0.2 (образ `catthehacker/ubuntu:act-latest`) в локальном git-репозитории; workflow с шардами проверен actionlint 1.7.12; скрипты — Python 3.13.

## Затронутые пакеты

Монорепозиторий с четырьмя пакетами; зависимости описаны в `deps.json`:

```json
{
  "core": [],
  "api": ["core"],
  "web": ["api"],
  "docs": []
}
```

Скрипт берёт изменённые файлы относительно базы и добавляет зависимые пакеты, пока список растёт:

```python
# scripts/affected.py
"""Packages affected by a change: changed packages plus everything that depends on them."""
import json
import subprocess
import sys

base = sys.argv[1] if len(sys.argv) > 1 else "origin/main"
deps = json.load(open("deps.json", encoding="utf-8"))
files = subprocess.run(["git", "diff", "--name-only", f"{base}...HEAD"],
                       capture_output=True, text=True, check=True).stdout.split()

changed = {f.split("/")[1] for f in files if f.startswith("packages/")}
if any(not f.startswith("packages/") for f in files):
    changed = set(deps)          # root files (CI config, lockfile) affect everything

affected = set(changed)
while True:                      # add dependents until nothing new appears
    more = {p for p, ds in deps.items() if affected & set(ds)} - affected
    if not more:
        break
    affected |= more

print(json.dumps(sorted(affected)))
```

```console
$ git checkout feature-core     # changed packages/core/README.md
$ python scripts/affected.py main
["api", "core", "web"]
$ git checkout feature-web      # changed packages/web/README.md
$ python scripts/affected.py main
["web"]
$ git checkout feature-docs     # changed packages/docs/README.md
$ python scripts/affected.py main
["docs"]
$ git checkout feature-ci       # changed .github/workflows/ci.yml
$ python scripts/affected.py main
["api", "core", "docs", "web"]
```

- Изменение `core` затрагивает `api` (зависит от core) и `web` (зависит от api).
- `web` и `docs` — листья: затронуты только они.
- Изменение CI-конфигурации или lock-файла — пересобираем всё: так безопаснее.
- `git diff base...HEAD` (три точки) сравнивает с общим предком — так же GitHub считает изменения PR. Нужна история: `fetch-depth: 0`.

## Итоговая проверка

Список пакетов становится динамической матрицей, а обязательной проверкой — один job `ci-ok`:

```yaml
name: CI
on:
  pull_request:
permissions:
  contents: read
concurrency:
  group: ci-${{ github.event.pull_request.number }}
  cancel-in-progress: true
jobs:
  changes:
    runs-on: ubuntu-latest
    outputs:
      packages: ${{ steps.affected.outputs.packages }}
    steps:
      - uses: actions/checkout@v7
        with:
          fetch-depth: 0
          persist-credentials: false
      - id: affected
        env:
          BASE: ${{ github.event.pull_request.base.sha }}
        run: echo "packages=$(python3 scripts/affected.py "$BASE")" >> "$GITHUB_OUTPUT"

  test:
    needs: changes
    if: needs.changes.outputs.packages != '[]'
    strategy:
      fail-fast: false
      matrix:
        package: ${{ fromJSON(needs.changes.outputs.packages) }}
    runs-on: ubuntu-latest
    steps:
      - env:
          PACKAGE: ${{ matrix.package }}
        run: echo "testing packages/$PACKAGE"

  ci-ok:                       # the only required check: it always runs
    needs: [changes, test]
    if: always()
    runs-on: ubuntu-latest
    steps:
      - env:
          CHANGES: ${{ needs.changes.result }}
          TEST: ${{ needs.test.result }}
        run: |
          echo "changes=$CHANGES test=$TEST"
          [[ "$CHANGES" == success && "$TEST" =~ ^(success|skipped)$ ]]
```

```console
$ act pull_request -e event.json      # branch feature-core
[CI/changes]   ⚙  ::set-output:: packages=["api", "core", "web"]
[CI/test-1 ]   | testing packages/api
[CI/test-2 ]   | testing packages/core
[CI/test-3 ]   | testing packages/web
[CI/ci-ok  ]   | changes=success test=success
[CI/ci-ok  ] 🏁  Job succeeded

$ act pull_request -e event.json      # a branch with an empty commit
[CI/changes]   ⚙  ::set-output:: packages=[]
[CI/ci-ok  ]   | changes=success test=skipped
[CI/ci-ok  ] 🏁  Job succeeded
```

Логика `ci-ok` на всех вариантах результата:

```console
$ for t in success skipped failure cancelled; do
>   CHANGES=success TEST=$t bash -c '[[ "$CHANGES" == success && "$TEST" =~ ^(success|skipped)$ ]]'
>   echo "test=$t -> exit $?"
> done
test=success -> exit 0
test=skipped -> exit 0
test=failure -> exit 1
test=cancelled -> exit 1
```

- Матрица из пустого списка — ошибка, поэтому `test` пропускается условием `!= '[]'`.
- `if: always()` — `ci-ok` выполняется, даже если `test` упал или пропущен; без него он сам был бы пропущен.
- В защите ветки обязателен только `ci-ok`: набор jobs `test` меняется от PR к PR, а имя `ci-ok` — нет.
- Готовое действие для того же — `dorny/paths-filter@v4`: фильтры путей в YAML, выходы `steps.<id>.outputs.<фильтр>` и `changes` (JSON-список сработавших фильтров) для матрицы.

## Разбиение тестов

Тесты делят на N параллельных jobs. Время конвейера определяет самый медленный шард, поэтому делят по длительности:

```python
# shard.py
"""Split test files into N shards by their recorded duration (greedy: longest first)."""
import heapq
import sys

DURATIONS = {  # seconds, e.g. from the JUnit XML of the previous run
    "test_api.py": 210, "test_db.py": 180, "test_auth.py": 95, "test_billing.py": 90,
    "test_search.py": 60, "test_utils.py": 20, "test_models.py": 15, "test_cli.py": 10,
}


def by_count(n: int) -> list[list[str]]:
    files = sorted(DURATIONS)                     # naive: same number of files per shard
    return [files[i::n] for i in range(n)]


def by_time(n: int) -> list[list[str]]:
    heap = [(0, i) for i in range(n)]             # (total seconds, shard index)
    shards: list[list[str]] = [[] for _ in range(n)]
    for name in sorted(DURATIONS, key=DURATIONS.get, reverse=True):
        total, i = heapq.heappop(heap)
        shards[i].append(name)
        heapq.heappush(heap, (total + DURATIONS[name], i))
    return shards


n = int(sys.argv[1]) if len(sys.argv) > 1 else 3
if len(sys.argv) > 2:                              # CI mode: print one shard's files
    print(" ".join(by_time(n)[int(sys.argv[2]) - 1]))
    sys.exit()
for title, split in (("by count", by_count(n)), ("by time", by_time(n))):
    totals = [sum(DURATIONS[f] for f in shard) for shard in split]
    print(f"{title:9} shards={totals} wall-clock={max(totals)}s")
print(f"serial: {sum(DURATIONS.values())}s")
```

```console
$ python shard.py 3
by count  shards=[280, 295, 105] wall-clock=295s
by time   shards=[220, 240, 220] wall-clock=240s
serial: 680s
$ python shard.py 4
by count  shards=[390, 110, 150, 30] wall-clock=390s
by time   shards=[210, 180, 140, 150] wall-clock=210s
serial: 680s
$ for i in 1 2 3; do echo "shard $i: $(python shard.py 3 $i)"; done
shard 1: test_api.py test_cli.py
shard 2: test_db.py test_search.py
shard 3: test_auth.py test_billing.py test_utils.py test_models.py
```

- По количеству файлов: с 4 шардами хуже, чем с 3 (390 с против 295) — два долгих файла попали в один шард.
- По времени: 240 с на 3 шардах, 210 с на 4 — предел задаёт самый долгий файл (`test_api.py`, 210 с).
- Длительности берут из JUnit XML прошлых запусков.

```yaml
name: Tests
on: pull_request
permissions:
  contents: read
jobs:
  test:
    strategy:
      fail-fast: false
      matrix:
        shard: [1, 2, 3]
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
        with:
          persist-credentials: false
      - uses: actions/setup-python@v7
        with:
          python-version: "3.13"
          cache: pip
      - run: pip install -r requirements.txt
      - env:
          SHARD: ${{ matrix.shard }}
        run: |
          files=$(python scripts/shard.py 3 "$SHARD")
          echo "shard $SHARD: $files"
          python -m pytest $files --junitxml="junit-$SHARD.xml"
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: junit-${{ matrix.shard }}
          path: junit-${{ matrix.shard }}.xml
```

## Нестабильные тесты

Тесты проходят в обычном порядке и падают в другом — из-за общего состояния:

```python
# test_cart.py
import unittest

CART: list[str] = []            # shared module state: the source of the flakiness


class CartTests(unittest.TestCase):
    def test_one_item(self):
        CART.append("book")
        self.assertEqual(len(CART), 1)

    def test_empty(self):
        self.assertEqual(CART, [])

    def test_pens(self):
        CART.extend(["pen", "pen"])
        self.assertEqual(CART.count("pen"), 2)
```

```python
# shuffle_run.py
"""Run the tests in a shuffled order with a fixed seed: an order-dependent test shows up."""
import random
import sys
import unittest

import test_cart

seed = int(sys.argv[1])
tests = list(unittest.defaultTestLoader.loadTestsFromModule(test_cart))
suite = list(tests[0])                 # the tests of CartTests
random.Random(seed).shuffle(suite)
test_cart.CART.clear()
result = unittest.TestResult()
unittest.TestSuite(suite).run(result)
order = [t._testMethodName for t in suite]
failed = [t._testMethodName for t, _ in result.failures]
print(f"seed={seed} order={order} failed={failed}")
```

```console
$ python -m unittest test_cart
...
Ran 3 tests in 0.000s

OK
$ for s in 1 2 3 4 5 6; do python shuffle_run.py $s; done
seed=1 order=['test_one_item', 'test_pens', 'test_empty'] failed=['test_empty']
seed=2 order=['test_one_item', 'test_pens', 'test_empty'] failed=['test_empty']
seed=3 order=['test_one_item', 'test_pens', 'test_empty'] failed=['test_empty']
seed=4 order=['test_pens', 'test_one_item', 'test_empty'] failed=['test_one_item', 'test_empty']
seed=5 order=['test_empty', 'test_one_item', 'test_pens'] failed=[]
seed=6 order=['test_one_item', 'test_empty', 'test_pens'] failed=['test_empty']
```

Исправление — каждый тест начинает с известного состояния:

```python
class CartTests(unittest.TestCase):
    def setUp(self):
        CART.clear()            # the fix: every test starts from a known state
```

```console
$ for s in 1 4 5 6; do python shuffle_fixed.py $s; done
seed=1 order=['test_one_item', 'test_pens', 'test_empty'] failed=[]
seed=4 order=['test_pens', 'test_one_item', 'test_empty'] failed=[]
seed=5 order=['test_empty', 'test_one_item', 'test_pens'] failed=[]
seed=6 order=['test_one_item', 'test_empty', 'test_pens'] failed=[]
```

- Перемешивание порядка с фиксированным seed воспроизводит падение: seed печатают в лог.
- Частые причины: общее состояние, время (`sleep`, таймауты, «сегодня»), сеть, порядок элементов в множествах и словарях из внешних источников, параллельный доступ.
- Порядок действий: найти по истории запусков, поместить в карантин (отдельный необязательный job), исправить, вернуть.

## Best practices

- Сначала измерить: длительности jobs и шагов за последние запуски.
- Кэш с ключом по lock-файлу; сохранение — из основной ветки.
- В монорепозитории — затронутые пакеты и одна итоговая проверка.
- Шарды по времени; отчёты JUnit — артефактом.
- Нестабильные тесты учитывать и чинить; не делать перезапуск постоянным.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [05 · Синтаксис workflow](../05-workflow-syntax/advanced.ru.md#динамическая-матрица) — динамическая матрица
- Изоляция тестов: [C#: модульные тесты](../../../csharp/modules/16-testing-unit/overview.ru.md), [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [GitHub Docs: Workflow syntax — needs and if](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#jobsjob_idneeds)
- [GitHub Docs: Workflow syntax — paths](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax#onpushpull_requestpull_request_targetpathspaths-ignore)
- [dorny/paths-filter](https://github.com/dorny/paths-filter)
- [GitHub Docs: Dependency caching reference](https://docs.github.com/en/actions/reference/workflows-and-actions/dependency-caching)
