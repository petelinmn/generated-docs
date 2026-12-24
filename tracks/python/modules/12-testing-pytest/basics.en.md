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
updated: 2026-12-24
---

# Testing with pytest: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [04 · Modules and packages](../04-modules-and-packages/basics.en.md), [06 · Exceptions and context managers](../06-exceptions-and-context-managers/basics.en.md) · **Time:** ~2.5 h

## What this module is about

The shop of the previous modules can already count orders, reserve stock and recalculate prices. Every change risks breaking what worked: the discount was fixed — the total shifted; stock was changed — reservation stopped working. Checking all functionality by hand after each edit is slow and unreliable. An automated test is a small program that calls code and compares the result with the expected one; a test suite is run with one command in seconds.

By the end of the module the reader can:

- write tests in pytest and read a failure report;
- check exceptions and approximate numbers;
- prepare data through fixtures and temporary files (`tmp_path`);
- multiply tests through `parametrize` and replace dependencies.

## How a test works

An analogy: a test is a control sample at a factory. The sample has a known correct result; after every change of equipment it is run through the machine and compared. A discrepancy is a signal that something in the machine was broken, on the same day rather than a month later.

Every test follows the scheme "prepare — act — check" (arrange — act — assert):

```mermaid
flowchart LR
    A["Arrange: create an order, fill stock"] --> B["Act: call the code under test"]
    B --> C["Assert: result == expected"]
```

Definitions:

- **Test** — a `test_*` function in which `assert` checks an expectation; if the condition is false, the test fails.
- **Fixture** — a function preparing data or an environment for a test.
- **Fake (mock)** — a simplified replacement for a real dependency (network, time) that makes a test fast and repeatable.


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

## A scenario: tests for an order and stock

The shop code (`shop.py`):

```python
from dataclasses import dataclass, field


class OutOfStock(Exception):
    pass


@dataclass
class Order:
    items: list[tuple[str, float, int]] = field(default_factory=list)
    discount_pct: float = 0.0

    def add(self, name: str, price: float, qty: int = 1) -> None:
        if qty < 1:
            raise ValueError("qty must be >= 1")
        self.items.append((name, price, qty))

    def total(self) -> float:
        raw = sum(p * q for _, p, q in self.items)
        return round(raw * (1 - self.discount_pct / 100), 2)


def reserve(stock: dict[str, int], name: str, qty: int) -> None:
    if stock.get(name, 0) < qty:
        raise OutOfStock(name)
    stock[name] -= qty


def price_in(currency: str, amount: float, get_rate) -> float:
    return round(amount * get_rate(currency), 2)
```

The tests (`test_shop.py`):

```python
import pytest
from shop import Order, OutOfStock, price_in, reserve


@pytest.fixture
def order():
    o = Order()
    o.add("mouse", 12.5, 2)
    o.add("cable", 3.0)
    return o


def test_total_without_discount(order):
    assert order.total() == 28.0


def test_total_with_discount(order):
    order.discount_pct = 10
    assert order.total() == 25.2


@pytest.mark.parametrize("qty", [0, -1])
def test_add_rejects_bad_qty(qty):
    with pytest.raises(ValueError, match="qty"):
        Order().add("pen", 1.0, qty)


def test_reserve_reduces_stock():
    stock = {"mouse": 5}
    reserve(stock, "mouse", 2)
    assert stock == {"mouse": 3}


def test_reserve_out_of_stock():
    stock = {"mouse": 1}
    with pytest.raises(OutOfStock):
        reserve(stock, "mouse", 2)
    assert stock == {"mouse": 1}


def test_price_in_uses_rate():
    fake_rate = lambda currency: {"USD": 1.1}[currency]
    assert price_in("USD", 100.0, fake_rate) == 110.0


def test_price_in_calls_rate_provider():
    calls = []

    def fake(currency):
        calls.append(currency)
        return 2.0

    assert price_in("EUR", 10.0, fake) == 20.0
    assert calls == ["EUR"]
```

```console
$ pytest -v
test_shop.py::test_total_without_discount PASSED
test_shop.py::test_total_with_discount PASSED
test_shop.py::test_add_rejects_bad_qty[0] PASSED
test_shop.py::test_add_rejects_bad_qty[-1] PASSED
test_shop.py::test_reserve_reduces_stock PASSED
test_shop.py::test_reserve_out_of_stock PASSED
test_shop.py::test_price_in_uses_rate PASSED
test_shop.py::test_price_in_calls_rate_provider PASSED
============================== 8 passed in 0.15s ==============================
```

### Walkthrough

- The `order` fixture is created anew for each test that requests it as a parameter. Tests do not affect each other: a discount changed in one is not visible in another.
- `parametrize` turns one test into two with identifiers `[0]` and `[-1]`: the output shows which variant failed.
- `pytest.raises(ValueError, match="qty")` checks both the exception type and the message text (a regular expression).
- In `test_reserve_out_of_stock` the **immutability** of stock is also checked after the error — the test protects not only against the absence of an error but also against side effects.
- `price_in` accepts a function for getting the rate: instead of going to the network the test passes a fake. Thanks to this the test is fast, independent of the internet and always gives the same result. The technique is called dependency injection: code receives a dependency as a parameter and so can be tested. The list `calls` allows checking not only the result but also how the dependency was called.
- Test names describe behaviour (`test_reserve_out_of_stock`), so a failure report makes clear at once what broke.

## Checking side effects: output, logs, environment variables

