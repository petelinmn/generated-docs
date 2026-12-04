---
title: "Testing with pytest: basics"
lang: en
track: python
kind: module
doc: basics
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Testing with pytest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [04 · Modules and packages](../04-modules-and-packages/basics.en.md) and [06 · Exceptions](../06-exceptions-and-context-managers/basics.en.md). The examples were run on Python 3.15.2 and pytest 9.2.0; the run time in the output is replaced with `…s`. Installation: `uv add --dev pytest`.

## A first test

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

pytest collects files `test_*.py` (or `*_test.py`), and in them — functions `test_*` and methods `test_*` of classes `Test*`. A dot is a passed test, `F` — failed, `E` — an error in setup, `s` — skipped, `x` — an expected failure.

## When a test fails

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a - b  # bug


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_calc.py`:

```python
from calc import add


def test_add():
    assert add(2, 3) == 5


def test_dict():
    got = {"name": "ann", "age": 31, "city": "Paris"}
    assert got == {"name": "ann", "age": 32, "city": "Paris"}
```

```console
$ uv run pytest -q
FF                                                                       [100%]
================================== FAILURES ===================================
__________________________________ test_add ___________________________________

    def test_add():
>       assert add(2, 3) == 5
E       assert -1 == 5
E        +  where -1 = add(2, 3)

test_calc.py:5: AssertionError
__________________________________ test_dict __________________________________

    def test_dict():
        got = {"name": "ann", "age": 31, "city": "Paris"}
>       assert got == {"name": "ann", "age": 32, "city": "Paris"}
E       AssertionError: assert {'name': 'ann...ity': 'Paris'} == {'name': 'ann...ity': 'Paris'}
E         
E         Omitting 2 identical items, use -vv to show
E         Differing items:
E         {'age': 31} != {'age': 32}
E         Use -v to get more diff

