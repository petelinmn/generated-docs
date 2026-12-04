---
title: "Advanced testing: basics"
lang: en
track: python
kind: module
doc: basics
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Advanced testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [12 · Testing with pytest](../12-testing-pytest/basics.en.md). Python 3.15.2, pytest 9.2.0, pytest-asyncio 1.5.0, Hypothesis 6.170; the time in the output is replaced with `…s`. Every pytest example has a `pyproject.toml` next to it:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

## Test doubles

| Double | What it does | Example |
|---|---|---|
| Dummy | passed in but not used | `None` instead of a logger |
| Stub | returns prepared answers | `Mock(return_value=...)` |
| Mock | also records calls for checking | `m.assert_called_once_with(...)` |
| Fake | a simplified working implementation | a dict instead of a DB, `FakeMailer` |
| Spy | a wrapper over a real object that records calls | `Mock(wraps=real)` |

## Mock

```python
from unittest.mock import Mock

sender = Mock()
sender.send.return_value = True             # configure a result

ok = sender.send("ann@example.com", subject="Hi")
print(ok, sender.send.called, sender.send.call_count)
sender.send.assert_called_once_with("ann@example.com", subject="Hi")
print(sender.send.call_args)
print(isinstance(sender.anything.at.all, Mock))   # a Mock invents attributes on demand
```

```text
True True 1
call('ann@example.com', subject='Hi')
True
```

`Mock` creates attributes and methods on first access and records all calls. `return_value` sets the result.

```python
from unittest.mock import Mock

api = Mock()
api.fetch.side_effect = [TimeoutError("slow"), {"temp": 21}]   # successive results
for _ in range(2):
    try:
        print(api.fetch("Paris"))
    except TimeoutError as e:
        print("TimeoutError:", e)

api.double.side_effect = lambda x: x * 2                         # a function
print(api.double(21))
```

```text
TimeoutError: slow
{'temp': 21}
42
```

`side_effect`: an exception is raised; a list gives results in turn; a function is called with the same arguments.

## patch

`notify.py`:

```python
import smtplib


def notify(user: str, smtp_host: str = "smtp.example.com") -> str:
    with smtplib.SMTP(smtp_host) as client:
        client.sendmail("noreply@example.com", [user], "Subject: Hi\n\nHello!")
    return f"sent to {user}"
```

`test_notify.py`:

```python
from unittest.mock import patch

from notify import notify


@patch("notify.smtplib.SMTP")                  # replace where it is looked up
def test_notify_sends_mail(smtp_cls):
    client = smtp_cls.return_value.__enter__.return_value
    assert notify("ann@example.com") == "sent to ann@example.com"
    smtp_cls.assert_called_once_with("smtp.example.com")
    client.sendmail.assert_called_once()
    assert client.sendmail.call_args.args[1] == ["ann@example.com"]


def test_notify_as_context_manager():
    with patch("notify.smtplib.SMTP") as smtp_cls:
        notify("bob@example.com", smtp_host="mail.local")
    smtp_cls.assert_called_once_with("mail.local")
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

`patch("module.name")` temporarily replaces the object with a `MagicMock` and passes it as an argument or via `as`. The main rule is to **patch where the name is looked up**: `notify` reaches `smtplib.SMTP` through its own module, so the target is `notify.smtplib.SMTP`. The `SMTP` context manager is configured through `return_value.__enter__.return_value`.

## Dependency injection and fakes

`orders.py`:

```python
from typing import Protocol


class Mailer(Protocol):
    def send(self, to: str, text: str) -> None: ...


class FakeMailer:                     # a hand-written fake: real behaviour, no network
    def __init__(self) -> None:
        self.sent: list[tuple[str, str]] = []

    def send(self, to: str, text: str) -> None:
        self.sent.append((to, text))


def place_order(item: str, email: str, mailer: Mailer) -> str:
    order_id = f"ord-{item}"
    mailer.send(email, f"Order {order_id} confirmed")
    return order_id
```

`test_orders.py`:

```python
from orders import FakeMailer, place_order


def test_place_order_sends_confirmation():
    mailer = FakeMailer()
    assert place_order("pen", "ann@example.com", mailer) == "ord-pen"
    assert mailer.sent == [("ann@example.com", "Order ord-pen confirmed")]
