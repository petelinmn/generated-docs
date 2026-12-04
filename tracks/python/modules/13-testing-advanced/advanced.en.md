---
title: "Advanced testing: advanced"
lang: en
track: python
kind: module
doc: advanced
slug: 13-testing-advanced
part: 2
tags: [testing,mocking,test-doubles,property-based-testing,hypothesis,integration-testing]
versions: "Python 3.12+ (examples: 3.15), pytest 9.2, Hypothesis 6.170"
status: draft
updated: 2026-12-04
---

# Advanced testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md). Python 3.15.2, pytest 9.2.0, Hypothesis 6.170.

## autospec

```python
from unittest.mock import Mock, create_autospec


class PaymentGateway:
    def charge(self, amount: int, currency: str) -> str:
        raise NotImplementedError


loose = Mock()
loose.chrage(100, "EUR")                     # a typo goes unnoticed
print("loose mock accepted a typo")

strict = create_autospec(PaymentGateway, instance=True)
strict.charge.return_value = "tx-1"
print(strict.charge(100, "EUR"))
for call in (lambda: strict.chrage(100, "EUR"), lambda: strict.charge(100)):
    try:
        call()
    except (AttributeError, TypeError) as e:
        print(type(e).__name__ + ":", e)
```

```text
loose mock accepted a typo
tx-1
AttributeError: Mock object has no attribute 'chrage'
TypeError: missing a required argument: 'currency'
```

A plain `Mock` accepts any names and arguments — the test passes even if the code calls a method that does not exist. `create_autospec` (or `patch(..., autospec=True)`) copies the signatures of the real class.

## AsyncMock

```python
import asyncio
from unittest.mock import AsyncMock, call


async def sync_users(client) -> int:
    users = await client.get_users()
    for u in users:
        await client.save(u)
    return len(users)


client = AsyncMock()
client.get_users.return_value = ["ann", "bob"]
print(asyncio.run(sync_users(client)))
client.save.assert_has_awaits([call("ann"), call("bob")])
print(client.save.await_count)
```

```text
2
2
```

`AsyncMock` returns coroutines; checks — `assert_awaited_once_with`, `assert_has_awaits`, `await_count`. `patch` with `autospec=True` creates an `AsyncMock` for `async def` methods by itself.

## patch.object and patch.dict

```python
import os
from unittest.mock import patch


class Clock:
    def now(self) -> float:
        raise RuntimeError("real clock in a test!")


clock = Clock()
with patch.object(Clock, "now", return_value=1_700_000_000.0):
    print(clock.now())

with patch.dict(os.environ, {"APP_MODE": "test"}, clear=False):
    print(os.environ["APP_MODE"])
print(os.environ.get("APP_MODE"))
```

```text
1700000000.0
test
None
```

| Form | Replaces |
|---|---|
| `patch("pkg.mod.name")` | a name by a string path |
| `patch.object(obj, "attr")` | an attribute of an object or class |
| `patch.dict(d, values, clear=False)` | dict items (`os.environ`) |
| `patch.multiple(target, a=..., b=...)` | several attributes |

## Checking calls

```python
from unittest.mock import ANY, MagicMock, call

log = MagicMock()
log.info("start", step=1)
log.warning("slow", ms=900)
log.info("done", step=2)

print(log.mock_calls)
log.info.assert_has_calls([call("start", step=1), call("done", step=2)])
log.warning.assert_called_once_with("slow", ms=ANY)
print(len(log), list(log))          # MagicMock supports __len__, __iter__ ...
```

```text
[call.info('start', step=1),
 call.warning('slow', ms=900),
 call.info('done', step=2)]
0 []
```

`mock_calls` keeps the whole history, `call(...)` describes an expected call, `ANY` means "any value". `MagicMock` additionally supports magic methods (`__len__`, `__iter__`, `__enter__`).

## Hypothesis strategies

`test_strategies.py`:

```python
from hypothesis import assume, example, given, settings
from hypothesis import strategies as st

users = st.builds(
    dict,
    name=st.text(min_size=1, max_size=20),
    age=st.integers(min_value=0, max_value=130),
    email=st.emails(),
)


@given(users)
def test_user_shape(user):
    assert 0 <= user["age"] <= 130 and "@" in user["email"]


@given(st.integers(), st.integers())
@example(0, 0)                         # always tried, in addition to generated cases
def test_division(a, b):
    assume(b != 0)                     # discard irrelevant inputs
    assert (a // b) * b + a % b == a


@settings(max_examples=50)
@given(st.lists(st.integers(), min_size=1).map(sorted))
def test_sorted_first_is_min(xs):
    assert xs[0] == min(xs)
```

