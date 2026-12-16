---
title: "Test doubles: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
versions: "Python 3.15, pytest 9, .NET 11"
status: draft
updated: 2026-12-16
---

# Test doubles: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How `Mock` works

`Mock` creates attributes on first access and records calls in `mock_calls`. `create_autospec` reads the signatures of the real object and builds the same set. `patch("module.name")` temporarily replaces a name **where it is used**, not where it is declared: after `from smtp import send` you patch `orders.send`.

## How mocks work in .NET

NSubstitute and Moq generate a proxy class at run time. So they replace interfaces and `virtual` members, not static methods or ordinary methods of sealed classes.

## Two schools

The classical (Detroit) one prefers real objects and fakes and checks state; the London one mocks neighbours and checks interaction. Practice: mock the process boundaries (network, mail, time), keep the rest real.

## Reference

| `unittest.mock` | Purpose |
|---|---|
| `return_value` | the answer |
| `side_effect` | an exception, function or sequence |
| `assert_called_once_with` | one call with these arguments |
| `assert_not_called` | there was no call |
| `call_args_list` | all calls |
| `AsyncMock`, `assert_awaited_once` | for `async` |
| `patch`, `patch.object` | temporary replacement |

| NSubstitute | Purpose |
|---|---|
| `Returns` | the answer |
| `Throws` | an exception |
| `Received(n)`, `DidNotReceive()` | call checks |
| `Arg.Any<T>()`, `Arg.Is<T>(…)` | arguments |

## Gotchas

### Gotcha 1. `patch` in the wrong place

Patch the name in the module that uses it.

### Gotcha 2. A fake drifts from the real thing

A simplified database behaves differently (case, transactions). Check the fake and the real implementation with one set of tests.

### Gotcha 3. `assert_called_with` looks only at the last call

Extra calls before it go unnoticed; for exactly one use `assert_called_once_with`, for all of them `call_args_list`.

## Code review checklist

- [ ] Only process boundaries are mocked
- [ ] Doubles follow the interface (autospec)
- [ ] The result is checked, not internal calls
- [ ] No mocks of values
- [ ] The fake passes the same contract
- [ ] Time and randomness are injected

## Code review example 1: a test that repeats the implementation

Bad code:

```python
from unittest.mock import Mock

from orders import Order, send_receipt


def test_brittle():
    repository, mailer = Mock(), Mock()
    repository.get.return_value = Order(1, "a@example.com", 30)
    send_receipt(1, repository, mailer)
    repository.get.assert_called_once_with(order_id=1)  # checks HOW it was called
```

Reviewer remarks: a repository access is checked, which is not behaviour; doubles without a specification; the function result is not checked.

The fix:

```python
from orders import Order, send_receipt


class InMemoryOrders:  # fake: a real, simplified implementation
    def __init__(self, *orders):
        self.orders = {o.id: o for o in orders}

    def get(self, order_id):
        return self.orders.get(order_id)


class SpyMailer:  # spy: records calls
    def __init__(self):
        self.sent = []

    def send(self, to, subject):
        self.sent.append((to, subject))


def test_sends_receipt_to_the_customer():
    mailer = SpyMailer()
    assert send_receipt(1, InMemoryOrders(Order(1, "a@example.com", 30)), mailer)
    assert mailer.sent == [("a@example.com", "Receipt for order 1: 30")]


def test_unknown_order_sends_nothing():
    mailer = SpyMailer()
    assert not send_receipt(2, InMemoryOrders(), mailer)
    assert mailer.sent == []
```

## Interview questions

**1. What is a test double?**

<details><summary>Answer</summary>

A replacement of a dependency in a test.

</details>

**2. How does a stub differ from a mock?**

<details><summary>Answer</summary>

A stub gives answers, a mock verifies calls.

</details>

**3. What is a fake?**

<details><summary>Answer</summary>

A simplified working implementation.

</details>

**4. Why inject dependencies?**

<details><summary>Answer</summary>

To replace them in tests and change the implementation.

</details>

**5. Trick: what does a missing method of `Mock` return?**

<details><summary>Answer</summary>

A new `Mock`, without an error.

</details>

**6. Why are many mocks bad?**

<details><summary>Answer</summary>

The test is tied to the implementation and breaks on refactoring.

</details>

**7. Where to apply `patch`?**

<details><summary>Answer</summary>

Where the name is used.

</details>

**8. Can a static method be mocked in .NET?**

<details><summary>Answer</summary>

Not with the usual libraries; wrap it in an interface.

</details>

**9. How to test code that uses the current time?**

<details><summary>Answer</summary>

Inject a clock (`TimeProvider`, a `now` function).

</details>

**10. Does a DTO need a mock?**

<details><summary>Answer</summary>

No, create a real object.

</details>

## Cheat sheet

```text
dummy - fills a parameter     stub - canned answers
spy - records calls           mock - verifies calls
fake - working shortcut
mock the process boundary, use autospec, assert behaviour
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
