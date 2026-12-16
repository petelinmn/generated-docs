---
title: "Тестовые дублёры: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
versions: "Python 3.15, pytest 9, .NET 11"
status: draft
updated: 2026-12-16
---

# Тестовые дублёры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## `unittest.mock`

```python
from unittest.mock import Mock, create_autospec

from orders import Mailer, Order, OrderRepository, send_receipt


def test_with_mocks():
    repository = create_autospec(OrderRepository, instance=True)
    repository.get.return_value = Order(1, "a@example.com", 30)  # stub
    mailer = create_autospec(Mailer, instance=True)              # mock

    send_receipt(1, repository, mailer)

    mailer.send.assert_called_once_with("a@example.com", "Receipt for order 1: 30")


def test_plain_mock_accepts_a_typo():
    mailer = Mock()
    mailer.sned("x", "y")  # no such method, but no error
    assert mailer.sned.called
```

```text
..                                                                       [100%]
2 passed in 0.56s
```

Простой `Mock` принимает любое имя: опечатка не замечается.

## `create_autospec`

```python
from unittest.mock import create_autospec

from orders import Mailer


def test_autospec_rejects_a_typo():
    mailer = create_autospec(Mailer, instance=True)
    mailer.sned("x", "y")
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
________________________ test_autospec_rejects_a_typo _________________________
test_autospec.py:8: in test_autospec_rejects_a_typo
    mailer.sned("x", "y")
    ^^^^^^^^^^^
..\..\..\..\..\..\..\..\Python\pythoncore-3.15-64\Lib\unittest\mock.py:697: in __getattr__
    raise AttributeError("Mock object has no attribute %r" % name)
E   AttributeError: Mock object has no attribute 'sned'
=========================== short test summary info ===========================
FAILED test_autospec.py::test_autospec_rejects_a_typo - AttributeError: Mock ...
1 failed in 0.63s
```

Дублёр по интерфейсу отклоняет несуществующие методы и неверные аргументы.

## Хрупкий тест

```python
from unittest.mock import Mock

from orders import Order, send_receipt


def test_brittle():
    repository, mailer = Mock(), Mock()
    repository.get.return_value = Order(1, "a@example.com", 30)
    send_receipt(1, repository, mailer)
    repository.get.assert_called_once_with(order_id=1)  # checks HOW it was called
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
________________________________ test_brittle _________________________________
test_brittle.py:10: in test_brittle
    repository.get.assert_called_once_with(order_id=1)  # checks HOW it was called
    ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
..\..\..\..\..\..\..\..\Python\pythoncore-3.15-64\Lib\unittest\mock.py:998: in assert_called_once_with
    return self.assert_called_with(*args, **kwargs)
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
..\..\..\..\..\..\..\..\Python\pythoncore-3.15-64\Lib\unittest\mock.py:986: in assert_called_with
    raise AssertionError(_error_message()) from cause
E   AssertionError: expected call not found.
E   Expected: get(order_id=1)
E     Actual: get(1)
=========================== short test summary info ===========================
FAILED test_brittle.py::test_brittle - AssertionError: expected call not found.
1 failed in 0.63s
```

Код работает, а тест упал: он проверял способ передачи аргумента. Проверяйте результат и значимые побочные эффекты.

## В C#

Для .NET есть NSubstitute и Moq:

```csharp
var mailer = Substitute.For<IMailer>();
repository.Get(1).Returns(new Order(1, "a@example.com", 30));
mailer.Received(1).Send("a@example.com", Arg.Any<string>());
```

Время заменяют через `TimeProvider` (`FakeTimeProvider` из пакета `Microsoft.Extensions.TimeProvider.Testing`).

## Что не мокать

- Значения и простые объекты (`Order`): создавайте настоящие.
- Чужие библиотеки напрямую: оберните в свой интерфейс и мокайте его.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
