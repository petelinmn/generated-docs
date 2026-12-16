---
title: "Организация тестов: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 11-test-organisation
part: 2
tags: [test-organisation, test-data-builder, pytest-markers, parallel-testing]
versions: "Python 3.15, pytest 9, pytest-xdist 3.9"
status: draft
updated: 2026-12-16
---

# Организация тестов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Маркеры

`pytest.ini`:

```text
[pytest]
addopts = --strict-markers
markers =
    slow: takes more than a second
```

```python
import time

import pytest


@pytest.mark.slow
def test_report_generation():
    time.sleep(1.1)


def test_fast():
    pass
```

```bash
python -m pytest -q -p no:cacheprovider -m "not slow" test_marks.py
```

```text
.                                                                        [100%]
1 passed, 1 deselected in 0.54s
```

`--strict-markers` превращает опечатку в ошибку:

```python
import pytest


@pytest.mark.slwo
def test_typo():
    pass
```

```bash
python -m pytest -q -p no:cacheprovider test_typo.py 2>&1 | grep -E "not found|error in"
```

```text
'slwo' not found in `markers` configuration option
ERROR test_typo.py - Failed: 'slwo' not found in `markers` configuration option
1 error in 0.61s
```

## Параллельный запуск

```python
import time

import pytest


@pytest.mark.parametrize("n", range(4))
def test_io_bound(n):
    time.sleep(1)
```

```bash
python -m pytest -p no:cacheprovider -n 4 -q test_parallel.py
```

```text
bringing up nodes...
bringing up nodes...

....                                                                     [100%]
4 passed in 3.47s
```

Четыре теста по секунде выполняются одновременно в четырёх процессах.

## Поиск медленных

```bash
python -m pytest -p no:cacheprovider --durations=2 -q test_marks.py
```

```text
..                                                                       [100%]
============================= slowest 2 durations =============================
1.10s call     test_marks.py::test_report_generation

(1 durations < 0.005s hidden.  Use -vv to show these durations.)
2 passed in 1.65s
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: Good integration practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
- [pytest: Marks](https://docs.pytest.org/en/stable/how-to/mark.html)
- [pytest-xdist](https://pytest-xdist.readthedocs.io/en/stable/)
- [.NET: Unit testing best practices](https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices)
