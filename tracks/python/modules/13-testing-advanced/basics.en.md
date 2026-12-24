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
updated: 2026-12-24
---

# Advanced testing: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [12 · Testing with pytest](../12-testing-pytest/basics.en.md) · **Time:** ~3 h

## What this module is about

The tests of [module 12](../12-testing-pytest/basics.en.md) checked pure functions. Real code talks to mail, the network, a database and clocks: a test of such code either sends letters to real customers, or depends on the internet, or gives different results in the morning and in the evening. The module explains how to isolate code from the outside world with test doubles, how to test asynchronous code and how to find errors on data the developer did not think up.

By the end of the module the reader can:

- tell kinds of test doubles (stub, mock, fake, spy) apart and choose a suitable one;
- replace dependencies through `Mock`, `patch` and injection via parameters;
- describe asynchronous tests and property-based tests with Hypothesis;
- recognise when a replacement hides an error and protect against it through `create_autospec`.

## How code is isolated from the outside world

An analogy: a theatre rehearsal. Instead of the real hall, audience and expensive scenery — an empty stage and understudies. The director checks that actors say lines correctly and come out on time without risking the real production. A test double is an understudy for an external dependency.

```mermaid
flowchart LR
    T["test"] --> C["code under test: confirm(order, mailer)"]
    C -->|production| R["real SMTP"]
    C -->|test| D["double: FakeMailer or Mock"]
    D --> A["assert: what was sent"]
```

Definitions:

- **Test double** — an object substituted for a real dependency for the duration of a test.
- **Dependency injection** — code receives a dependency as a parameter rather than creating it itself; so in a test a double can be passed.
- **Property-based test** — a test that checks a property ("for any input ...") on a set of automatically generated examples.

## Setup

The examples were run with pytest 9.2.0, pytest-asyncio 1.5.0 and Hypothesis 6.170; the time in the output is replaced with `…s`. A `pyproject.toml` lies next to the tests:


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

## A scenario: an order confirmation by mail

After placing an order the shop sends a letter. The real `Mailer` talks to an SMTP server and is unacceptable in tests. The code receives the sender as a parameter:

```python
from dataclasses import dataclass


@dataclass
class Order:
    id: int
    email: str
    total: float


class Mailer:
    def send(self, to: str, subject: str, body: str) -> bool:
        raise NotImplementedError("real SMTP in production")


def confirm(order: Order, mailer: Mailer) -> bool:
    if order.total <= 0:
        return False
    return mailer.send(order.email, f"Order #{order.id}", f"Total: {order.total:.2f}")
```

Tests with doubles:

```python
import pytest
from unittest.mock import Mock, create_autospec

from notify import Mailer, Order, confirm


class FakeMailer(Mailer):
    def __init__(self):
        self.sent = []

    def send(self, to, subject, body):
        self.sent.append((to, subject, body))
        return True


def test_confirm_with_fake():
    mailer = FakeMailer()
    assert confirm(Order(7, "ann@example.com", 28.0), mailer) is True
    assert mailer.sent == [("ann@example.com", "Order #7", "Total: 28.00")]


def test_confirm_with_mock():
    mailer = Mock()
    mailer.send.return_value = True
    confirm(Order(7, "ann@example.com", 28.0), mailer)
    mailer.send.assert_called_once_with("ann@example.com", "Order #7", "Total: 28.00")


def test_zero_total_sends_nothing():
    mailer = Mock()
    assert confirm(Order(8, "bob@example.com", 0.0), mailer) is False
    mailer.send.assert_not_called()


def test_mock_hides_typo():
    mailer = Mock()
    mailer.snd("x")  # a typo in the method name: the Mock accepts anything
    assert mailer.snd.called


def test_autospec_catches_typo():
    mailer = create_autospec(Mailer, instance=True)
    with pytest.raises(AttributeError, match="snd"):
        mailer.snd("x")


def test_autospec_checks_signature():
    mailer = create_autospec(Mailer, instance=True)
    with pytest.raises(TypeError, match="subject"):
        mailer.send("only-one-arg")
```

```console
$ pytest -v
test_notify.py::test_confirm_with_fake PASSED
test_notify.py::test_confirm_with_mock PASSED
test_notify.py::test_zero_total_sends_nothing PASSED
test_notify.py::test_mock_hides_typo PASSED
test_notify.py::test_autospec_catches_typo PASSED
test_notify.py::test_autospec_checks_signature PASSED
============================== 6 passed in 0.36s ==============================
```

### Walkthrough

- A **fake** (`FakeMailer`) is a real but simplified class: it remembers letters in a list. The test checks the **result** — what was finally sent. Such a test survives refactoring if the meaning of the letter does not change.
- A **mock** remembers **calls**: `assert_called_once_with` checks exactly how `send` was called. The test is tied to the construction of the code: if `confirm` starts passing arguments by name, `assert_called_once_with` with positional ones fails although behaviour did not change.
- `assert_not_called` is handy for the branch "no letter is needed".
- The danger of a plain `Mock`: `mailer.snd("x")` with a typo passes because `Mock` creates any attribute on demand — the test is green and the code is broken. `create_autospec(Mailer, instance=True)` copies the real interface: a typo gives `AttributeError`, and wrong arguments give `TypeError: missing a required argument: 'subject'`.
- A rule of choice: if a simple fake can be written, write it; take a `Mock` when the very fact of a call matters (for example "a letter must not be sent"), and in a pair with `create_autospec`.

