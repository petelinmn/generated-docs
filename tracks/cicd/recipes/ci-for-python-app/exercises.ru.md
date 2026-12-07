---
title: "Упражнения: CI для Python-проекта"
lang: ru
track: cicd
kind: recipe
doc: exercises
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Упражнения: CI для Python-проекта

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Порог покрытия

**Задача:** добейтесь провала при пороге 100%.

**Ожидаемый результат:** код 1 и сообщение о пороге.

<details><summary>Подсказка</summary>

`--cov-fail-under`.

</details>

<details><summary>Решение</summary>

```console
$ uv run pytest -q --cov=pricing --cov-fail-under=100
TOTAL                         4      1      2      1    67%
FAIL Required test coverage of 100% not reached. Total coverage: 66.67%
2 passed in 0.07s
$ echo $?
1
```

</details>

## 2. Пустой отбор

**Задача:** запустите pytest с фильтром без совпадений.

**Ожидаемый результат:** код 5.

<details><summary>Подсказка</summary>

`-k`.

</details>

<details><summary>Решение</summary>

```console
$ uv run pytest -q -k absent
2 deselected in 0.01s
$ echo $?
5
```

</details>

## 3. Три версии

**Задача:** workflow с матрицей по трём версиям, который не отменяет остальные при провале одной.

**Ожидаемый результат:** actionlint без замечаний.

<details><summary>Подсказка</summary>

`fail-fast`.

</details>

<details><summary>Решение</summary>

`.github/workflows/ci.yml`:

```yaml
on: pull_request
jobs:
  test:
    strategy:
      fail-fast: false
      matrix:
        python: ['3.13', '3.14', '3.15']
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
        with:
          python-version: ${{ matrix.python }}
      - run: uv run --locked pytest
```

</details>
