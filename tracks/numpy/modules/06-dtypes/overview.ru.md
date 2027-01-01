---
title: "06 · Типы данных"
lang: ru
track: numpy
kind: module
doc: overview
slug: 06-dtypes
part: 2
levels: [1, 2, 3, 4]
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Типы данных

🌐 **Русский** · [English](overview.en.md)

> У каждого типа есть размер, а значит, и предел: целые переполняются без ошибки, дробные хранят ограниченное число цифр.

## Коротко

Модуль о том, какие числа, даты и строки помещаются в массив, что происходит, когда не помещаются, и как выбрать и сменить тип.

## Ключевые идеи

- Число в имени типа — размер в битах: `int8` хранит от −128 до 127.
- Переполнение целых не вызывает ошибки: значение «заворачивается».
- `float64` хранит около 15 цифр, `float32` — около 6–7; `0.1 + 0.2` не равно `0.3`.
- `astype` создаёт новый массив; дробная часть при переходе к целым отбрасывается.
- С NumPy 2 число Python принимает тип массива.

## Минимальный пример

```python
import numpy as np

stock = np.array([100, 120, 90], dtype=np.int8)
print(stock + stock)                       # does not fit: wraps around
print(stock.astype(np.int16) + stock)      # fits
```

```text
[-56 -16 -76]
[200 240 180]
```

## Когда использовать и когда нет

| Данные | Тип |
|---|---|
| количества, номера | `int64` |
| измерения, расчёты | `float64` |
| модели и изображения, где важен объём | `float32`, `uint8` |
| деньги | целые копейки в `int64` |
| даты | `datetime64[D]` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | целые, дробные и логические типы, диапазон, точность, `astype` |
| [2. Продвинутая теория](advanced.ru.md) | правила приведения NumPy 2, даты, строки, сравнение дробных |
| [3. Экспертная теория](expert.ru.md) | структурированные типы, `StringDType`, порядок байтов, `float16`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 06-dtypes level 5` |
| 6. Тесты | пока не создан — `/learn numpy 06-dtypes level 6` |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)
- [Дата и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)
