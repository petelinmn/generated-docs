---
title: "CI для Python-проекта: базовая теория"
lang: ru
track: cicd
kind: recipe
doc: basics
slug: ci-for-python-app
part: 2
tags: [cicd, github-actions, python, uv, pytest, ruff]
versions: "uv 0.13.13, Python 3.15 and 3.14, actionlint 1.7.12"
status: draft
updated: 2026-12-08
---

# CI для Python-проекта: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное рабочее решение: установить uv, синхронизировать окружение и запустить тесты.

## Проект

`pyproject.toml`:

```toml
[project]
name = "pricing"
version = "0.1.0"
requires-python = ">=3.14"
dependencies = []

[build-system]
requires = ["uv_build>=0.13,<0.14"]
build-backend = "uv_build"

[dependency-groups]
dev = ["mypy", "pytest", "pytest-cov", "ruff"]

[tool.ruff.lint]
select = ["E", "F", "I", "B"]

[tool.pytest.ini_options]
testpaths = ["tests"]
addopts = ["--strict-markers"]

[tool.coverage.run]
branch = true
```

`src/pricing/__init__.py`:

```python
def apply_discount(price: float, percent: int) -> float:
    if not 0 <= percent <= 100:
        raise ValueError("percent must be between 0 and 100")
    return price - price * percent / 100
```

`tests/test_discount.py`:

```python
import pytest

from pricing import apply_discount


@pytest.mark.parametrize(("percent", "expected"), [(0, 200), (10, 180)])
def test_applies_percent(percent: int, expected: float) -> None:
    assert apply_discount(200, percent) == expected
```

## Сначала локально

```console
$ uv lock
Resolved 16 packages in 8ms
$ uv sync --locked
   Building pricing @ file:///.
      Built pricing @ file:///.
Installed 16 packages in 2.00s
 + pricing==0.1.0 (from file:///.)
```

```console
$ uv run pytest -q
..                                                                                           [100%]
2 passed in 0.02s
```

`uv.lock` коммитится в репозиторий: он фиксирует точные версии всех пакетов.

## Workflow

`.github/workflows/ci.yml`:

```yaml
name: ci
on:
  push:
    branches: [main]
  pull_request:
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: astral-sh/setup-uv@v10.4.2
      - run: uv sync --locked
      - run: uv run pytest
```

У `setup-uv` последние выпуски не имеют плавающего тега вида `@v10`: указывайте полную версию или хэш коммита.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
