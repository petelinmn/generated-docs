---
title: "01 · Массивы NumPy"
lang: ru
track: pandas
kind: module
doc: overview
slug: 01-numpy-arrays
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Массивы NumPy

🌐 **Русский** · [English](overview.en.md)

> Массив NumPy — это плотный блок однотипных чисел с формой. Операции применяются ко всему массиву сразу, без циклов Python.

## Коротко

Модуль про основу pandas: создание массивов, типы, индексацию, векторные операции, агрегаты по осям и broadcasting.

## Ключевые идеи

- У массива один `dtype` и фиксированная форма `shape`.
- Арифметика и сравнения поэлементные.
- Маска из булевых значений выбирает элементы.
- `axis` указывает, вдоль какого измерения сворачивать.
- Срез — представление тех же данных, а не копия.

## Минимальный пример

```python
import numpy as np

prices = np.array([500, 400, 900, 350])
qty = np.array([2, 5, 1, 0])

revenue = prices * qty              # element by element, no loop
print(revenue, revenue.sum())
print(prices * 1.1)
print(prices[qty > 0], prices[qty > 0].mean())
print(prices.dtype, revenue.shape, (prices * 1.1).dtype)
```

```text
[1000 2000  900    0] 3900
[550. 440. 990. 385.]
[500 400 900] 600.0
int64 (4,) float64
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| числовые массивы и матрицы | NumPy |
| таблицы с разными типами столбцов | [pandas](../02-series-and-dataframe/overview.ru.md) |
| десяток значений | списки Python |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | массивы, типы, формы, векторные операции, маски |
| [2. Продвинутая теория](advanced.ru.md) | broadcasting, оси, представления и копии, `where`, случайные числа |
| [3. Экспертная теория](expert.ru.md) | страйды, правила типов, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn pandas 01-numpy-arrays level 5` |
| 6. Тесты | пока не создан — `/learn pandas 01-numpy-arrays level 6` |

## Связанные материалы

- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Машинное обучение](../../../machine-learning/overview.ru.md)
- [01 · Массивы (NumPy)](../../../numpy/modules/01-arrays/overview.ru.md)
