---
title: "03 · Операции и агрегаты: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Операции и агрегаты: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Что такое ufunc

Универсальная функция — объект `np.ufunc`: набор скомпилированных циклов, по одному на сочетание типов. При вызове NumPy совмещает формы, выбирает цикл по типам и проходит по памяти.

```python
import numpy as np

a = np.array([2, 3, 4])
print(np.add.reduce(a), np.multiply.reduce(a))
print(np.multiply.accumulate(a))
print(np.multiply.outer(a, [1, 10]))

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(np.add.reduceat(sold, [0, 5]))      # [0:5] and [5:]
print(np.add.nin, np.add.nout, len(np.add.types))
```

```text
9 24
[ 2  6 24]
[[ 2 20]
 [ 3 30]
 [ 4 40]]
[14 16]
2 1 22
```

| Метод | Действие |
|---|---|
| `reduce` | свернуть ось: `add.reduce` — это `sum` |
| `accumulate` | промежуточные результаты: `cumsum` |
| `reduceat` | свернуть участки между границами |
| `outer` | каждый с каждым |
| `at` | на месте по номерам, с учётом повторов |

Общие параметры ufunc: `out`, `where`, `casting`, `dtype`, `order`, `subok`.

## Справочник

| Группа | Функции |
|---|---|
| арифметика | `add`, `subtract`, `multiply`, `divide`, `floor_divide`, `remainder`, `fmod`, `power`, `negative`, `divmod` |
| округление | `round`, `floor`, `ceil`, `trunc`, `rint` |
| степени и логарифмы | `sqrt`, `square`, `cbrt`, `exp`, `expm1`, `log`, `log1p`, `log2`, `log10` |
| сравнение | `maximum`, `minimum`, `fmax`, `fmin` (пропускают `nan`), `isclose` |
| проверки | `isnan`, `isinf`, `isfinite`, `signbit` |
| биты и логика | `bitwise_and`, `logical_and`, `bitwise_count`, `left_shift` |
| агрегаты | `sum`, `prod`, `mean`, `std`, `var`, `min`, `max`, `ptp`, `median`, `quantile`, `count_nonzero` |
| номера | `argmin`, `argmax`, `nanargmin`, `nanargmax` |
| накопление | `cumsum`, `cumprod`, `diff`, `ediff1d`, `cumulative_sum` |
| без учёта `nan` | `nansum`, `nanmean`, `nanstd`, `nanmin`, `nanmax`, `nanmedian`, `nanquantile` |

## Точность суммы

```python
import math
import numpy as np

a = np.full(1_000_000, 0.1)
loop = 0.0
for x in a.tolist():
    loop += x
print(loop)
print(a.sum())
print(math.fsum(a))

small = np.full(1_000_000, 0.1, dtype=np.float32)
print(small.sum(), small.sum(dtype=np.float64), np.add.accumulate(small)[-1])
```

```text
100000.00000133288
100000.00000000003
100000.0
100000.01 100000.00149011612 100958.34
```

Последовательное сложение копит ошибку: в цикле она заметна уже в двенадцатом знаке. `sum` складывает попарно (pairwise summation) и теряет намного меньше. `math.fsum` точен, но медленный. У `float32` запас всего 7 цифр: накопление `accumulate` без попарного сложения ушло далеко от 100 000. Тип накопителя задаёт параметр `dtype`.

Попарное сложение применяется вдоль быстрой оси памяти; при сумме по другой оси точность ниже.

## Подвох: `ddof`

```python
import statistics
import numpy as np

sample = np.array([3.0, 5.0, 4.0, 8.0])
print(sample.std().round(4), sample.std(ddof=1).round(4))
print(round(statistics.pstdev(sample.tolist()), 4), round(statistics.stdev(sample.tolist()), 4))
```

```text
1.8708 2.1602
1.8708 2.1602
```

`std` делит на n, то есть считает отклонение всей совокупности. Для оценки по выборке делят на n − 1: `ddof=1`. В pandas по умолчанию `ddof=1`, поэтому `series.std()` и `array.std()` различаются.

## Подвох: ошибки вычислений

```python
import numpy as np

with np.errstate(divide="raise"):
    try:
        np.array([1.0]) / np.array([0.0])
    except FloatingPointError as error:
        print(error)

with np.errstate(all="ignore"):
    print(np.array([1, 2]) // np.array([0, 1]))
print(np.geterr())
```

