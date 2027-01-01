---
title: "01 · Массивы"
lang: ru
track: numpy
kind: module
doc: overview
slug: 01-arrays
part: 1
levels: [1, 2, 3, 4]
tags: [numpy, arrays, dtype, shape, vectorization]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 01 · Массивы

🌐 **Русский** · [English](overview.en.md)

> Массив NumPy — сетка значений одного типа. Вместо цикла по элементам пишется одна операция над всем массивом.

## Коротко

Модуль знакомит с `ndarray`: как создать массив, что означают форма и тип, чем он отличается от списка Python и когда выигрывает.

## Ключевые идеи

- Все элементы массива одного типа (`dtype`), а размеры (`shape`) задаются при создании.
- Операции применяются к каждому элементу: `sold * 250` умножает все продажи сразу.
- Массив занимает меньше памяти, чем список, и считается быстрее.
- Массив не растёт: `append` каждый раз создаёт новый.
- Присваивание приводит значение к типу массива: дробная часть в целом массиве пропадает.

## Минимальный пример

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
price = 250

revenue = sold * price
print(revenue)
print("total:", revenue.sum(), "best day:", revenue.argmax())
```

```text
[ 750 1250    0  500 1000 2250 1750]
total: 7500 best day: 5
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| много чисел одного типа, расчёты над всеми | NumPy |
| таблица с разными типами столбцов и подписями | [pandas](../../../pandas/modules/02-series-and-dataframe/overview.ru.md) |
| коллекция, которая растёт и меняется | список Python |
| десяток чисел без расчётов | список Python |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что такое массив, создание, форма и тип, отличие от списка |
| [2. Продвинутая теория](advanced.ru.md) | выбор функции создания, `arange` и `linspace`, память, вывод на экран |
| [3. Экспертная теория](expert.ru.md) | справочник создания и атрибутов, `asarray` и `copy`, скаляры, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn numpy 01-arrays level 5` |
| 6. Тесты | пока не создан — `/learn numpy 01-arrays level 6` |

## Связанные материалы

- [NumPy за один модуль (pandas)](../../../pandas/modules/01-numpy-arrays/overview.ru.md)
- [Типы и структуры данных Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- [Массивы и связные списки](../../../algorithms/modules/02-arrays-and-linked-lists/overview.ru.md)
- [Иерархия памяти и кеши](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md)
