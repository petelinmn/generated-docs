---
title: "Testing with pytest"
lang: en
track: python
kind: module
doc: overview
slug: 12-testing-pytest
part: 2
levels: [1, 2, 3, 4]
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Testing with pytest

🌐 [Русский](overview.ru.md) · **English**

> pytest is the standard testing tool in Python: test functions with a plain `assert`, fixtures for preparing data, parametrization, markers and replacing dependencies.

## In short

A test is a function `test_*` in a file `test_*.py` that checks a result with a plain `assert`. pytest finds tests itself and on failure shows the values of both sides of the comparison. Preparing data and resources goes into **fixtures** — functions that pytest calls and passes into the test by parameter name. `parametrize` runs one test over a set of inputs.

## Key ideas

- A plain `assert` + a detailed report thanks to assert rewriting.
- Fixtures: dependency injection by name, `yield` for cleanup, scopes.
- `conftest.py` holds shared fixtures for a directory.
- `parametrize` is a table of cases instead of copying tests.
- `pytest.raises`, `pytest.approx`, `tmp_path`, `monkeypatch`, `capsys` are ready-made tools.
- Markers (`skip`, `xfail`, custom ones) and test selection: `-k`, `-m`, `--lf`.

## Minimal example

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a + b


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_calc.py`:

```python
from calc import add, divide


def test_add():
    assert add(2, 3) == 5


def test_divide():
    assert divide(10, 4) == 2.5
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

## When to use and when not

| Situation | Approach |
|---|---|
| Pure logic, functions, classes | unit tests with pytest |
| Code with files | `tmp_path` |
| Code with the environment, time, randomness | `monkeypatch` or passing the dependency as a parameter |
| External services (HTTP, DB) | mocks and integration tests ([13 · Advanced testing](../13-testing-advanced/overview.en.md)) |
| Checking properties on many inputs | property-based tests (Hypothesis, module 13) |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | test functions, assert, running and output, pytest.raises, approx, fixtures, tmp_path, parametrize |
| [2. Advanced theory](advanced.en.md) | fixture scopes, conftest.py, yield fixtures, markers, monkeypatch, capsys, configuration, coverage |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn python 12-testing-pytest level 5` |
| 6. Tests | not created yet — `/learn python 12-testing-pytest level 6` |

## Related materials

- Before: [11 · Files and I/O](../11-files-and-io/overview.en.md)
- Next: [13 · Advanced testing](../13-testing-advanced/overview.en.md)
- Analogues: [C#: unit testing](../../../csharp/modules/16-testing-unit/overview.en.md), [JavaScript: testing](../../../javascript/modules/15-testing/overview.en.md)
- [Testing in Go](../../../golang/modules/07-testing/overview.en.md)
