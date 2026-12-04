---
title: "Упражнения: Сборка и тесты в CI"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 04-build-and-test
part: 1
tags: [ci,github-actions,matrix,caching,artifacts,test-reports,pytest]
versions: "GitHub Actions (setup-python@v7, cache@v6, upload-artifact@v7, download-artifact@v8), Python 3.12–3.14, pytest 9.2, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Упражнения: Сборка и тесты в CI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 CI для проекта на pytest

**Задача:** напишите workflow для проекта `shop`: Python 3.12 и 3.13, кэш pip, тесты с отчётом JUnit, покрытие только на 3.13, отчёт сохраняется как артефакт даже при падении тестов.

**Ожидаемый результат:** два jobs, `3 passed` в обоих, таблица покрытия только в 3.13, артефакты `report-3.12` и `report-3.13`.

<details><summary>Подсказка</summary>

`include` с флагом `coverage`, `if: always()` у загрузки.

</details>

<details><summary>Решение</summary>

```yaml
name: Build and test
on:
  push:
    branches: [main]
  pull_request:
defaults:
  run:
    shell: bash
jobs:
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ["3.12", "3.13"]
        include:
          - python: "3.13"
            coverage: true
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-python@v7
        with:
          python-version: ${{ matrix.python }}
          cache: pip
          cache-dependency-path: requirements-dev.txt
      - run: pip install -r requirements-dev.txt
      - run: pytest -q --junitxml=report-${{ matrix.python }}.xml
      - if: matrix.coverage
        run: pytest -q --cov=price --cov-report=term
      - if: always()
        uses: actions/upload-artifact@v7
        with:
          name: report-${{ matrix.python }}
          path: report-${{ matrix.python }}.xml
          retention-days: 7
```

Для act замените `upload-artifact@v7` на `@v4` и запускайте с `--artifact-server-path`.

</details>

## 2. 🟡 Матрица с исключениями

**Задача:** матрица `python × db` (3.12, 3.13 × sqlite, postgres) без `3.12 + postgres`; комбинация `3.13 + postgres` помечена экспериментальной и может падать; добавьте отдельную комбинацию `3.14 + sqlite`.

**Ожидаемый результат:** четыре jobs: `3.12 sqlite`, `3.13 sqlite`, `3.13 postgres experimental=true`, `3.14 sqlite`.

<details><summary>Подсказка</summary>

`exclude`, `include`, `continue-on-error` с выражением.

</details>

<details><summary>Решение</summary>

```yaml
name: Matrix
on: workflow_dispatch
jobs:
  test:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        python: ["3.12", "3.13"]
        db: [sqlite, postgres]
        exclude:
          - python: "3.12"
            db: postgres
        include:
          - python: "3.13"
            db: postgres
            experimental: true
          - python: "3.14"
            db: sqlite
    continue-on-error: ${{ matrix.experimental == true }}
    steps:
      - run: echo "python=${{ matrix.python }} db=${{ matrix.db }} experimental=${{ matrix.experimental }}"
```

</details>

## 3. 🟡 Кэш с частичным восстановлением

**Задача:** закэшируйте папку `~/.cache/demo` по хешу `requirements-dev.txt` с запасным префиксом; шаг заполнения кэша должен выполняться при промахе и при частичном восстановлении.

**Ожидаемый результат:** запуск 1 — `cache-hit=` и `filled cache`; запуск 2 — `cache-hit=true`, шаг пропущен; после изменения файла — `cache-hit=false` и `filled cache`.

<details><summary>Подсказка</summary>

Сравнивайте с `'true'`, а не с `'false'`.

</details>

<details><summary>Решение</summary>

```yaml
name: Cache
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - id: cache
        uses: actions/cache@v6
        with:
          path: ~/.cache/demo
          key: deps-${{ runner.os }}-${{ hashFiles('requirements-dev.txt') }}
          restore-keys: |
            deps-${{ runner.os }}-
      - run: echo "cache-hit=${{ steps.cache.outputs.cache-hit }}"
      - if: steps.cache.outputs.cache-hit != 'true'
        run: mkdir -p ~/.cache/demo && date -u +%s > ~/.cache/demo/stamp && echo "filled cache"
```

</details>

## 4. 🔴 Сборка и проверка в разных jobs

**Задача:** job `build` создаёт `dist/app.txt`, job `verify` на другой машине печатает его содержимое.

**Ожидаемый результат:** `verify` выводит `app v1`.

<details><summary>Подсказка</summary>

`needs`, `upload-artifact`, `download-artifact` с тем же `name`.

</details>

<details><summary>Решение</summary>

```yaml
name: Pass
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - run: mkdir -p dist && echo "app v1" > dist/app.txt
      - uses: actions/upload-artifact@v7
        with:
          name: dist
          path: dist/
  verify:
    needs: build
    runs-on: ubuntu-latest
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: dist
          path: dist
      - run: cat dist/app.txt
```

</details>