test_calc.py:10: AssertionError
=========================== short test summary info ===========================
FAILED test_calc.py::test_add - assert -1 == 5
FAILED test_calc.py::test_dict - AssertionError: assert {'name': 'ann...ity':...
2 failed in …s
```

pytest shows the values of subexpressions (`add(2, 3)` returned `-1`) and the difference between dicts. Read the report from the bottom: the `short test summary` lists the failed tests.

## Exceptions and approximate comparison

`calc.py`:

```python
def add(a: float, b: float) -> float:
    return a + b


def divide(a: float, b: float) -> float:
    if b == 0:
        raise ZeroDivisionError("cannot divide by zero")
    return a / b
```

`test_raises.py`:

```python
import pytest

from calc import add, divide


def test_divide_by_zero():
    with pytest.raises(ZeroDivisionError, match="divide by zero"):
        divide(1, 0)


def test_float():
    assert add(0.1, 0.2) != 0.3                      # binary floating point
    assert add(0.1, 0.2) == pytest.approx(0.3)


def test_approx_collections():
    assert [0.1 + 0.2, 1 / 3] == pytest.approx([0.3, 0.3333333], rel=1e-6)
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 3 items

test_raises.py::test_divide_by_zero PASSED                               [ 33%]
test_raises.py::test_float PASSED                                        [ 66%]
test_raises.py::test_approx_collections PASSED                           [100%]

============================== 3 passed in …s ==============================
```

- `pytest.raises(Type, match=...)` — the test passes only if the exception occurred; `match` is a regular expression against the message.
- `pytest.approx` compares floating-point numbers with a tolerance (relative `1e-6` by default).

## Fixtures

`cart.py`:

```python
class Cart:
    def __init__(self) -> None:
        self.items: dict[str, int] = {}

    def add(self, name: str, qty: int = 1) -> None:
        if qty <= 0:
            raise ValueError("qty must be positive")
        self.items[name] = self.items.get(name, 0) + qty

    def total_qty(self) -> int:
        return sum(self.items.values())
```

`test_cart.py`:

```python
import pytest

from cart import Cart


@pytest.fixture
def cart() -> Cart:
    c = Cart()                 # a fresh object for every test
    c.add("pen", 2)
    return c


def test_add_new(cart):
    cart.add("book")
    assert cart.total_qty() == 3


def test_add_existing(cart):
    cart.add("pen", 3)
    assert cart.items == {"pen": 5}


def test_invalid_qty(cart):
    with pytest.raises(ValueError):
        cart.add("pen", 0)
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 3 items

test_cart.py::test_add_new PASSED                                        [ 33%]
test_cart.py::test_add_existing PASSED                                   [ 66%]
test_cart.py::test_invalid_qty PASSED                                    [100%]

============================== 3 passed in …s ==============================
```

A fixture is declared with `@pytest.fixture`, and a test receives its result by naming a parameter the same way. Each test gets a **new** object — tests do not affect each other.

## tmp_path

`report.py`:

```python
from pathlib import Path


def save_report(path: Path, rows: list[str]) -> int:
    path.write_text("\n".join(rows) + "\n", encoding="utf-8")
    return len(rows)
```

`test_report.py`:

```python
from report import save_report


def test_save_report(tmp_path):            # a unique temporary directory per test
    target = tmp_path / "out.txt"
    assert save_report(target, ["a", "b"]) == 2
    assert target.read_text(encoding="utf-8") == "a\nb\n"
```

```console
$ uv run pytest -q
.                                                                        [100%]
1 passed in …s
```

`tmp_path` is a built-in fixture: a unique temporary directory (`pathlib.Path`) for each test.

## parametrize

`text.py`:

```python
def slugify(text: str) -> str:
    return "-".join(text.lower().split())
```

`test_text.py`:

```python
import pytest

from text import slugify


@pytest.mark.parametrize(
    ("raw", "expected"),
    [
        ("Hello World", "hello-world"),
        ("  many   spaces ", "many-spaces"),
        ("UPPER", "upper"),
        ("", ""),
    ],
)
def test_slugify(raw, expected):
    assert slugify(raw) == expected
```

```console
$ uv run pytest -v
============================= test session starts =============================
platform win32 -- Python 3.15.2, pytest-9.2.0
collecting ... collected 4 items

test_text.py::test_slugify[Hello World-hello-world] PASSED               [ 25%]
test_text.py::test_slugify[  many   spaces -many-spaces] PASSED          [ 50%]
test_text.py::test_slugify[UPPER-upper] PASSED                           [ 75%]
test_text.py::test_slugify[-] PASSED                                     [100%]

============================== 4 passed in …s ==============================
```

One test — four cases, each with its own id in the report. Adding a case means adding a row to the table.

## Project structure

```text
my-project/
├── pyproject.toml
├── src/
│   └── shop/
│       ├── __init__.py
│       └── cart.py
└── tests/
    ├── conftest.py        shared fixtures
    ├── test_cart.py
    └── test_prices.py
```

With the `src` layout the package is installed into the environment (`uv sync`), and tests import it the same way users do ([04 · Modules and packages](../04-modules-and-packages/advanced.en.md)).

## Running

| Command | What it does |
|---|---|
| `uv run pytest` | all tests |
| `uv run pytest tests/test_cart.py` | one file |
| `uv run pytest tests/test_cart.py::test_add_new` | one test |
| `uv run pytest -k cart` | tests with `cart` in the name |
| `uv run pytest -v` / `-q` | verbose / quiet |
| `uv run pytest -x` | stop at the first failure |

## Common mistakes

- A file or function is not named by the pattern (`check_add`) — pytest does not find it.
- Tests depend on each other or on the run order.
- `assert` with a tuple: `assert (x, "msg")` is always true — the right form is `assert x, "msg"`.
- Comparing `float`s with `==`.
- A test checks the implementation (calls of internal methods), not the behaviour.

## Related materials

- [Advanced theory](advanced.en.md): fixtures, markers, monkeypatch, configuration
- [C#: unit testing](../../../csharp/modules/16-testing-unit/basics.en.md)

## Sources

- [pytest: Get Started](https://docs.pytest.org/en/stable/getting-started.html)
- [pytest: How to write and report assertions](https://docs.pytest.org/en/stable/how-to/assert.html)
- [pytest: About fixtures](https://docs.pytest.org/en/stable/explanation/fixtures.html)
- [pytest: How to parametrize](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [pytest: Good Integration Practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
