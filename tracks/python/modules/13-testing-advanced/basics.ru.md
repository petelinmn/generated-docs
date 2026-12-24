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
updated: 2026-12-24
---

# Продвинутое тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [12 · Тестирование с pytest](../12-testing-pytest/basics.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Тесты из [модуля 12](../12-testing-pytest/basics.ru.md) проверяли чистые функции. Настоящий код обращается к почте, сети, базе и часам: тест такого кода либо отправит письма настоящим клиентам, либо будет зависеть от интернета, либо даст разный результат утром и вечером. Модуль объясняет, как изолировать код от внешнего мира с помощью тестовых двойников, как тестировать асинхронный код и как находить ошибки на данных, которые разработчик сам не придумал.

К концу модуля читатель умеет:

- различать виды тестовых двойников (stub, mock, fake, spy) и выбирать подходящий;
- подменять зависимости через `Mock`, `patch` и внедрение через параметры;
- описывать асинхронные тесты и property-based тесты на Hypothesis;
- распознавать, когда подмена скрывает ошибку, и защищаться через `create_autospec`.

## Как изолируют код от внешнего мира

Аналогия: репетиция спектакля. Вместо настоящего зала, публики и дорогих декораций — пустая сцена и дублёры. Режиссёр проверяет, что актёры верно произносят реплики и выходят вовремя, не рискуя настоящей постановкой. Тестовый двойник — дублёр внешней зависимости.

```mermaid
flowchart LR
    T["тест"] --> C["проверяемый код: confirm(order, mailer)"]
    C -->|production| R["настоящий SMTP"]
    C -->|тест| D["двойник: FakeMailer или Mock"]
    D --> A["assert: что было отправлено"]
```

Определения:

- **Тестовый двойник (test double)** — объект, подставляемый вместо настоящей зависимости на время теста.
- **Внедрение зависимостей** — код получает зависимость параметром, а не создаёт её сам; поэтому в тесте можно передать двойника.
- **Property-based тест** — тест, который проверяет свойство («для любых входных данных ...») на множестве автоматически сгенерированных примеров.

## Подготовка

Примеры запускались на pytest 9.2.0, pytest-asyncio 1.5.0 и Hypothesis 6.170; время в выводе заменено на `…s`. Рядом с тестами лежит `pyproject.toml`:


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

## Сценарий: подтверждение заказа по почте

После оформления заказа магазин отправляет письмо. Настоящий `Mailer` обращается к SMTP-серверу и в тестах недопустим. Код получает отправителя параметром:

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

Тесты с двойниками:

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

### Разбор

- **Fake** (`FakeMailer`) — настоящий, но упрощённый класс: он запоминает письма в списке. Тест проверяет **результат** — что в итоге отправлено. Такой тест переживёт рефакторинг, если не изменится смысл письма.
- **Mock** запоминает **вызовы**: `assert_called_once_with` проверяет, как именно вызвали `send`. Тест привязан к устройству кода: если `confirm` начнёт передавать аргументы по именам, `assert_called_once_with` с позиционными упадёт, хотя поведение не изменилось.
- `assert_not_called` удобно для ветки «письмо не нужно».
- Опасность обычного `Mock`: `mailer.snd("x")` с опечаткой проходит, потому что `Mock` создаёт любой атрибут по требованию — тест зелёный, а код сломан. `create_autospec(Mailer, instance=True)` копирует настоящий интерфейс: опечатка даёт `AttributeError`, а неверные аргументы — `TypeError: missing a required argument: 'subject'`.
- Правило выбора: если можно написать простой fake — пишите его; `Mock` берите, когда важен сам факт вызова (например, «письмо не должно отправляться»), и в паре с `create_autospec`.

## Как не сделать тесты хрупкими

Подмены дают быстрые и повторяемые тесты, но при неосторожном применении превращаются в источник ложных тревог и ложного спокойствия. Помогают несколько правил.

**Подменяйте границы, а не внутренности.** Двойник ставят на стыке с внешним миром — почта, сеть, часы, файловая система. Если подменять внутренние функции собственного кода, тест повторяет устройство программы: любой рефакторинг ломает его, хотя поведение не изменилось.

**Проверяйте результат, а не последовательность вызовов.** `assert mailer.sent == [...]` говорит «письмо отправлено», тогда как цепочка `assert_called_with` фиксирует способ отправки. Если у вас больше строк настройки мока, чем самого теста, это признак того, что код стоит упростить или перейти на fake.

**Не оставляйте двойник без проверки соответствия.** Fake и mock устаревают, когда меняется настоящий класс: тест зелёный, а в продакшене вызов с неверной сигнатурой. `create_autospec` и контрактные тесты (общий набор проверок, который проходит и fake, и настоящий класс) закрывают этот разрыв.

