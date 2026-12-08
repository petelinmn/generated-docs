---
title: "CI for a Python project: basics"
lang: en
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

# CI for a Python project: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The minimal working solution: install uv, synchronise the environment and run the tests.

## The project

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

## Locally first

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

`uv.lock` is committed: it pins the exact version of every package.

## The workflow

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

Recent `setup-uv` releases have no moving tag such as `@v10`: give the full version or a commit hash.

## Related materials

- [Advanced theory](advanced.en.md)
- [04 · Build and test](../../modules/04-build-and-test/overview.en.md)
- [09 · Quality gates](../../modules/09-quality-gates/overview.en.md)
- [Python packaging and uv](../../../python/modules/16-packaging/overview.en.md)
- [pytest](../../../python/modules/12-testing-pytest/overview.en.md)
- [pre-commit](../../tools/pre-commit/overview.en.md)

## Sources

- [uv in GitHub Actions](https://docs.astral.sh/uv/guides/integration/github/)
- [uv locking and syncing](https://docs.astral.sh/uv/concepts/projects/sync/)
- [setup-uv](https://github.com/astral-sh/setup-uv/blob/v10.4.2/README.md)
- [pytest exit codes](https://docs.pytest.org/en/stable/reference/exit-codes.html)
- [PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
- [PyPI Trusted Publishers](https://docs.pypi.org/trusted-publishers/using-a-publisher/)
