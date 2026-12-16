---
title: "Упражнения: тестовые дублёры"
lang: ru
track: testing
kind: module
doc: exercises
slug: 03-test-doubles
part: 1
tags: [test-doubles, mocking, stub, fake, spy]
status: draft
updated: 2026-12-16
---

# Упражнения: тестовые дублёры

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Свой stub

Напишите репозиторий, который всегда бросает `TimeoutError`, и проверьте, что ошибка доходит до вызывающего.

<details><summary>Подсказка</summary>

`pytest.raises`.

</details>

<details><summary>Решение</summary>

```python
class BrokenOrders:
    def get(self, order_id):
        raise TimeoutError("db")


def test_timeout_is_not_swallowed():
    with pytest.raises(TimeoutError):
        send_receipt(1, BrokenOrders(), SpyMailer())
```

</details>

## 2. Autospec

Замените `Mock` в хрупком тесте и уберите лишнюю проверку.

<details><summary>Подсказка</summary>

Проверьте письмо.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. Часы

Функция проверяет, просрочен ли счёт. Сделайте время заменяемым.

<details><summary>Подсказка</summary>

Параметр `today`.

</details>

<details><summary>Решение</summary>

```python
def is_overdue(due, today):
    return today > due


def test_due_day_is_not_overdue():
    day = date(2026, 1, 1)
    assert not is_overdue(day, today=day)
```

</details>
