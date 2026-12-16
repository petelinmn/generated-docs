---
title: "Дизайн тестов: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 05-test-design
part: 1
tags: [test-design, boundary-value-analysis, equivalence-partitioning, decision-table]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Дизайн тестов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Антипаттерн: логика в тесте

```python
from shipping import shipping_cost


def test_shipping():  # many behaviours, logic in the test
    for total in (0, 100):
        for express in (False, True):
            expected = 0 if total >= 100 and not express else (10 if express else 5)
            assert shipping_cost(1, express, total) == expected
```

```text
.                                                                        [100%]
1 passed in 0.54s
```

Тест зелёный, но ожидаемое вычисляется копией правила, а первый сбой скроет остальные случаи. Нужна явная таблица, как выше.

## Читаемые падения

```python
def test_diff_is_readable():
    actual = {"id": 7, "items": ["pen", "ink"], "paid": False}
    assert actual == {"id": 7, "items": ["pen", "paper"], "paid": False}
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
____________________________ test_diff_is_readable ____________________________

    def test_diff_is_readable():
        actual = {"id": 7, "items": ["pen", "ink"], "paid": False}
>       assert actual == {"id": 7, "items": ["pen", "paper"], "paid": False}
E       AssertionError: assert {'id': 7, 'it...'paid': False} == {'id': 7, 'it...'paid': False}
E
E         Omitting 2 identical items, use -vv to show
E         Differing items:
E         {'items': ['pen', 'ink']} != {'items': ['pen', 'paper']}
E         Use -v to get more diff

test_message.py:3: AssertionError
=========================== short test summary info ===========================
FAILED test_message.py::test_diff_is_readable - AssertionError: assert {'id':...
1 failed in 0.61s
```

pytest показывает место расхождения в структурах, поэтому сравнивайте объекты целиком.

## Запахи тестов

| Запах | Что делать |
|---|---|
| длинная подготовка | билдер или фабрика объектов |
| `if`, циклы, вычисления | параметризация с явными значениями |
| имя `test_1` | имя про поведение |
| непонятные числа | именованные значения |
| один тест на всё | по тесту на поведение |

## Что ещё проверять

Пустое, один, много; `None`; нули и отрицательные; дубликаты; Unicode и пробелы; переходы состояний (оплатить уже отменённый заказ); ошибки зависимостей.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [pytest: Parametrizing tests](https://docs.pytest.org/en/stable/how-to/parametrize.html)
- [ISTQB Glossary](https://glossary.istqb.org/)
