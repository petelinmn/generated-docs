---
title: "Продвинутое тестирование: продвинутая теория"
lang: ru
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

# Продвинутое тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Python 3.15.2, pytest 9.2.0, Hypothesis 6.170.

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

Обычный `Mock` принимает любые имена и аргументы — тест проходит, даже если код вызывает несуществующий метод. `create_autospec` (или `patch(..., autospec=True)`) копирует сигнатуры настоящего класса.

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

`AsyncMock` возвращает корутины; проверки — `assert_awaited_once_with`, `assert_has_awaits`, `await_count`. `patch` с `autospec=True` сам создаёт `AsyncMock` для `async def` методов.

## patch.object и patch.dict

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

| Форма | Заменяет |
|---|---|
| `patch("pkg.mod.name")` | имя по строковому пути |
| `patch.object(obj, "attr")` | атрибут объекта или класса |
| `patch.dict(d, values, clear=False)` | элементы словаря (`os.environ`) |
| `patch.multiple(target, a=..., b=...)` | несколько атрибутов |

## Проверка вызовов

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

`mock_calls` хранит всю историю, `call(...)` описывает ожидаемый вызов, `ANY` — «любое значение». `MagicMock` дополнительно поддерживает магические методы (`__len__`, `__iter__`, `__enter__`).

## Стратегии Hypothesis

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

| Стратегия | Генерирует |
|---|---|
| `st.integers(min_value=, max_value=)`, `st.floats()`, `st.text()` | примитивы |
| `st.lists(s, min_size=)`, `st.dictionaries(k, v)`, `st.tuples(...)` | коллекции |
| `st.builds(cls, **fields)` | объекты |
| `st.sampled_from(seq)`, `st.one_of(a, b)`, `st.just(x)` | выбор |
| `st.emails()`, `st.datetimes()`, `st.uuids()` | доменные значения |
| `.map(f)`, `.filter(p)`, `@st.composite` | производные стратегии |

`assume` отбрасывает неподходящие входные данные, `@example` добавляет обязательный случай, `@settings(max_examples=...)` задаёт число примеров (по умолчанию 100).

## Интеграционные тесты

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

Фикстура проверяет, доступен ли сервис, и пропускает тест, если нет: локально без базы проходят юнит-тесты, в CI база поднимается контейнером (service containers, Testcontainers), и выполняется всё. Маркер позволяет запускать группы отдельно: `-m integration` / `-m "not integration"`.

## Время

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

Самый надёжный способ — передать часы параметром. Если код нельзя изменить, используют библиотеки `time-machine` или `freezegun`, подменяющие `datetime.now`/`time.time`.

## HTTP

Для кода на `httpx` используют `respx` или встроенный `httpx.MockTransport`; для `requests` — `responses`. Они перехватывают запросы на уровне транспорта: код выполняется полностью, но без сети (httpx).

## Best practices

- Мокайте границы системы (сеть, время, ОС), а не собственные классы.
- `autospec=True` для всех `patch`; фейки — для часто используемых зависимостей.
- Проверяйте результат и наблюдаемые эффекты, а не последовательность внутренних вызовов.
- Property-based тесты — для парсеров, сериализации, математики, инвариантов структур данных.
- Интеграционные тесты помечены маркером и пропускаются без среды.

## Связанные материалы

- [Базовая теория](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [C#: интеграционное тестирование](../../../csharp/modules/17-testing-integration/overview.ru.md)
- Рецепт: фоновые задачи

## Источники

- [unittest.mock: Autospeccing](https://docs.python.org/3/library/unittest.mock.html#autospeccing)
- [unittest.mock.AsyncMock](https://docs.python.org/3/library/unittest.mock.html#unittest.mock.AsyncMock)
- [Hypothesis: Strategies reference](https://hypothesis.readthedocs.io/en/latest/reference/strategies.html)
- [Hypothesis: settings](https://hypothesis.readthedocs.io/en/latest/reference/api.html#settings)
- [httpx: Mock transports](https://www.python-httpx.org/advanced/transports/#mock-transports)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
