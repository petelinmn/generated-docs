---
title: "Test doubles: advanced theory"
lang: en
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

# Test doubles: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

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

A plain `Mock` accepts any name: a typo goes unnoticed.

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

A double built from the interface rejects missing methods and wrong arguments.

## A brittle test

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

The code works and the test failed: it checked how the argument was passed. Check the result and meaningful side effects.

## In C#

.NET has NSubstitute and Moq:

```csharp
var mailer = Substitute.For<IMailer>();
repository.Get(1).Returns(new Order(1, "a@example.com", 30));
mailer.Received(1).Send("a@example.com", Arg.Any<string>());
```

Time is replaced with `TimeProvider` (`FakeTimeProvider` from the `Microsoft.Extensions.TimeProvider.Testing` package).

## What not to mock

- Values and simple objects (`Order`): create real ones.
- Third-party libraries directly: wrap them in your own interface and mock it.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
