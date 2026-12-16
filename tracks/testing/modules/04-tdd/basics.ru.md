---
title: "TDD: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Юнит-тесты](../02-unit-tests/overview.ru.md) · **Время:** ~2 ч

Модуль показывает цикл TDD по шагам на переводе чисел в римскую запись. Вывод скопирован из запуска: pytest 9 на Python 3.15.

## Красный: тест раньше кода

```python
def to_roman(number):
    return ""  # nothing implemented yet


def test_one():
    assert to_roman(1) == "I"
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
__________________________________ test_one ___________________________________

    def test_one():
>       assert to_roman(1) == "I"
E       AssertionError: assert '' == 'I'
E
E         - I

test_red.py:6: AssertionError
=========================== short test summary info ===========================
FAILED test_red.py::test_one - AssertionError: assert '' == 'I'
1 failed in 0.60s
```

Увидеть падение важно: значит, тест проверяет то, что нужно.

## Зелёный: простейшее решение

```python
def to_roman(number):
    return "I"  # the simplest thing that passes


def test_one():
    assert to_roman(1) == "I"
```

```text
.                                                                        [100%]
1 passed in 0.54s
```

Возврат константы — законный шаг: следующий тест заставит обобщить.

## Обобщение

```python
def to_roman(number):
    return "I" * number


def test_small_numbers():
    assert [to_roman(n) for n in (1, 2, 3)] == ["I", "II", "III"]


def test_five():
    assert to_roman(5) == "V"
```

```text
.F                                                                       [100%]
================================== FAILURES ===================================
__________________________________ test_five __________________________________

    def test_five():
>       assert to_roman(5) == "V"
E       AssertionError: assert 'IIIII' == 'V'
E
E         - V
E         + IIIII

test_repeat.py:10: AssertionError
=========================== short test summary info ===========================
FAILED test_repeat.py::test_five - AssertionError: assert 'IIIII' == 'V'
1 failed, 1 passed in 0.58s
```

Числа 1–3 уже работают, `5` требует нового правила.

## Результат после нескольких циклов

```python
import pytest

SYMBOLS = [(1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
           (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")]


def to_roman(number: int) -> str:
    if not 1 <= number <= 3999:
        raise ValueError("number must be in 1..3999")
    result = ""
    for value, symbol in SYMBOLS:
        count, number = divmod(number, value)
        result += symbol * count
    return result


@pytest.mark.parametrize("number, roman", [
    (1, "I"), (3, "III"), (4, "IV"), (5, "V"), (9, "IX"),
    (40, "XL"), (1987, "MCMLXXXVII"), (3999, "MMMCMXCIX"),
])
def test_to_roman(number, roman):
    assert to_roman(number) == roman


@pytest.mark.parametrize("number", [0, 4000])
def test_out_of_range(number):
    with pytest.raises(ValueError):
        to_roman(number)
```

```text
..........                                                               [100%]
10 passed in 0.58s
```

Правила появились как данные, а не как лестница `if`: это результат рефакторинга.

## Что запомнить

- Тест раньше кода
- Маленькие шаги
- Красный доказывает, что тест работает
- Рефакторинг — часть цикла
- Баг начинается с теста

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Test Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
