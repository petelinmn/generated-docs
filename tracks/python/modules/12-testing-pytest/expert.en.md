---
title: "Testing with pytest: expert"
lang: en
track: python
kind: module
doc: expert
slug: 12-testing-pytest
part: 2
tags: [testing,pytest,fixtures,parametrize,mocking,unit-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2"
status: draft
updated: 2026-12-04
---

# Testing with pytest: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Python 3.15.2, pytest 9.2.0.

## Reference

Useful command-line options:

```text
-x / --exitfirst          stop after the first failure
--lf / --ff               rerun only last failures / run them first
-k "add and not slow"     select by name expression
-m "not integration"      select by markers
-s                        do not capture output
--pdb                     open the debugger on failure
--durations=10            the slowest tests
-n auto                   parallel run (pytest-xdist)
--tb=short|line|no        traceback format
```

| Built-in fixture | Purpose |
|---|---|
| `tmp_path`, `tmp_path_factory` | a temporary directory (per test / per session) |
| `monkeypatch` | temporary replacements |
| `capsys`, `capfd`, `caplog` | capturing output and logs |
| `request` | information about the current test and the fixture parameter |
| `recwarn` | capturing warnings (`pytest.warns` — checking) |
| `pytestconfig` | access to the configuration |

| Function | Purpose |
|---|---|
| `pytest.raises`, `pytest.RaisesGroup`, `pytest.warns` | expected exceptions and warnings |
| `pytest.approx` | approximate comparison |
| `pytest.skip()`, `pytest.fail()`, `pytest.xfail()` | control from the test code |
| `pytest.importorskip("mod")` | skip if the package is missing |
| `pytest.param` | a single set in `parametrize` |

## Internals

- **Collection.** pytest walks `testpaths`, imports the test modules and builds a tree of nodes: session → package → module → class → function. Each node has a `nodeid` (`tests/test_cart.py::test_add_new`).
- **Assert rewriting.** Before importing a test module (and `conftest.py`) pytest rewrites the AST: each `assert` becomes code that remembers the intermediate values and builds a message. That is why detailed messages exist only in test modules; for helper modules — `pytest.register_assert_rewrite`.
- **Fixtures** are resolved by parameter name: pytest builds a dependency graph and caches the result within the scope.
- **Plugins and hooks.** Almost everything in pytest is plugins on `pluggy` hooks (`pytest_collection_modifyitems`, `pytest_addoption`…); your own hooks go in `conftest.py`.

## Gotchas

### Assert rewriting

`test_rewrite.py`:

```python
def double(x):
    return x * 2


def test_values():
    items = [1, 2, 3]
    assert double(len(items)) == len(items) + 2
```

```console
$ uv run pytest -q
F                                                                        [100%]
================================== FAILURES ===================================
_________________________________ test_values _________________________________

    def test_values():
        items = [1, 2, 3]
>       assert double(len(items)) == len(items) + 2
E       assert 6 == (3 + 2)
E        +  where 6 = double(3)
E        +    where 3 = len([1, 2, 3])
E        +  and   3 = len([1, 2, 3])

test_rewrite.py:7: AssertionError
=========================== short test summary info ===========================
FAILED test_rewrite.py::test_values - assert 6 == (3 + 2)
1 failed in …s
```

### Fixture lookup and overriding

`conftest.py`:

```python
import pytest


@pytest.fixture(autouse=True)          # used by every test in scope
def log_test(request):
    print(f"\n[start {request.node.name}]")
    yield
    print(f"[end {request.node.name}]")


@pytest.fixture
def config():
    return {"env": "test"}
```

`test_order.py`:

```python
import pytest


@pytest.fixture
def config():                          # overrides the conftest fixture here
    return {"env": "override"}


def test_env(config):
    print("config:", config["env"])
```

```console
$ uv run pytest -q -s

[start test_env]
config: override
.[end test_env]

1 passed in …s
```

A fixture is looked up from the test upwards: class → module → the nearest `conftest.py` → … → built-ins and plugins. The closest one wins. `autouse=True` applies a fixture to all tests in its scope.

### Shared state between tests

`test_state.py`:

```python
import pytest

CACHE = []


@pytest.fixture(scope="module")
def items():
    return []                          # one list for the whole module


def test_a(items):
    items.append("a")
    assert items == ["a"]


def test_b(items):
    items.append("b")
    assert items == ["b"]              # fails: state leaked from test_a
```

```console
$ uv run pytest -q --tb=line
.F                                                                       [100%]
================================== FAILURES ===================================
E   AssertionError: assert ['a', 'b'] == ['b']
      
      At index 0 diff: 'a' != 'b'
      Left contains one more item: 'b'
      Use -v to get more diff
test_state.py:18: AssertionError: assert ['a', 'b'] == ['b']
=========================== short test summary info ===========================
FAILED test_state.py::test_b - AssertionError: assert ['a', 'b'] == ['b']
1 failed, 1 passed in …s
```

A `scope="module"` fixture returned one list for the whole module — the second test saw the first one's data. Use a wide scope for immutable or expensive-to-create resources, and reset state in a function fixture.

### Exception groups and ExceptionInfo

`test_group.py`:

```python
import pytest


def validate():
    raise ExceptionGroup("invalid", [ValueError("name"), TypeError("age")])


def test_group():
    with pytest.RaisesGroup(ValueError, TypeError):   # pytest 8.4+
        validate()


def test_info():
    with pytest.raises(ValueError) as exc_info:
        int("x")
    assert exc_info.type is ValueError
    assert "invalid literal" in str(exc_info.value)
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

### Importing tests with equal names

Two files `tests/a/test_utils.py` and `tests/b/test_utils.py` without `__init__.py` conflict in the default import mode (`prepend`). The fixes: `__init__.py` in the test directories or `--import-mode=importlib` (recommended for new projects).

## Trade-offs and alternatives

- **pytest or unittest**: `unittest` is in the standard library and resembles xUnit (classes, `setUp`, `assertEqual`); pytest is shorter, more powerful and runs `unittest` tests too.
- **A fixture or a helper function**: a fixture is for setting up and tearing down resources; a data factory is a plain function or a factory fixture.
- **monkeypatch or dependency injection**: monkeypatch solves the problem quickly but ties the test to details; a dependency parameter (a clock, a client) makes the code easier to test.
- **Coverage as a metric**: useful as an indicator of gaps, harmful as a goal ("100% at any cost").

## Interview questions

<details><summary>1. Why does pytest use a plain `assert` rather than methods like `assertEqual`?</summary>

pytest rewrites the bytecode of `assert` in test modules on import and on failure shows the values of the subexpressions. Tests become shorter and more readable.

→ [expert](expert.en.md#assert-rewriting)

</details>

<details><summary>2. How does pytest find tests?</summary>

Files `test_*.py` or `*_test.py`, functions `test_*` and methods `test_*` in classes `Test*` without `__init__`. Paths are set with `testpaths`.

→ [basics](basics.en.md#a-first-test)

</details>

<details><summary>3. What is a fixture?</summary>

A function with `@pytest.fixture` that prepares data or resources; a test receives its result by naming it in its parameters. The code after `yield` is the cleanup.

→ [basics](basics.en.md#fixtures)

</details>

<details><summary>4. What fixture scopes are there?</summary>

`function` (the default), `class`, `module`, `package`, `session` — how often the fixture is created anew.

→ [advanced](advanced.en.md#scopes-and-yield-fixtures)

</details>

<details><summary>5. What is the danger of a fixture with a wide scope?</summary>

Mutable state passes from test to test; tests start to depend on their order. Make it immutable or reset the state.

→ [expert](expert.en.md#shared-state-between-tests)

</details>

<details><summary>6. Why `conftest.py`?</summary>

Shared fixtures and hooks for a directory and its subdirectories; it does not need to be imported — pytest finds it itself.

→ [advanced](advanced.en.md#scopes-and-yield-fixtures)

</details>

<details><summary>7. How do you check an exception?</summary>

`with pytest.raises(Type, match="regex")`; for groups — `pytest.RaisesGroup`.

→ [basics](basics.en.md#exceptions-and-approximate-comparison)

</details>

<details><summary>8. How do you compare floating-point numbers?</summary>

`pytest.approx`: `0.1 + 0.2 == approx(0.3)`; it also works for lists and dicts.

→ [basics](basics.en.md#exceptions-and-approximate-comparison)

</details>

<details><summary>9. What does `monkeypatch` do?</summary>

It temporarily replaces attributes, environment variables, dict items and `sys.path`; everything is undone after the test.

→ [advanced](advanced.en.md#monkeypatch)

</details>

<details><summary>10. How does `skip` differ from `xfail`?</summary>

`skip` — the test does not run; `xfail` — it runs and a failure is expected. With `strict=True` an unexpected pass (XPASS) is an error.

→ [advanced](advanced.en.md#markers)

</details>

<details><summary>11. How do you run only the failed tests?</summary>

`pytest --lf` (last failed) or `--ff` (failed first).

→ [expert](expert.en.md#reference)

</details>

<details><summary>12. How do you override a fixture for one module?</summary>

Declare a fixture with the same name in the module or a nearer `conftest.py`: the closest one wins.

→ [expert](expert.en.md#fixture-lookup-and-overriding)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [13 · Advanced testing](../13-testing-advanced/overview.en.md)
- [C#: unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)

## Sources

- [pytest: Assertion rewriting](https://docs.pytest.org/en/stable/how-to/assert.html#assertion-introspection-details)
- [pytest: Fixture availability and overriding](https://docs.pytest.org/en/stable/reference/fixtures.html)
- [pytest: Import modes](https://docs.pytest.org/en/stable/explanation/pythonpath.html)
- [pytest: Writing hook functions](https://docs.pytest.org/en/stable/how-to/writing_hook_functions.html)
- [pytest: API reference (RaisesGroup)](https://docs.pytest.org/en/stable/reference/reference.html#pytest.RaisesGroup)
- [pytest: Command-line flags](https://docs.pytest.org/en/stable/reference/reference.html#command-line-flags)
