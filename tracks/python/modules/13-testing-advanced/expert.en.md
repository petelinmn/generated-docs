---
title: "Advanced testing: expert"
lang: en
track: python
kind: module
doc: expert
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Advanced testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Python 3.15.2, pytest 9.2.0, Hypothesis 6.170.

## Reference

| `Mock` / `MagicMock` | Purpose |
|---|---|
| `return_value`, `side_effect` | a result, an exception, a sequence, a function |
| `spec`, `spec_set`, `create_autospec`, `seal` | restricting attributes and signatures |
| `wraps=obj` | a spy: calls the real object and records calls |
| `called`, `call_count`, `call_args`, `call_args_list`, `mock_calls` | the call history |
| `assert_called()`, `assert_called_once()`, `assert_called_with()`, `assert_called_once_with()`, `assert_any_call()`, `assert_has_calls()`, `assert_not_called()` | assertions |
| `reset_mock()`, `configure_mock(**kw)` | resetting and configuring |
| `AsyncMock`: `await_count`, `assert_awaited*()` | async assertions |
| `call`, `ANY`, `DEFAULT`, `sentinel`, `mock_open` | helper objects |

| Tool | Purpose |
|---|---|
| pytest-asyncio / anyio | async tests |
| Hypothesis | property-based and stateful tests (`RuleBasedStateMachine`) |
| respx, responses | HTTP mocks |
| time-machine, freezegun | replacing time |
| Testcontainers | real services in containers |
| pytest-xdist | parallel runs (`-n auto`) |
| mutmut | mutation testing: test quality |
| tox, nox | a matrix of environments and Python versions |

## Internals

- **`Mock.__getattr__`** creates a child mock on the first access to an attribute and caches it; child mocks also record calls in the parent's `mock_calls`.
- **`patch`** on entry remembers the original (`getattr(target, name)`) and does `setattr(target, name, mock)`, on exit restores the original. That is why the object that owns the name matters.
- **Typo protection**: attributes starting with `assert`, `assret`, `asert`, `aseert`, `assrt`, and assertion method names without the `assert_` prefix (`called_once_with`, `has_calls`; Python 3.12+) raise `AttributeError` unless they are a real method (turned off with `unsafe=True`).
- **Hypothesis** generates data from a "byte stream" of choices; on failure it simplifies that stream (shrinking) and saves the found example in the `.hypothesis/` database — the next run checks it first.

## Gotchas

### Assertions that assert nothing

```python
from unittest.mock import Mock

m = Mock()
m.save("x")
try:
    m.assert_called_once_wiht("y")          # misspelled assertion
except AttributeError as e:
    print("AttributeError:", e)

try:
    m.called_once_with("y")                 # an assertion name without "assert_" (3.12+)
except AttributeError as e:
    print("AttributeError:", str(e).split(". Use")[0])

m.was_called_with("y")                      # any other name: silently a new Mock!
print("was_called_with returned a Mock, nothing was checked")
```

```text
AttributeError: 'assert_called_once_wiht' is not a valid assertion. Use a spec for the mock if 'assert_called_once_wiht' is meant to be an attribute
AttributeError: 'called_once_with' is not a valid assertion
was_called_with returned a Mock, nothing was checked
```

### A mock returns a mock

```python
from unittest.mock import Mock

repo = Mock()
user = repo.find(42)                # not configured: returns a new Mock
print(bool(user), type(user.name).__name__)        # truthy, any attribute exists
if user:
    print("the test 'found' a user that never existed")
```

```text
True Mock
the test 'found' a user that never existed
```

`seal` forbids creating new attributes after configuration:

```python
from unittest.mock import Mock, seal

repo = Mock()
repo.find.return_value = {"id": 42}
seal(repo)                          # no new attributes after this point
print(repo.find(42))
try:
    repo.delete(42)
except AttributeError as e:
    print("AttributeError:", e)
```

```text
{'id': 42}
AttributeError: mock.delete
```

### What and where to patch

`report.py`:

```python
from datetime import datetime


def stamp() -> str:
    return datetime.now().strftime("%Y-%m-%d")
```

`test_report.py`:

```python
from unittest.mock import patch

import pytest

from report import stamp


def test_wrong_target():
    with pytest.raises(TypeError):
        # datetime.datetime is a built-in type: its attributes cannot be patched
        with patch("datetime.datetime.now"):
            pass


def test_right_target():
    with patch("report.datetime") as dt:     # patch the name inside report
        dt.now.return_value.strftime.return_value = "2026-12-04"
        assert stamp() == "2026-12-04"
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

Built-in C types (`datetime.datetime`, `str`) cannot be changed. Patch the `datetime` name in the module under test — or pass a clock as a parameter.

### Shrinking a counterexample

`test_shrink.py`:

```python
from hypothesis import given
from hypothesis import strategies as st


def dedupe(xs: list[int]) -> list[int]:
    """Buggy: removes only ADJACENT duplicates."""
    return [x for i, x in enumerate(xs) if i == 0 or xs[i - 1] != x]


@given(st.lists(st.integers()))
def test_dedupe_has_no_duplicates(xs):
    out = dedupe(xs)
    assert len(out) == len(set(out))
