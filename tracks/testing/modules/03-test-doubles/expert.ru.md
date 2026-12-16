---
title: "Тестовые дублёры: экспертная теория"
lang: ru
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

# Тестовые дублёры: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Как работает `Mock`

`Mock` создаёт атрибуты при первом обращении и записывает вызовы в `mock_calls`. `create_autospec` читает сигнатуры настоящего объекта и строит такой же набор. `patch("module.name")` временно заменяет имя **там, где оно используется**, а не там, где объявлено: после `from smtp import send` нужно патчить `orders.send`.

## Как работают моки в .NET

NSubstitute и Moq генерируют прокси-класс во время выполнения. Поэтому они заменяют интерфейсы и `virtual`-члены, но не статические и обычные методы sealed-классов.

## Две школы

Классическая (Detroit) предпочитает настоящие объекты и fake, проверяя состояние; лондонская мокает соседей и проверяет взаимодействие. Практика: мокать границы процесса (сеть, почта, время), остальное — настоящее.

## Справочник

| `unittest.mock` | Назначение |
|---|---|
| `return_value` | ответ |
| `side_effect` | исключение, функция или последовательность |
| `assert_called_once_with` | один вызов с аргументами |
| `assert_not_called` | вызова не было |
| `call_args_list` | все вызовы |
| `AsyncMock`, `assert_awaited_once` | для `async` |
| `patch`, `patch.object` | временная замена |

| NSubstitute | Назначение |
|---|---|
| `Returns` | ответ |
| `Throws` | исключение |
| `Received(n)`, `DidNotReceive()` | проверка вызовов |
| `Arg.Any<T>()`, `Arg.Is<T>(…)` | аргументы |

## Подвохи

### Подвох 1. `patch` не там

Патчить нужно имя в модуле, который его использует.

### Подвох 2. Fake расходится с настоящим

Упрощённая БД ведёт себя иначе (регистр, транзакции). Проверяйте fake и настоящую реализацию одним набором тестов.

### Подвох 3. `assert_called_with` смотрит только последний вызов

Лишние вызовы до него незаметны; нужен ровно один — `assert_called_once_with`, нужны все — `call_args_list`.

## Чек-лист code review

- [ ] Мокаются только границы процесса
- [ ] Дублёры по интерфейсу (autospec)
- [ ] Проверяется результат, а не внутренние вызовы
- [ ] Нет моков значений
- [ ] Fake проверен тем же контрактом
- [ ] Время и случайность внедрены

## Пример code review 1: тест повторяет реализацию

Плохой код:

```python
from unittest.mock import Mock

from orders import Order, send_receipt


def test_brittle():
    repository, mailer = Mock(), Mock()
    repository.get.return_value = Order(1, "a@example.com", 30)
    send_receipt(1, repository, mailer)
    repository.get.assert_called_once_with(order_id=1)  # checks HOW it was called
```

Замечания ревьюера: проверяется обращение к репозиторию, которое не является поведением; дублёры без спецификации; результат функции не проверяется.

Исправление:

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

## Вопросы с собеседований

**1. Что такое тестовый дублёр?**

<details><summary>Ответ</summary>

Замена зависимости в тесте.

</details>

**2. Чем stub отличается от mock?**

<details><summary>Ответ</summary>

Stub даёт ответы, mock проверяет вызовы.

</details>

**3. Что такое fake?**

<details><summary>Ответ</summary>

Упрощённая рабочая реализация.

</details>

**4. Зачем внедрять зависимости?**

<details><summary>Ответ</summary>

Чтобы заменять их в тестах и менять реализацию.

</details>

**5. Подвох: что вернёт несуществующий метод `Mock`?**

<details><summary>Ответ</summary>

Новый `Mock`, без ошибки.

</details>

**6. Почему много моков плохо?**

<details><summary>Ответ</summary>

Тест привязывается к реализации и ломается при рефакторинге.

</details>

**7. Где применять `patch`?**

<details><summary>Ответ</summary>

Там, где имя используется.

</details>

**8. Можно ли замокать статический метод в .NET?**

<details><summary>Ответ</summary>

Обычными библиотеками нет; оберните в интерфейс.

</details>

**9. Как тестировать код с текущим временем?**

<details><summary>Ответ</summary>

Внедрить часы (`TimeProvider`, функцию `now`).

</details>

**10. Нужен ли мок для DTO?**

<details><summary>Ответ</summary>

Нет, создайте настоящий объект.

</details>

## Шпаргалка

```text
dummy - fills a parameter     stub - canned answers
spy - records calls           mock - verifies calls
fake - working shortcut
mock the process boundary, use autospec, assert behaviour
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Python: unittest.mock](https://docs.python.org/3/library/unittest.mock.html)
- [Martin Fowler: Mocks Aren't Stubs](https://martinfowler.com/articles/mocksArentStubs.html)
- [NSubstitute: Getting started](https://nsubstitute.github.io/help/getting-started/)