```console
$ uv run pytest -q
...                                                                      [100%]
3 passed in …s
```

| Strategy | Generates |
|---|---|
| `st.integers(min_value=, max_value=)`, `st.floats()`, `st.text()` | primitives |
| `st.lists(s, min_size=)`, `st.dictionaries(k, v)`, `st.tuples(...)` | collections |
| `st.builds(cls, **fields)` | objects |
| `st.sampled_from(seq)`, `st.one_of(a, b)`, `st.just(x)` | choice |
| `st.emails()`, `st.datetimes()`, `st.uuids()` | domain values |
| `.map(f)`, `.filter(p)`, `@st.composite` | derived strategies |

`assume` discards unsuitable inputs, `@example` adds a mandatory case, `@settings(max_examples=...)` sets the number of examples (100 by default).

## Integration tests

`conftest.py`:

```python
import socket

import pytest


def port_open(host: str, port: int) -> bool:
    with socket.socket() as s:
        s.settimeout(0.2)
        return s.connect_ex((host, port)) == 0


@pytest.fixture(scope="session")
def postgres_url():
    if not port_open("127.0.0.1", 59999):
        pytest.skip("PostgreSQL is not available on 127.0.0.1:59999")
    return "postgresql://localhost:59999/test"
```

`test_repo.py`:

```python
import pytest


@pytest.mark.integration
def test_save_and_load(postgres_url):
    assert postgres_url.startswith("postgresql://")


def test_unit_logic():
    assert "ann".title() == "Ann"
```

```console
$ uv run pytest -q -rs
s.                                                                       [100%]
=========================== short test summary info ===========================
SKIPPED [1] test_repo.py:4: PostgreSQL is not available on 127.0.0.1:59999
1 passed, 1 skipped in …s
```

The fixture checks whether the service is available and skips the test if not: locally without a database the unit tests pass, in CI the database is started as a container (service containers, Testcontainers), and everything runs. The marker lets you run groups separately: `-m integration` / `-m "not integration"`.

## Time

`tokens.py`:

```python
import time
from collections.abc import Callable


class Token:
    def __init__(self, ttl: float, clock: Callable[[], float] = time.monotonic) -> None:
        self._clock = clock
        self.expires_at = clock() + ttl

    def expired(self) -> bool:
        return self._clock() >= self.expires_at
```

`test_tokens.py`:

```python
from tokens import Token


class FakeClock:
    def __init__(self, now: float = 0.0) -> None:
        self.now = now

    def __call__(self) -> float:
        return self.now

    def advance(self, seconds: float) -> None:
        self.now += seconds


def test_token_expires():
    clock = FakeClock()
    token = Token(ttl=60, clock=clock)
    clock.advance(59)
    assert not token.expired()
    clock.advance(1)
    assert token.expired()
```

```console
$ uv run pytest -q
.                                                                        [100%]
1 passed in …s
```

The most reliable way is to pass the clock as a parameter. If the code cannot be changed, the `time-machine` or `freezegun` libraries replace `datetime.now`/`time.time`.

## HTTP

For `httpx` code use `respx` or the built-in `httpx.MockTransport`; for `requests` — `responses`. They intercept requests at the transport level: the code runs fully, but without the network (httpx).

## Best practices

- Mock the system boundaries (network, time, OS), not your own classes.
- `autospec=True` for every `patch`; fakes for frequently used dependencies.
- Check the result and observable effects, not the sequence of internal calls.
- Property-based tests for parsers, serialization, math, data-structure invariants.
- Integration tests are marked and skipped without their environment.

## Related materials

- [Basic theory](basics.en.md) · [Expert theory](expert.en.md)
- [C#: integration testing](../../../csharp/modules/17-testing-integration/overview.en.md)
- Recipe: background tasks

## Sources

- [unittest.mock: Autospeccing](https://docs.python.org/3/library/unittest.mock.html#autospeccing)
- [unittest.mock.AsyncMock](https://docs.python.org/3/library/unittest.mock.html#unittest.mock.AsyncMock)
- [Hypothesis: Strategies reference](https://hypothesis.readthedocs.io/en/latest/reference/strategies.html)
- [Hypothesis: settings](https://hypothesis.readthedocs.io/en/latest/reference/api.html#settings)
- [httpx: Mock transports](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