Not every function returns a value: some print, some write to a log, some read settings from the environment. pytest has built-in fixtures for such cases.

```python
import logging
import os


def greet(name):
    print(f"hello, {name}")
    logging.getLogger("shop").warning("greeted %s", name)


def config_dir():
    return os.environ.get("SHOP_DIR", "/default")


def test_prints(capsys):
    greet("ann")
    out = capsys.readouterr().out
    assert out == "hello, ann\n"


def test_logs(caplog):
    with caplog.at_level(logging.WARNING, logger="shop"):
        greet("bob")
    assert "greeted bob" in caplog.text


def test_env(monkeypatch):
    monkeypatch.setenv("SHOP_DIR", "/tmp/x")
    assert config_dir() == "/tmp/x"


def test_env_restored():
    assert config_dir() == "/default"
```

```console
$ pytest -q
....                                                                     [100%]
4 passed in 0.05s
```

- `capsys` intercepts everything the test printed; `readouterr()` returns what was accumulated in `.out` and `.err`.
- `caplog` collects logging records to check that the needed warning was written.
- `monkeypatch` temporarily changes an environment variable, an object's attribute or a dictionary and **automatically restores** the previous value after the test: so `test_env_restored` sees the original data. `os.environ` must not be changed directly in a test: the change would stay and affect neighbours.

## What and how much to test

There should be as many tests as needed so that at least one fails on a breakage, but not so many that any harmless change breaks dozens. Practical landmarks:

1. For each function — a typical case, boundary values (zero, empty, maximum) and erroneous inputs.
2. Check behaviour, not construction: a test `total() == 28.0` survives a rewrite of the implementation, while a test that checks which internal methods were called breaks on every refactoring.
3. One test — one reason to fail. A test with ten `assert`s hides which of them is more important.
4. A test found failing when fixing a bug is the best: first write a test reproducing the bug, then fix the code, and the error will not return unnoticed.
5. Tests must be fast and independent of run order, time and network: then they are run on every change.

## When to use what

| Task | Tool | Why |
|---|---|---|
| one test with several inputs | `@pytest.mark.parametrize` | do not copy code |
| shared data for several tests | `@pytest.fixture` | preparation in one place |
| check an exception | `pytest.raises` | the test fails if there is no error |
| floating-point numbers | `pytest.approx` | comparison with tolerance |
| temporary files | `tmp_path` | an isolated directory |
| an external service, time, randomness | replacing the dependency | the test is fast and repeatable |
| check logic without an interpreter at hand | a debugging `print` | temporary, not as a test |

Comparison with other languages: pytest uses a plain `assert` and functions, whereas xUnit in C# relies on classes and `Assert.Equal` methods; `parametrize` corresponds to `[Theory]` with `[InlineData]` ([C#: testing](../../../csharp/modules/16-testing-unit/overview.en.md)). Python's built-in `unittest` is similar to xUnit but requires more boilerplate.

## Try it yourself

1. In `test_total_with_discount` replace the expected `25.2` with `25.3` and run the test. How to read the report?
2. Add a test that a 100 % discount gives a total of `0.0`.
3. How to check that `price_in` is called exactly once?
4. What happens to the `order` fixture if it is made `scope="module"` and one test changes `discount_pct`?

<details>
<summary>Answers</summary>

1. The report shows the `>` line with the failed `assert`, then `E AssertionError: assert 25.2 == 25.3` and `where 25.2 = total()`: the actual value on the left, the expected on the right, below the call that produced it. For floating-point numbers tests use `pytest.approx`.
2. `order.discount_pct = 100; assert order.total() == 0.0`.
3. In the fake function count calls (like the list `calls`) and check `len(calls) == 1`.
4. The fixture is created once for the whole module, and changing `discount_pct` in one test affects later ones — tests lose independence. Shared fixtures must be immutable.

</details>

## Common mistakes

- A file or function is not named by the pattern (`check_add`) — pytest does not find it.
- Tests depend on each other or on the run order.
- `assert` with a tuple: `assert (x, "msg")` is always true — the right form is `assert x, "msg"`.
- Comparing `float`s with `==`.
- A test checks the implementation (calls of internal methods), not the behaviour.

## Summary

- A test is a `test_*` function with `assert`; the scheme is "prepare — act — check".
- pytest finds tests by name and, on failure, shows the expected and actual values.
- Fixtures prepare data, `parametrize` multiplies a test, `pytest.raises` checks exceptions, `tmp_path` gives a temporary directory.
- Dependencies (network, time) are passed as a parameter so they can be replaced in tests.
- Behaviour is tested, not construction; one test — one reason to fail.

**Next:** basic techniques allow checking functions and classes, but real applications need complex scenarios: random input data, asynchronous code, integration with a database. [Module 13](../13-testing-advanced/overview.en.md) covers advanced testing; after it [module 14](../14-asyncio/overview.en.md) starts work with the asynchronous code that such tests verify.

## Related materials

- [Advanced theory](advanced.en.md): fixtures, markers, monkeypatch, configuration
- [C#: unit testing](../../../csharp/modules/16-testing-unit/basics.en.md)

## Sources

- [pytest: Get Started](https://docs.pytest.org/en/stable/getting-started.html)
- [pytest: How to write and report assertions](https://docs.pytest.org/en/stable/how-to/assert.html)
- [pytest: About fixtures](https://docs.pytest.org/en/stable/explanation/fixtures.html)
- [pytest: How to parametrize](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [pytest: Good Integration Practices](https://docs.pytest.org/en/stable/explanation/goodpractices.html)
