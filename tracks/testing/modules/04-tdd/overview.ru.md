---
title: "TDD"
lang: ru
track: testing
kind: module
doc: overview
slug: 04-tdd
part: 1
levels: [1, 2, 3, 4]
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD

🌐 **Русский** · [English](overview.en.md)

## Коротко

TDD (test-driven development) — писать тест раньше кода, короткими циклами **красный → зелёный → рефакторинг**. Тест фиксирует желаемое поведение, код делается простейшим, потом улучшается под защитой тестов.

## Ключевые идеи

- Тест раньше кода
- Маленькие шаги
- Красный доказывает, что тест работает
- Рефакторинг — часть цикла
- Баг начинается с теста

## Минимальный пример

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

## Когда это нужно

- **Полезно:** ясные правила, алгоритмы, исправление багов.
- **Неудобно:** исследование и визуальные прототипы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | цикл по шагам |
| [2. Продвинутая](advanced.ru.md) | баги через тест, тактики, ограничения |
| [3. Экспертная](expert.ru.md) | рефакторинг, стратегии |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: дизайн тестов](../05-test-design/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