## How not to make tests brittle

Replacements give fast and repeatable tests, but applied carelessly they become a source of false alarms and false calm. A few rules help.

**Replace the boundaries, not the internals.** A double is placed at the seam with the outside world — mail, network, clocks, file system. If internal functions of your own code are replaced, the test repeats the construction of the program: any refactoring breaks it although behaviour did not change.

**Check the result, not the sequence of calls.** `assert mailer.sent == [...]` says "the letter was sent", whereas a chain of `assert_called_with` fixes the way of sending. If there are more lines configuring a mock than in the test itself, this is a sign that the code should be simplified or switched to a fake.

**Do not leave a double without a conformance check.** Fakes and mocks go stale when the real class changes: the test is green, and in production a call with a wrong signature happens. `create_autospec` and contract tests (a common set of checks that both the fake and the real class pass) close this gap.

**Time and randomness are dependencies too.** A function that reads the current time or generates a number is made testable by passing the source as a parameter (`now`, `rng`). Then a test sets a fixed value and the result is always the same.

**Keep a few integration tests.** A replacement proves that the code handles an interface correctly, but not that the interface works. A few tests against a real database or a service sandbox, marked and run separately, catch what doubles cannot hide.

## When to use what

| Situation | Choice | Why |
|---|---|---|
| an external service with a simple interface | a fake | the result is checked, not the implementation |
| the fact or number of calls matters | a mock with `create_autospec` | the call and signature are checked |
| a prepared answer must be returned | a stub (`return_value`) | minimum code |
| a dependency is created deep in the code | `patch` | replaces the name where it is used |
| the code can be redesigned | injection through a parameter | no replacement needed, the test is simpler |
| asynchronous code | `pytest-asyncio` | runs coroutines in a test |
| many inputs, boundary cases | Hypothesis | generates and shrinks examples |
| a check with live services | an integration test with a marker | a separate run, skipped without the environment |

Comparison with other languages: Python's `Mock` corresponds to Moq and NSubstitute in C#; the difference is the dynamic nature: without `create_autospec` an object accepts any calls, whereas a typed mock in C# with a wrong signature will not compile ([C#: testing](../../../csharp/modules/16-testing-unit/overview.en.md)).

## Try it yourself

1. What happens to `test_confirm_with_mock` if `confirm` starts calling `mailer.send(to=order.email, subject=..., body=...)`? And to `test_confirm_with_fake`?
2. How to use `FakeMailer` to check that no letter goes out when `total <= 0`?
3. Which kind of double should be chosen for a function that returns the current time so that the test always sees the same date?
4. Why are integration tests marked with a marker and not run by default?

<details>
<summary>Answers</summary>

1. The test with `Mock` fails: `assert_called_once_with` compares the call literally (positional against named arguments) although behaviour did not change. The test with `FakeMailer` passes: the fake accepts arguments in any form and the result is checked. (With `create_autospec` calls are normalised by signature and such a test passes too.)
2. `confirm(order_with_zero_total, mailer)` and `assert mailer.sent == []`.
3. A stub or fake: a function returning a fixed time is passed as a parameter (`now=lambda: datetime(2026, 1, 1)`).
4. They are slow, need external services and may fail not because of the code; a marker allows running fast tests on every change and integration ones separately.

</details>

## Common mistakes

- `patch` of the wrong name: patching where it is defined when the code has already imported the name into itself.
- A mock without `spec`: the test passes with a typo in a method name.
- The test checks what was called, not what came out.
- A mock for every class — the tests repeat the implementation.
- An async test without the marker — the coroutine does not run.

## Summary

- A test double replaces an external dependency: a stub returns an answer, a mock remembers calls, a fake is a simplified working implementation.
- Injecting a dependency through a parameter makes code testable without `patch`; `patch` replaces a name where it is used.
- A plain `Mock` accepts any call and hides typos; `create_autospec` checks names and signatures.
- Asynchronous tests are run by `pytest-asyncio`, and Hypothesis checks properties on generated data.
- A fake checks the result, a mock the way of calling: the first is more resistant to refactoring.

**Next:** tests check code that runs one step at a time. The [next module](../14-asyncio/basics.en.md) explains how to run many waiting operations at once through asyncio.

## Related materials

- [Advanced theory](advanced.en.md): autospec, AsyncMock, strategies, integration tests
- [14 · Asyncio](../14-asyncio/overview.en.md)

## Sources

- [unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [pytest-asyncio](https://pytest-asyncio.readthedocs.io/en/stable/)
- [Hypothesis: Quickstart](https://hypothesis.readthedocs.io/en/latest/quickstart.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