```text
divide by zero encountered in divide
[0 2]
{'divide': 'warn', 'over': 'warn', 'under': 'ignore', 'invalid': 'warn'}
```

- Реакцию на деление на ноль, переполнение и недопустимую операцию задаёт `np.errstate`: `ignore`, `warn`, `raise`, `call`, `print`, `log`.
- Целочисленное деление на ноль возвращает 0. Пропущенное предупреждение превращает ошибку в правдоподобное число.
- В тестах полезно `np.errstate(all="raise")`.

## Подвох: пустые массивы и `nan` в `argmax`

```python
import warnings
import numpy as np

empty = np.array([])
print(empty.sum(), empty.prod())
try:
    empty.max()
except ValueError as error:
    print(error)
print(empty.max(initial=0))
with warnings.catch_warnings(record=True) as caught:
    warnings.simplefilter("always")
    print(empty.mean())
    print([str(w.message) for w in caught][0])
print(np.array([3.0, np.nan, 1.0]).argmax(), np.nanargmax(np.array([3.0, np.nan, 1.0])))
```

```text
0.0 1.0
zero-size array to reduction operation maximum which has no identity
0.0
nan
Mean of empty slice
1 0
```

- У `sum` и `prod` есть нейтральный элемент (0 и 1), у `max` его нет — поэтому ошибка, если не указан `initial`.
- `mean` пустого массива — `nan` с предупреждением.
- `argmax` считает `nan` наибольшим и возвращает его номер.

## Вопросы с собеседований

<details>
<summary>Что такое ufunc?</summary>


Функция, которая применяется поэлементно, поддерживает broadcasting и приведение типов и имеет методы `reduce`, `accumulate`, `outer`, `at`, `reduceat`.


</details>

<details>
<summary>Что значит `axis=0` для матрицы?</summary>


Сворачивается первая ось, строки; остаётся по числу на столбец.


</details>

<details>
<summary>Чем `np.max` отличается от `np.maximum`?</summary>


Первый — агрегат одного массива, второй — поэлементный максимум двух.


</details>

<details>
<summary>Почему `a += 0.5` падает для целого массива, а `a = a + 0.5` нет?</summary>


Первое пишет в память `int64`, приведение `float64 → int64` небезопасно. Второе создаёт новый дробный массив.


</details>

<details>
<summary>Ускоряет ли `np.vectorize`?</summary>


Нет, это цикл Python с удобным broadcasting.


</details>

<details>
<summary>Почему `a.sum()` точнее цикла?</summary>


Сложение идёт попарно, ошибка растёт как log n, а не как n.


</details>

<details>
<summary>Почему `std` NumPy и pandas различаются?</summary>


Разный `ddof` по умолчанию: 0 и 1.


</details>

<details>
<summary>Как посчитать среднее только положительных?</summary>


`a.mean(where=a > 0)` или `a[a > 0].mean()`. Первое работает и по осям.


</details>

<details>
<summary>Как сложить значения по номеру группы?</summary>


`np.bincount(group, weights=values)` или `np.add.at`. Для отсортированных групп — `np.add.reduceat`.


</details>

<details>
<summary>Чем `np.fmax` отличается от `np.maximum`?</summary>


`maximum` возвращает `nan`, если он есть в паре, `fmax` — другое значение.


</details>

<details>
<summary>Что вернёт `np.array([5, 7]) // 0`?</summary>


Нули с предупреждением: у целых нет `inf` и `nan`.


</details>

## Чек-лист code review

- `axis` указан явно для многомерных данных.
- Использование `nan…`-функций обосновано, число пропусков известно.
- `where` в ufunc всегда вместе с `out`.
- `ddof` выбран осознанно.
- Длинные суммы `float32` накапливаются в `float64`.
- Предупреждения не отключены на всю программу.

## Связанные материалы

- [02 · Индексация и срезы](../02-indexing/overview.ru.md)
- [Группировка в pandas](../../../pandas/modules/06-groupby/overview.ru.md)
- [Представление данных, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [Universal functions (ufunc)](https://numpy.org/doc/stable/reference/ufuncs.html)
- [Mathematical functions](https://numpy.org/doc/stable/reference/routines.math.html)
- [numpy.errstate](https://numpy.org/doc/stable/reference/generated/numpy.errstate.html)
- [numpy.sum: notes on precision](https://numpy.org/doc/stable/reference/generated/numpy.sum.html)
- [numpy.std](https://numpy.org/doc/stable/reference/generated/numpy.std.html)
