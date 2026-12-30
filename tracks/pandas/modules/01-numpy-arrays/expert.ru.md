---
title: "01 · Массивы NumPy: экспертная теория"
lang: ru
track: pandas
kind: module
doc: expert
slug: 01-numpy-arrays
part: 1
tags: [numpy, arrays, vectorization, broadcasting, dtype]
versions: "NumPy 2.6; Python 3.12+"
status: draft
updated: 2026-12-30
---

# 01 · Массивы NumPy: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Как устроен массив

Массив — это буфер байтов плюс описание: `dtype`, `shape` и **strides** — на сколько байтов сдвинуться, чтобы перейти к следующему элементу по каждой оси. Транспонирование, срезы и `reshape` часто меняют только описание.

```python
import numpy as np

a = np.arange(12, dtype=np.int32).reshape(3, 4)
print(a.strides, a.T.strides)
print(a.T.base is not None, a.flags["C_CONTIGUOUS"], a.T.flags["C_CONTIGUOUS"])
r = a.ravel()
f = a.flatten()
r[0] = 99
print(a[0, 0], f[0])
```

```text
(16, 4) (4, 16)
True True False
99 0
```

- `int32` занимает 4 байта: шаг по строке 16, по столбцу 4.
- `ravel` по возможности возвращает представление, `flatten` — всегда копию.
- Обход по строкам непрерывного (C-порядок) массива лучше использует кеш процессора.

## Подвох: типы фиксированной ширины

```python
import numpy as np

small = np.array([100, 120], dtype=np.int8)
print(small + small)          # wraps around silently
print(small.astype(np.int16) * 2)
print((np.array([1, 2]) / 2).dtype, (np.array([1, 2]) // 2).dtype)
ints = np.array([1, 2, 3])
ints[0] = 7.9                 # truncated to the array dtype
print(ints)
print((np.float32(1.5) + 2.5).dtype)
print((np.array([100], dtype=np.int8) + 100), (np.array([1], dtype=np.int8) + 1).dtype)
```

```text
[-56 -16]
[200 240]
float64 int64
[7 2 3]
float32
[-56] int8
```

Целые NumPy переполняются молча, в отличие от `int` в Python. Присваивание дробного в целочисленный массив отбрасывает дробь. С NumPy 2 число Python принимает тип массива, а не расширяет его.

## Подвох: дробные и NaN

```python
import numpy as np

x = np.array([0.1, 0.2, 0.3])
print(x.sum() == 0.6, np.isclose(x.sum(), 0.6))
data = np.array([1.0, np.nan, 3.0])
print(data.mean(), np.nanmean(data))
print(np.nan == np.nan, np.isnan(data))
```

```text
False True
nan 2.0
False [False  True False]
```

`NaN` не равен даже себе; обычные агрегаты «заражаются» им, есть `nan`-версии.

## Справочник

| Группа | Функции |
|---|---|
| создание | `array`, `zeros`, `ones`, `full`, `arange`, `linspace`, `eye` |
| форма | `reshape`, `ravel`, `transpose`, `concatenate`, `stack`, `split` |
| агрегаты | `sum`, `mean`, `std`, `min`, `max`, `argmax`, `cumsum`, `median`, `percentile` |
| логика | `where`, `select`, `any`, `all`, `isin`, `isclose` |
| линейная алгебра | `@`, `dot`, `linalg.solve`, `linalg.inv`, `linalg.norm` |
| ввод-вывод | `save`, `load`, `loadtxt`, `savetxt` |

## Вопросы с собеседований

<details>
<summary>Почему NumPy быстрее списков?</summary>


Однотипные значения лежат подряд, цикл выполняется в компилированном коде без проверки типа каждого элемента, возможны SIMD-инструкции.


</details>

<details>
<summary>Что такое broadcasting?</summary>


Правило совмещения массивов разной формы без копирования данных.


</details>

<details>
<summary>Представление или копия у `a[1:3]` и `a[[1, 2]]`?</summary>


Первое — представление, второе — копия.


</details>

<details>
<summary>Что такое strides?</summary>


Шаги в байтах по каждой оси, по которым вычисляется адрес элемента.


</details>

<details>
<summary>Что произойдёт при переполнении `int8`?</summary>


Значение завернётся без ошибки.


</details>

<details>
<summary>Как сравнивать дробные массивы?</summary>


`np.isclose` или `np.allclose`.


</details>

<details>
<summary>Что значит `axis=0`?</summary>


Свернуть первое измерение: для матрицы — результат по столбцам.


</details>

<details>
<summary>`ravel` и `flatten`?</summary>


Первый старается вернуть представление, второй копирует.


</details>

<details>
<summary>Что такое `dtype=object`?</summary>


Массив ссылок на объекты Python: без преимуществ скорости.


</details>

<details>
<summary>Как получить воспроизводимые случайные числа?</summary>


`np.random.default_rng(seed)`.


</details>

## Чек-лист code review

- Нет циклов Python там, где есть векторная операция.
- Тип задан там, где возможны переполнение или потеря дроби.
- Изменение срезов намеренно.
- Дробные не сравниваются через `==`.
- Случайность с генератором и `seed`.

## Связанные материалы

- [Анализ данных на Python](../../../python/modules/21-data-analysis/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)
- [Машинное обучение](../../../machine-learning/overview.ru.md)

## Источники

- [The N-dimensional array](https://numpy.org/doc/stable/reference/arrays.ndarray.html)
- [NumPy 2 type promotion](https://numpy.org/doc/stable/reference/arrays.promotion.html)
- [Internal organization of NumPy arrays](https://numpy.org/doc/stable/dev/internals.html)