```

```console
$ uv run pytest -q --tb=line
F                                                                        [100%]
================================== FAILURES ===================================
E   assert 3 == 2
     +  where 3 = len([1, 0, 1])
     +  and   2 = len({0, 1})
     +    where {0, 1} = set([1, 0, 1])
    Failing test case: test_dedupe_has_no_duplicates(
        xs=[1, 0, 1],
    )
test_shrink.py:13: assert 3 == 2
=========================== short test summary info ===========================
FAILED test_shrink.py::test_dedupe_has_no_duplicates - assert 3 == 2
1 failed in …s
```

Hypothesis first finds the bug on a random long list, but shows a minimal counterexample — `[0, 1, 0]`: a non-adjacent repeat.

### Mocks and refactoring

A test checking `repo.save.assert_called_once_with(...)` breaks if the code starts saving in a batch, although the behaviour did not change. A test with a fake checks the result (`repo.items == [...]`) and survives the refactoring.

## Trade-offs and alternatives

- **Mocks or fakes**: mocks are quick to write but repeat the implementation; fakes take code, but the tests check behaviour and are robust.
- **Unit or integration tests**: unit tests are fast and precise; integration tests catch errors at the seams (SQL, serialization, configuration). Both are needed — the testing pyramid.
- **Examples or properties**: examples are clearer and document behaviour; properties find edge cases. Combine them.
- **`patch` or dependency injection**: if a test needs a deep `patch`, it is a signal that the dependency should be passed explicitly.

## Interview questions

<details><summary>1. How does a mock differ from a stub and a fake?</summary>

A stub returns prepared answers; a mock also checks how it was called; a fake is a simplified working implementation (a dict instead of a DB). Fakes make tests more resilient to refactoring.

→ [basics](basics.en.md#test-doubles)

</details>

<details><summary>2. Where should `patch` be applied?</summary>

Where the name is looked up at runtime: `patch("notify.smtplib.SMTP")` if `notify` does `import smtplib`; with `from x import f` — `patch("module_under_test.f")`.

→ [basics](basics.en.md#patch)

</details>

<details><summary>3. Why `autospec`?</summary>

The mock gets the real object's signatures: a typo in a method is an `AttributeError`, wrong arguments are a `TypeError`. Without it the mock accepts everything.

→ [advanced](advanced.en.md#autospec)

</details>

<details><summary>4. How does `side_effect` differ from `return_value`?</summary>

`return_value` is one value; `side_effect` is an exception, a sequence of results or a function.

→ [basics](basics.en.md#mock)

</details>

<details><summary>5. How do you mock asynchronous code?</summary>

`AsyncMock` (or automatically for `async def` with `autospec`); checks — `assert_awaited*`.

→ [advanced](advanced.en.md#asyncmock)

</details>

<details><summary>6. What is property-based testing?</summary>

A test describes a property true for all inputs; Hypothesis generates hundreds of examples and on failure shrinks the counterexample to a minimal one.

→ [basics](basics.en.md#property-based-tests)

</details>

<details><summary>7. Why does a test with `m.was_called_with(...)` always pass?</summary>

It is not an assertion method but a new mock attribute — the call checks nothing. Python catches typos with the `assert`/`assret`/… prefixes and assertion names without `assert_` (`called_once_with`, 3.12+), but not arbitrary names. `spec`/`autospec` protect you.

→ [expert](expert.en.md#assertions-that-assert-nothing)

</details>

<details><summary>8. Why is an unconfigured mock dangerous?</summary>

It returns new mocks for any call — they are truthy and have any attributes, so broken code "works". `spec`/`autospec` and `seal` help.

→ [expert](expert.en.md#a-mock-returns-a-mock)

</details>

<details><summary>9. How do you test time-dependent code?</summary>

Pass the clock as a dependency (a fake clock), or replace it with the `time-machine`/`freezegun` libraries.

→ [advanced](advanced.en.md#time)

</details>

<details><summary>10. How do you organize integration tests?</summary>

A separate marker, a fixture checks the service is available and calls `pytest.skip`; in CI the service is started as a container (Testcontainers, service containers).

→ [advanced](advanced.en.md#integration-tests)

</details>

<details><summary>11. When are mocks harmful?</summary>

When a test checks implementation details (which methods were called) rather than the result — the test breaks on any refactoring. Mock the system boundaries (network, time, external APIs).

→ [expert](expert.en.md#trade-offs-and-alternatives)

</details>

<details><summary>12. Why can `datetime.datetime.now` not be patched?</summary>

`datetime.datetime` is a built-in C type, its attributes cannot be changed. Patch the `datetime` name in the module under test or pass a clock as a dependency.

→ [expert](expert.en.md#what-and-where-to-patch)

</details>


## Related materials

- [Advanced theory](advanced.en.md)
- [12 · Testing with pytest](../12-testing-pytest/expert.en.md)
- [Software design](../../../software-design/overview.en.md) — dependency injection

## Sources

- [unittest.mock: Mock class](https://docs.python.org/3/library/unittest.mock.html#the-mock-class)
- [unittest.mock.seal](https://docs.python.org/3/library/unittest.mock.html#sealing-mocks)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [Hypothesis: How shrinking works](https://hypothesis.readthedocs.io/en/latest/explanation/)
- [Hypothesis: Stateful testing](https://hypothesis.readthedocs.io/en/latest/stateful.html)
- [mutmut](https://mutmut.readthedocs.io/en/latest/)