**Время и случайность — тоже зависимости.** Функцию, которая читает текущее время или генерирует число, делают тестируемой, передавая источник параметром (`now`, `rng`). Тогда тест задаёт фиксированное значение и результат всегда одинаков.

**Оставьте несколько интеграционных тестов.** Подмена доказывает, что код правильно обращается с интерфейсом, но не что интерфейс работает. Несколько тестов против настоящей базы или песочницы сервиса, помеченных маркером и запускаемых отдельно, ловят то, что двойники скрыть не могут.

## Когда что использовать

| Ситуация | Выбор | Почему |
|---|---|---|
| внешний сервис с простым интерфейсом | fake | проверяется результат, не реализация |
| важен факт или число вызовов | mock с `create_autospec` | проверка вызова и сигнатуры |
| нужно вернуть заготовленный ответ | stub (`return_value`) | минимум кода |
| зависимость создаётся глубоко в коде | `patch` | подменяет имя там, где оно используется |
| код можно перепроектировать | внедрение через параметр | подмена не нужна, тест проще |
| асинхронный код | `pytest-asyncio` | запускает корутины в тесте |
| много входов, граничные случаи | Hypothesis | генерирует и сжимает примеры |
| проверка с живыми сервисами | интеграционный тест с маркером | отдельный запуск, пропуск без среды |

Сравнение с другими языками: `Mock` Python соответствует Moq и NSubstitute в C#; отличие — динамическая природа: без `create_autospec` объект принимает любые вызовы, тогда как типизированный мок в C# с неверной сигнатурой не скомпилируется ([C#: тестирование](../../../csharp/modules/16-testing-unit/overview.ru.md)).

## Попробуйте сами

1. Что произойдёт с `test_confirm_with_mock`, если `confirm` начнёт вызывать `mailer.send(to=order.email, subject=..., body=...)`? А с `test_confirm_with_fake`?
2. Как с помощью `FakeMailer` проверить, что при `total <= 0` письмо не уходит?
3. Какой тип двойника выбрать для функции, которая возвращает текущее время, чтобы тест всегда видел одну и ту же дату?
4. Почему интеграционные тесты помечают маркером и не запускают по умолчанию?

<details>
<summary>Ответы</summary>

1. Тест с `Mock` упадёт: `assert_called_once_with` сравнивает вызов буквально (позиционные против именованных аргументов), хотя поведение не изменилось. Тест с `FakeMailer` пройдёт: fake принимает аргументы в любой форме и проверяется результат. (При `create_autospec` вызовы нормализуются по сигнатуре и такой тест тоже пройдёт.)
2. `confirm(order_with_zero_total, mailer)` и `assert mailer.sent == []`.
3. Stub или fake: функция, возвращающая фиксированное время, передаётся параметром (`now=lambda: datetime(2026, 1, 1)`).
4. Они медленные, требуют внешних сервисов и могут завершиться ошибкой не по вине кода; маркер позволяет запускать быстрые тесты на каждое изменение, а интеграционные — отдельно.

</details>

## Частые ошибки

- `patch` не того имени: патч в месте определения, когда код уже импортировал имя к себе.
- Мок без `spec`: тест проходит при опечатке в имени метода.
- Тест проверяет, что вызвано, а не что получилось.
- Мок на каждый класс — тесты повторяют реализацию.
- Асинхронный тест без маркера — корутина не выполняется.

## Итоги

- Тестовый двойник заменяет внешнюю зависимость: stub возвращает ответ, mock запоминает вызовы, fake — упрощённая рабочая реализация.
- Внедрение зависимостей параметром делает код тестируемым без `patch`; `patch` подменяет имя там, где его используют.
- Обычный `Mock` принимает любые вызовы и скрывает опечатки; `create_autospec` проверяет имена и сигнатуры.
- Асинхронные тесты запускает `pytest-asyncio`, а Hypothesis проверяет свойства на сгенерированных данных.
- Fake проверяет результат, mock — способ вызова: первое устойчивее к рефакторингу.

**Дальше:** тесты проверяют код, который выполняется по очереди. [Следующий модуль](../14-asyncio/basics.ru.md) объясняет, как выполнять много ожидающих операций одновременно через asyncio.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md): autospec, AsyncMock, стратегии, интеграционные тесты
- [14 · Asyncio](../14-asyncio/overview.ru.md)

## Источники

- [unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [unittest.mock: Where to patch](https://docs.python.org/3/library/unittest.mock.html#where-to-patch)
- [pytest-asyncio](https://pytest-asyncio.readthedocs.io/en/stable/)
- [Hypothesis: Quickstart](https://hypothesis.readthedocs.io/en/latest/quickstart.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
