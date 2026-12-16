---
title: "Property-based тесты"
lang: ru
track: testing
kind: module
doc: overview
slug: 08-property-based-testing
part: 2
levels: [1, 2, 3, 4]
tags: [property-based-testing, hypothesis, fscheck, shrinking]
versions: "Hypothesis 6, FsCheck 3, Python 3.15, .NET 11"
status: draft
updated: 2026-12-16
---

# Property-based тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Вместо отдельных примеров описывают **свойство**, верное для любых входов, а библиотека генерирует сотни случаев. Найдя контрпример, она **сжимает** (shrinking) его до минимального.

## Ключевые идеи

- Описывайте свойства, а не примеры
- Сжатие даёт минимальный контрпример
- Туда-обратно и инварианты
- Модель для состояния
- Падения должны воспроизводиться

## Минимальный пример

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

## Когда это нужно

- **Нужно:** парсеры, кодеки, алгоритмы, структуры.
- **Мало пользы:** простая склейка без свойств.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | свойства и сжатие |
| [2. Продвинутая](advanced.ru.md) | шаблоны свойств, stateful, FsCheck |
| [3. Экспертная](expert.ru.md) | генерация и фильтры |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: мутационное тестирование](../09-mutation-testing/overview.ru.md)
- [Алгоритмы](../../../algorithms/overview.ru.md)
- [Тестирование распределённых систем](../../../distributed-systems/modules/16-testing-distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
