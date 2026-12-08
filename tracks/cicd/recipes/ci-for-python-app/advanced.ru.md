---
title: "CI для Python-проекта: продвинутая теория"
lang: ru
track: cicd
kind: recipe
doc: advanced
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI для Python-проекта: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Линтер, формат и типы

```console
$ uv run ruff check
All checks passed!
$ uv run ruff format --check
2 files already formatted
$ uv run mypy src tests
Success: no issues found in 2 source files
```

Тот же код с лишним импортом и неверным типом возврата:

```console
$ uv run ruff check --output-format concise
src/pricing/__init__.py:1:8: F401 `os` imported but unused
Found 1 error.
$ uv run ruff format --check
unformatted: File would be reformatted
 --> src/pricing/__init__.py:6:26
  |
5 |     if not 0 <= percent <= 100:
  -         raise ValueError('percent must be between 0 and 100')
6 +         raise ValueError("percent must be between 0 and 100")
7 |     return str(price - price * percent / 100)
  |

1 file would be reformatted, 1 file already formatted
$ uv run mypy src
src/pricing/__init__.py:7: error: Incompatible return value type (got "str", expected "float")  [return-value]
Found 1 error in 1 file (checked 1 source file)
```

В Actions формат `github` превращает находки в аннотации у строк pull request:

```console
$ uv run ruff check --output-format github
::error title=ruff (F401),file=src/pricing/__init__.py,line=1,col=8,endLine=1,endColumn=10::src/pricing/__init__.py:1:8: F401 `os` imported but unused%0A  help: Remove u…
```

## Покрытие и отчёты

```console
$ uv run pytest -q --cov=pricing --cov-report=term-missing --cov-fail-under=90
Name                      Stmts   Miss Branch BrPart  Cover   Missing
src/pricing/__init__.py       4      1      2      1    67%   3
TOTAL                         4      1      2      1    67%
FAIL Required test coverage of 90% not reached. Total coverage: 66.67%
2 passed in 0.06s
$ echo $?
1
```

Строка с `raise` не выполняется, и порог 90% не достигнут. Отчёты для артефактов:

```console
$ uv run pytest -q --junitxml=reports/junit.xml --cov=pricing --cov-report=xml:reports/coverage.xml
Coverage XML written to file reports/coverage.xml
2 passed in 0.09s
```

## Устаревший lock-файл

Зависимость добавили в `pyproject.toml`, а `uv lock` не выполнили:

```console
$ uv sync --locked
error: The lockfile at `uv.lock` needs to be updated, but `--locked` was provided.
  cause: Requirements for `pricing==0.1.0` differ; added: six

hint: To update the lockfile, run `uv lock`.
```

`--frozen` ведёт себя иначе: берёт lock как есть и не замечает расхождения:

```console
$ uv sync --frozen
   Building pricing @ file:///.
      Built pricing @ file:///.
Installed 1 package in 8ms
 ~ pricing==0.1.0 (from file:///.)
$ uv run --no-sync python -c "import six"
ModuleNotFoundError: No module named 'six'
```

В CI используйте `--locked`.

## Полный workflow

`.github/workflows/ci.yml`:

```yaml
name: ci
on:
  push:
    branches: [main]
  pull_request:
permissions:
  contents: read
concurrency:
  group: ci-${{ github.ref }}
  cancel-in-progress: ${{ github.event_name == 'pull_request' }}
jobs:
  lint:
    runs-on: ubuntu-latest
    timeout-minutes: 10
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
        with:
          enable-cache: true
      - run: uv sync --locked
      - run: uv run ruff check --output-format github
      - run: uv run ruff format --check
      - run: uv run mypy src tests
  test:
    runs-on: ubuntu-latest
    timeout-minutes: 15
    strategy:
      fail-fast: false
      matrix:
        python: ['3.14', '3.15']
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
        with:
          enable-cache: true
          python-version: ${{ matrix.python }}
      - run: uv sync --locked
      - run: >
          uv run pytest
          --junitxml=reports/junit.xml
          --cov=pricing --cov-report=xml:reports/coverage.xml
      - uses: actions/upload-artifact@v7
        if: ${{ !cancelled() }}
        with:
          name: reports-${{ matrix.python }}
          path: reports/
```

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Сборка и тесты](../../modules/04-build-and-test/overview.ru.md)
- [09 · Проверки качества](../../modules/09-quality-gates/overview.ru.md)
- [Упаковка и uv в Python](../../../python/modules/16-packaging/overview.ru.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.ru.md)
- [pre-commit](../../tools/pre-commit/overview.ru.md)

## Источники

- [uv in GitHub Actions](https://docs.astral.sh/uv/guides/integration/github/)
- [uv locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [setup-uv](https://github.com/astral-sh/setup-uv/blob/v10.4.2/README.md)
- [pytest exit codes](https://docs.pytest.org/en/stable/reference/exit-codes.html)
- [PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
- [PyPI Trusted Publishers](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
