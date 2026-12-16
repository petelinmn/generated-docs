---
title: "Тесты для унаследованного кода: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Тесты для унаследованного кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Рефакторинг под защитой

```python
def old(total, vip):
    if vip:
        total = total * 0.9
    if total > 1000:
        total -= 50
    return round(total, 2)


def new(total, vip):
    if total > 1000:  # "harmless" reordering of the two rules
        total -= 50
    if vip:
        total = total * 0.9
    return round(total, 2)


def test_refactoring_keeps_behaviour():
    for total in (0, 100, 1000, 1001, 1200, 2000):
        for vip in (False, True):
            assert new(total, vip) == old(total, vip), (total, vip)
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
______________________ test_refactoring_keeps_behaviour _______________________
test_refactor.py:20: in test_refactoring_keeps_behaviour
    assert new(total, vip) == old(total, vip), (total, vip)
E   AssertionError: (1001, True)
E   assert 855.9 == 900.9
E    +  where 855.9 = new(1001, True)
E    +  and   900.9 = old(1001, True)
=========================== short test summary info ===========================
FAILED test_refactor.py::test_refactoring_keeps_behaviour - AssertionError: (...
1 failed in 0.68s
```

«Безобидная» перестановка правил изменила поведение; тест назвал конкретный вход.

## Швы

Шов — место, где можно изменить поведение, не редактируя код там же: параметр, импорт, виртуальный метод, интерфейс.

| Приём | Суть |
|---|---|
| sprout method | новую логику писать отдельной тестируемой функцией |
| wrap method | обернуть старый метод новым |
| extract interface | выделить интерфейс для зависимости |
| parameterize constructor | передавать зависимость снаружи |
| subclass and override | подменить метод в наследнике теста |

```python
def price_after_discount(total: float, vip: bool) -> float:  # "sprout": new code, tested
    return total * 0.9 if vip else total


def test_vip_discount():
    assert price_after_discount(100, vip=True) == 90
```

```text
.                                                                        [100%]
1 passed in 0.71s
```

## Порядок работы

1. Найти, что менять, и где это проверить.
2. Зафиксировать поведение тестами.
3. Разорвать зависимости минимальными механическими правками.
4. Изменить и рефакторить маленькими шагами с коммитами.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
