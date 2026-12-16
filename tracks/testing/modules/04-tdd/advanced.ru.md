---
title: "TDD: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 04-tdd
part: 1
tags: [tdd, red-green-refactor, unit-testing, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# TDD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Ошибка сначала становится тестом

```python
def initials(name: str) -> str:
    return "".join(part[0].upper() for part in name.split(" "))


def test_double_space_bug():  # written before the fix, reproduces the report
    assert initials("ada  lovelace") == "AL"
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
____________________________ test_double_space_bug ____________________________
test_bug.py:6: in test_double_space_bug
    assert initials("ada  lovelace") == "AL"
           ^^^^^^^^^^^^^^^^^^^^^^^^^
test_bug.py:2: in initials
    return "".join(part[0].upper() for part in name.split(" "))
           ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
test_bug.py:2: in <genexpr>
    return "".join(part[0].upper() for part in name.split(" "))
                   ^^^^^^^
E   IndexError: string index out of range
=========================== short test summary info ===========================
FAILED test_bug.py::test_double_space_bug - IndexError: string index out of r...
1 failed in 0.65s
```

После исправления (`split()` без аргумента):

```python
def initials(name: str) -> str:
    return "".join(part[0].upper() for part in name.split())


def test_double_space_bug():
    assert initials("ada  lovelace") == "AL"
```

```text
.                                                                        [100%]
1 passed in 0.56s
```

Такой тест остаётся и не даёт ошибке вернуться.

## Тактики

| Тактика | Когда |
|---|---|
| fake it — вернуть константу | неясно, как обобщить |
| triangulation — второй пример | константа перестаёт проходить |
| obvious implementation | решение очевидно |
| список тестов | записать случаи заранее и идти по одному |

## Размер шага

Цикл длится минуты. Если тест красный долго — шаг велик: откатитесь и возьмите случай проще.

## Ограничения

- Исследовательский код и UI-прототипы: сначала понять задачу, тесты потом.
- TDD не проектирует архитектуру за вас.
- Тесты «на каждый метод» мешают рефакторингу: проверяйте поведение.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Test Driven Development](https://martinfowler.com/bliki/TestDrivenDevelopment.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
