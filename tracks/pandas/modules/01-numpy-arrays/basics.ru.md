---
title: "01 · Массивы NumPy: базовая теория"
lang: ru
track: pandas
kind: module
doc: basics
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Массивы NumPy: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** Python: [списки и типы](../../../python/modules/02-types-and-data-structures/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

«Лавка чая» хочет посчитать выручку по тысячам строк продаж. Список Python хранит ссылки на отдельные объекты, и цикл по миллиону элементов медленный. **NumPy** хранит числа подряд в памяти и выполняет операцию над всеми сразу в коде на C. pandas построен поверх этой идеи. К концу модуля читатель умеет:

- создавать массивы и читать их форму и тип;
- считать без циклов;
- выбирать элементы по условию;
- агрегировать по строкам и столбцам.

## Модель: столбец таблицы как одно целое

**Массив** (`ndarray`) — ячейки одного типа, расположенные сеткой. **`dtype`** — тип элементов (`int64`, `float64`, `bool`). **`shape`** — размеры по каждому измерению. Формула в электронной таблице, растянутая на весь столбец, — та же идея: одна запись действует на все строки.

```mermaid
flowchart LR
  A["prices: 500 400 900 350"] --> M["* qty: 2 5 1 0"] --> R["1000 2000 900 0"] --> S["sum() = 3900"]
```

## Подготовка

```bash
python -m venv venv
source venv/bin/activate          # Windows PowerShell: venv\Scripts\Activate.ps1
python -m pip install "numpy==2.6.*"
```

## Операции без циклов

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

Разбор:

- `prices * qty` умножил элементы попарно.
- `qty > 0` дал массив `True` и `False` — **маску**; `prices[mask]` оставил подходящие.
- Умножение целых на `1.1` дало `float64`: тип результата выбирается по обоим операндам.

Почему это быстрее цикла:

```python
import timeit

import numpy as np

data = list(range(1_000_000))
array = np.arange(1_000_000)

loop = timeit.timeit(lambda: [x * 2 for x in data], number=5)
vector = timeit.timeit(lambda: array * 2, number=5)
print("vectorized is at least 5 times faster:", loop / vector > 5)
print(array.itemsize, "bytes per element,", array.nbytes, "bytes in total")
```

```text
vectorized is at least 5 times faster: True
8 bytes per element, 8000000 bytes in total
```

## Два измерения и оси

```python
import numpy as np

sales = np.arange(12).reshape(3, 4)   # 3 products x 4 weeks
print(sales)
print(sales.shape, sales.ndim, sales.size)
print(sales[1, 2], sales[1], sales[:, 0])
print(sales[0:2, 1:3])
print(sales.sum(), sales.sum(axis=0), sales.sum(axis=1))
print(np.zeros(3), np.ones((2, 2), dtype=int), np.linspace(0, 1, 5))
```

```text
[[ 0  1  2  3]
 [ 4  5  6  7]
 [ 8  9 10 11]]
(3, 4) 2 12
6 [4 5 6 7] [0 4 8]
[[1 2]
 [5 6]]
66 [12 15 18 21] [ 6 22 38]
[0. 0. 0.] [[1 1]
 [1 1]] [0.   0.25 0.5  0.75 1.  ]
```

- `sales[1, 2]` — строка 1, столбец 2; `sales[:, 0]` — весь первый столбец.
- `axis=0` сворачивает строки и даёт итог по каждому столбцу (неделе), `axis=1` — по каждой строке (товару).

## Когда использовать

**Подходит:** расчёты над однородными числами, линейная алгебра, подготовка данных для моделей.

**Не подходит:** таблица со строками, датами и числами вперемешку — для этого pandas.

| Структура | Типы | Операции над всем сразу |
|---|---|---|
| список | любые | нет |
| `array.array` | один числовой | нет |
| NumPy `ndarray` | один | да |
| pandas `DataFrame` | свой у столбца | да, с метками |

## Попробуйте сами

<details>
<summary>Что выведет `prices + qty`?</summary>


`[502 405 901 350]`: поэлементная сумма.


</details>

<details>
<summary>Что вернёт `sales.mean(axis=1)` для массива 3×4 из примера?</summary>


`[1.5 5.5 9.5]`: среднее по каждой строке.


</details>

## Ошибки новичка

- ❌ `if array > 0:` → ✅ `.any()` или `.all()`: у массива нет одного истинностного значения.
- ❌ `and`, `or` между масками → ✅ `&`, `|` и скобки.
- ❌ `np.append` в цикле → ✅ собрать список и создать массив один раз.
- ❌ Путать `axis` → ✅ «какое измерение исчезнет».

## Итоги

- Массив: один тип, форма, непрерывная память.
- Операции поэлементные и быстрые.
- Маски выбирают и изменяют элементы.
- `axis` задаёт направление свёртки.

**Дальше:** у чисел нет имён. [Модуль 02](../02-series-and-dataframe/overview.ru.md) добавляет метки строк и столбцов.

## Связанные материалы

- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Машинное обучение](../../../machine-learning/overview.ru.md)

## Источники

- [NumPy: the absolute basics for beginners](https://numpy.org/doc/stable/user/absolute_beginners.html)
- [Indexing on ndarrays](https://numpy.org/doc/stable/user/basics.indexing.html)
- [Data types](https://numpy.org/doc/stable/user/basics.types.html)