```

```console
$ uv run pytest -q
.                                                                        [100%]
1 passed in …s
```

If the dependency is passed as a parameter, the test needs no `patch`: a fake is enough. A fake is easier to read, and the test checks the **result** rather than the details of calls.

## Async tests

`fetch.py`:

```python
import asyncio


async def fetch_all(urls: list[str], fetch) -> dict[str, int]:
    results = await asyncio.gather(*(fetch(u) for u in urls))
    return dict(zip(urls, results))
```

`test_fetch.py`:

```python
import pytest

from fetch import fetch_all


@pytest.mark.asyncio
async def test_fetch_all():
    async def fake_fetch(url: str) -> int:
        return len(url)

    assert await fetch_all(["a", "bb"], fake_fetch) == {"a": 1, "bb": 2}
```

```console
$ uv run pytest -q
.                                                                        [100%]
1 passed in …s
```

pytest-asyncio (`uv add --dev pytest-asyncio`) runs `async def` tests in an event loop; in `strict` mode a test is marked `@pytest.mark.asyncio`, in `auto` mode it is not needed.

## Property-based tests

`codec.py`:

```python
def encode(text: str) -> list[tuple[str, int]]:
    """Run-length encoding: "aaab" -> [("a", 3), ("b", 1)]."""
    result: list[tuple[str, int]] = []
    for ch in text:
        if result and result[-1][0] == ch:
            result[-1] = (ch, result[-1][1] + 1)
        else:
            result.append((ch, 1))
    return result


def decode(pairs: list[tuple[str, int]]) -> str:
    return "".join(ch * n for ch, n in pairs)
```

`test_codec.py`:

```python
from hypothesis import given
from hypothesis import strategies as st

from codec import decode, encode


@given(st.text())
def test_roundtrip(text):                 # a property: holds for ANY text
    assert decode(encode(text)) == text


@given(st.text())
def test_no_adjacent_duplicates(text):
    pairs = encode(text)
    assert all(a[0] != b[0] for a, b in zip(pairs, pairs[1:]))
```

```console
$ uv run pytest -q
..                                                                       [100%]
2 passed in …s
```

Hypothesis (`uv add --dev hypothesis`) generates inputs from a **strategy** (`st.text()`) and checks a **property**: "decoding undoes encoding". If it finds a counterexample, it shrinks it to a minimal one:

`stats.py`:

```python
def mean(xs: list[float]) -> float:
    return sum(xs) / len(xs)
```

`test_stats.py`:

```python
from hypothesis import given
from hypothesis import strategies as st

from stats import mean


@given(st.lists(st.integers()))
def test_mean_between_min_and_max(xs):
    assert min(xs) <= mean(xs) <= max(xs)
```

```console
$ uv run pytest -q --tb=short
F                                                                        [100%]
================================== FAILURES ===================================
________________________ test_mean_between_min_and_max ________________________
test_stats.py:8: in test_mean_between_min_and_max
    def test_mean_between_min_and_max(xs):
                   ^^^
test_stats.py:9: in test_mean_between_min_and_max
    assert min(xs) <= mean(xs) <= max(xs)
           ^^^^^^^
E   ValueError: min() iterable argument is empty
E   Failing test case: test_mean_between_min_and_max(
E       xs=[],
E   )
=========================== short test summary info ===========================
FAILED test_stats.py::test_mean_between_min_and_max - ValueError: min() itera...
1 failed in …s
```

Hypothesis found an empty list: `min()` already fails on it, and `mean([])` would divide by zero. Such edge cases are hard to think up by hand.

## Common mistakes

- `patch` of the wrong name: patching where it is defined when the code has already imported the name into itself.
- A mock without `spec`: the test passes with a typo in a method name.
- The test checks what was called, not what came out.
- A mock for every class — the tests repeat the implementation.
- An async test without the marker — the coroutine does not run.

## Related materials

- [Advanced theory](advanced.en.md): autospec, AsyncMock, strategies, integration tests
- [14 · Asyncio](../14-asyncio/overview.en.md)

## Sources

- [unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [pytest-asyncio](https://pytest-asyncio.readthedocs.io/en/stable/)
- [Hypothesis: Quickstart](https://hypothesis.readthedocs.io/en/latest/quickstart.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
