---
title: "Упражнения: Quality gates"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 09-quality-gates
part: 2
tags: [ci,quality-gates,linting,code-coverage,sast,codeql,dependabot,dependency-scanning]
versions: "GitHub Actions, ruff 0.17.6, pytest-cov 7.1, codeql-action@v4, dependency-review-action@v5, act 0.2.99"
status: draft
updated: 2026-12-04
---

# Упражнения: Quality gates

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Линтер, форматтер, тесты

**Задача:** workflow с двумя jobs: `lint` (ruff check с аннотациями и ruff format в режиме проверки, закреплённая версия) и `test` (pytest с порогом покрытия 90%).

**Ожидаемый результат:** на исходном коде `shop` с лишним импортом — красный `lint`; при покрытии 83% — красный `test`.

<details><summary>Подсказка</summary>

`--output-format=github`, `--check`, `--cov-fail-under`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Дотянуть покрытие

**Задача:** добавьте тест так, чтобы ветка `raise ValueError` была покрыта и `ruff format --check` проходил.

**Ожидаемый результат:** `Required test coverage of 90% reached. Total coverage: 100.00%`, `2 files already formatted`.

<details><summary>Подсказка</summary>

`pytest.raises(ValueError)`; список параметров — в формате ruff.

</details>

<details><summary>Решение</summary>

```python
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

</details>

## 3. 🟡 Безопасность в PR

**Задача:** добавьте CodeQL для Python (на PR, push в `main` и раз в неделю) и проверку зависимостей в PR, которая падает на уязвимостях уровня high и лицензиях вне списка MIT, Apache-2.0, BSD-3-Clause и пишет комментарий только при падении.

**Ожидаемый результат:** actionlint без замечаний; минимальные права в каждом workflow.

<details><summary>Подсказка</summary>

`security-events: write`; `fail-on-severity`, `allow-licenses`, `comment-summary-in-pr: on-failure`, `pull-requests: write`.

</details>

<details><summary>Решение</summary>

```yaml
name: CodeQL
on:
  push:
    branches: [main]
  pull_request:
  schedule:
    - cron: "0 4 * * 1"
jobs:
  analyze:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      security-events: write
    steps:
      - uses: actions/checkout@v7
      - uses: github/codeql-action/init@v4
        with:
          languages: python
      - uses: github/codeql-action/analyze@v4
```

```yaml
name: Dependency review
on: pull_request
permissions:
  contents: read
  pull-requests: write
jobs:
  review:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: actions/dependency-review-action@v5
        with:
          fail-on-severity: high
          allow-licenses: MIT, Apache-2.0, BSD-3-Clause
          comment-summary-in-pr: on-failure
```

</details>

## 4. 🔴 Dependabot

**Задача:** настройте еженедельные обновления pip (инструменты тестов и линтер — одним PR) и actions (версии не моложе 7 дней).

**Ожидаемый результат:** файл `.github/dependabot.yml` с двумя записями `updates`.

<details><summary>Подсказка</summary>

`groups.<имя>.patterns`, `cooldown.default-days`.

</details>

<details><summary>Решение</summary>

```yaml
version: 2
updates:
  - package-ecosystem: pip
    directory: "/"
    schedule:
      interval: weekly
    groups:
      dev-tools:
        patterns: ["pytest*", "ruff"]
  - package-ecosystem: github-actions
    directory: "/"
    schedule:
      interval: weekly
    cooldown:
      default-days: 7
```

</details>
