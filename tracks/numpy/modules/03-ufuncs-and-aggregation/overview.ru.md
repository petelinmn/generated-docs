---
title: "03 · Операции и агрегаты"
lang: ru
track: numpy
kind: module
doc: overview
slug: 03-ufuncs-and-aggregation
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Операции и агрегаты

🌐 **Русский** · [English](overview.en.md)

> Универсальная функция считает каждый элемент, агрегат сворачивает массив в одно число или в строку итогов по выбранной оси.

## Коротко

Модуль о расчётах: поэлементная арифметика, суммы, средние и максимумы по всей таблице и по осям, работа с пропусками `NaN` и делением на ноль.

## Ключевые идеи

- `+`, `*`, `>`, `np.sqrt` применяются к каждому элементу и возвращают массив той же формы.
- `sum`, `mean`, `max` сворачивают массив; `axis` называет ось, которая исчезнет.
- `argmax` возвращает номер, а не значение.
- Один `NaN` делает `NaN` всю сумму; для пропусков есть `nansum`, `nanmean`.
- Деление на ноль не останавливает программу: получится `inf` или `nan` и предупреждение.

## Минимальный пример

```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])   # products x days
price = np.array([[250], [90], [400]])

revenue = sales * price
print("by product:", revenue.sum(axis=1))
print("by day:    ", revenue.sum(axis=0))
print("total:     ", revenue.sum())
```

```text
by product: [2500  990 4800]
by day:     [3640 2050 1160 1440]
total:      8290
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| итоги по строкам и столбцам таблицы | `sum(axis=…)` |
| итоги по категориям | [groupby в pandas](../../../pandas/modules/06-groupby/overview.ru.md) |
| точные денежные суммы | целые копейки или `Decimal` |
| готовая статистика с проверкой гипотез | SciPy |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поэлементные функции, суммы и средние по осям, пропуски |
| [2. Продвинутая теория](advanced.ru.md) | `where` и `out`, накопления, взвешенное среднее, скользящее окно, предупреждения |
| [3. Экспертная теория](expert.ru.md) | методы ufunc, `errstate`, точность суммы, `ddof`, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 03-ufuncs-and-aggregation level 5` |
| 6. Тесты | пока не создан — `/learn numpy 03-ufuncs-and-aggregation level 6` |

## Связанные материалы

- [02 · Индексация и срезы](../02-indexing/overview.ru.md)
- [Группировка в pandas](../../../pandas/modules/06-groupby/overview.ru.md)
- [Представление данных, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
