---
title: "Продвинутое тестирование: базовая теория"
lang: ru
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

# Продвинутое тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [12 · Тестирование с pytest](../12-testing-pytest/basics.ru.md). Python 3.15.2, pytest 9.2.0, pytest-asyncio 1.5.0, Hypothesis 6.170; время в выводе заменено на `…s`. Во всех примерах с pytest рядом лежит `pyproject.toml`:

```toml
[tool.pytest.ini_options]
asyncio_mode = "strict"
asyncio_default_fixture_loop_scope = "function"
markers = ["integration: needs external services"]
```

## Тестовые двойники

| Двойник | Что делает | Пример |
|---|---|---|
| Dummy | передаётся, но не используется | `None` вместо логгера |
| Stub | возвращает заготовленные ответы | `Mock(return_value=...)` |
| Mock | ещё и запоминает вызовы для проверки | `m.assert_called_once_with(...)` |
| Fake | упрощённая рабочая реализация | словарь вместо БД, `FakeMailer` |
| Spy | обёртка над настоящим объектом с записью вызовов | `Mock(wraps=real)` |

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

`Mock` создаёт атрибуты и методы по первому обращению и запоминает все вызовы. `return_value` задаёт результат.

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

`side_effect`: исключение — поднимается; список — результаты по очереди; функция — вызывается с теми же аргументами.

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

`patch("модуль.имя")` временно заменяет объект на `MagicMock` и возвращает его как аргумент или в `as`. Главное правило — **патчить там, где имя ищется**: `notify` обращается к `smtplib.SMTP` через свой модуль, поэтому цель — `notify.smtplib.SMTP`. Контекстный менеджер `SMTP` настраивается через `return_value.__enter__.return_value`.

## Внедрение зависимостей и фейки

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

Если зависимость передаётся параметром, тесту не нужен `patch`: достаточно фейка. Фейк проще читать, а тест проверяет **результат**, а не детали вызовов.

## Асинхронные тесты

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

pytest-asyncio (`uv add --dev pytest-asyncio`) запускает `async def` тесты в цикле событий; в режиме `strict` тест помечается `@pytest.mark.asyncio`, в режиме `auto` — не нужно.

## Property-based тесты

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

Hypothesis (`uv add --dev hypothesis`) генерирует входные данные по **стратегии** (`st.text()`) и проверяет **свойство**: «декодирование отменяет кодирование». Если находит контрпример, уменьшает его до минимального:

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

Hypothesis нашёл пустой список: на нём падает уже `min()`, а `mean([])` поделил бы на ноль. Такие граничные случаи сложно придумать вручную.

## Частые ошибки

- `patch` не того имени: патч в месте определения, когда код уже импортировал имя к себе.
- Мок без `spec`: тест проходит при опечатке в имени метода.
- Тест проверяет, что вызвано, а не что получилось.
- Мок на каждый класс — тесты повторяют реализацию.
- Асинхронный тест без маркера — корутина не выполняется.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): autospec, AsyncMock, стратегии, интеграционные тесты
- [14 · Asyncio](../14-asyncio/overview.ru.md)

## Источники

- [unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [pytest-asyncio](https://pytest-asyncio.readthedocs.io/en/stable/)
- [Hypothesis: Quickstart](https://hypothesis.readthedocs.io/en/latest/quickstart.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
