---
title: "Property-based тесты: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 08-property-based-testing
part: 2
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Дизайн тестов](../05-test-design/overview.ru.md) · **Время:** ~3 ч

Модуль о свойствах, генераторах и сжатии контрпримеров в Hypothesis и FsCheck. Вывод скопирован из запуска: Hypothesis 6 на Python 3.15, FsCheck 3 на .NET 11. Для повторяемости случайность зафиксирована (`derandomize=True`).

## Свойство вместо примера

`rle.py` — кодирование длин серий:

```python
def encode(text: str) -> list[tuple[str, int]]:
    result: list[tuple[str, int]] = []
    for char in text:
        if result and result[-1][0] == char:
            result[-1] = (char, result[-1][1] + 1)
        else:
            result.append((char, 1))
    return result


def decode(pairs: list[tuple[str, int]]) -> str:
    return "".join(char * count for char, count in pairs)
```

```python
from hypothesis import given, settings, strategies as st

from rle import decode, encode


@settings(derandomize=True, database=None)  # repeatable runs for the docs
@given(st.text())
def test_decode_reverses_encode(text):
    assert decode(encode(text)) == text


@settings(derandomize=True, database=None)
@given(st.text(alphabet="ab"))
def test_neighbours_differ(text):
    pairs = encode(text)
    assert all(a[0] != b[0] for a, b in zip(pairs, pairs[1:]))
```

```text
..                                                                       [100%]
2 passed in 1.80s
```

По умолчанию Hypothesis пробует 100 случаев на тест, включая пустую строку и необычные символы.

## Контрпример и сжатие

```python
from hypothesis import given, settings, strategies as st


def total(numbers):
    return sum(n for n in numbers if n > -100)  # bug: drops large negatives


@settings(derandomize=True, database=None)
@given(st.lists(st.integers()))
def test_total_matches_sum(numbers):
    assert total(numbers) == sum(numbers)
```

```text
F                                                                        [100%]
================================== FAILURES ===================================
___________________________ test_total_matches_sum ____________________________
test_shrink.py:9: in test_total_matches_sum
    @given(st.lists(st.integers()))
                   ^^^
test_shrink.py:11: in test_total_matches_sum
    assert total(numbers) == sum(numbers)
E   assert 0 == -100
E    +  where 0 = total([-100])
E    +  and   -100 = sum([-100])
E   Failing test case: test_total_matches_sum(
E       numbers=[-100],
E   )
=========================== short test summary info ===========================
FAILED test_shrink.py::test_total_matches_sum - assert 0 == -100
1 failed in 0.76s
```

Из всех падающих списков показан самый простой: один элемент на границе ошибки.

## Что запомнить

- Описывайте свойства, а не примеры
- Сжатие даёт минимальный контрпример
- Туда-обратно и инварианты
- Модель для состояния
- Падения должны воспроизводиться

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Hypothesis documentation](https://hypothesis.readthedocs.io/en/latest/)
- [FsCheck documentation](https://fscheck.github.io/FsCheck/)
