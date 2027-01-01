---
title: "06 · Типы данных: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Типы данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Какой тип у результата

Если типы разные, NumPy выбирает общий. Правила NumPy 2 (NEP 50) зависят только от типов, а не от значений:

```python
import numpy as np

def show(a, b):
    print(f"{str(getattr(a, 'dtype', type(a).__name__)):8} + {str(getattr(b, 'dtype', type(b).__name__)):8} -> {(a + b).dtype}")

i8, i32, u64 = (np.ones(2, dtype=t) for t in (np.int8, np.int32, np.uint64))
f32, f64 = (np.ones(2, dtype=t) for t in (np.float32, np.float64))
show(i8, i32)
show(i32, f32)
show(f32, f64)
show(u64, i32)
show(f32, 1.5)                  # a Python number adapts to the array
show(f32, np.float64(1.5))      # a NumPy scalar does not
show(i8, 1)
print(np.result_type(np.int32, np.float32), np.can_cast(np.float64, np.float32, "same_kind"), np.can_cast(np.float64, np.int64, "same_kind"))
```

```text
int8     + int32    -> int32
int32    + float32  -> float64
float32  + float64  -> float64
uint64   + int32    -> float64
float32  + float    -> float32
float32  + float64  -> float64
int8     + int      -> int8
float64 True False
```

- Из двух целых берётся более широкий. Целое с дробным даёт дробное, достаточное для целого: `int32 + float32 → float64`.
- `uint64` со знаковым целым даёт `float64`: общего целого типа нет, и большие номера теряют точность.
- **Число Python** (`1.5`) подстраивается под массив: `float32` остаётся `float32`.
- **Скаляр NumPy** (`np.float64(1.5)`) имеет собственный тип и расширяет результат. Одно такое число незаметно превращает `float32`-расчёт в `float64`.

Приведение при записи на месте контролирует `casting`: по умолчанию `same_kind` разрешает `float64 → float32`, но не `float64 → int64`.

## Даты и промежутки

```python
import numpy as np

day = np.datetime64("2026-02-27")
print(day + np.arange(4))
print(np.datetime64("2026-03-10") - day)

orders = np.array(["2026-01-15T10:30", "2026-01-31T18:00", "2026-02-01T09:15"], dtype="datetime64[m]")
print(np.diff(orders), np.diff(orders) / np.timedelta64(1, "h"))
months = orders.astype("datetime64[M]")
print(np.unique(months, return_counts=True))
print(np.isnat(np.array(["2026-01-01", "NaT"], dtype="datetime64[D]")))
print(np.busday_count("2026-01-05", "2026-01-12"), np.is_busday(day))
```

```text
['2026-02-27' '2026-02-28' '2026-03-01' '2026-03-02']
11 days
[23490   915] [391.5   15.25]
(array(['2026-01', '2026-02'], dtype='datetime64[M]'), array([2, 1]))
[False  True]
5 True
```

- У `datetime64` есть единица: `D`, `h`, `m`, `s`, `M`… Разность дат — `timedelta64`.
- Деление на `np.timedelta64(1, "h")` переводит промежуток в число часов.
- Приведение к `datetime64[M]` отбрасывает день: готовый ключ для группировки по месяцам.
- `NaT` — «не время», аналог `nan`; проверка — `np.isnat`.
- `busday_count` и `is_busday` учитывают выходные, праздники передают параметром `holidays`.

Часовых поясов у `datetime64` нет. Для них берут [pandas](../../../pandas/modules/08-time-series/overview.ru.md) или `datetime`.

## Строки

```python
import numpy as np

names = np.array(["tea", "cup"])
names[0] = "teapot"
print(names, names.dtype)

names = np.array(["tea", "cup"], dtype=np.dtypes.StringDType())
names[0] = "teapot"
print(names, names.dtype)
print(np.strings.upper(names), np.strings.str_len(names), np.strings.startswith(names, "te"))
```

```text
['tea' 'cup'] <U3
['teapot' 'cup'] StringDType()
['TEAPOT' 'CUP'] [6 3] [ True False]
```

Тип `<U3` выделяет ровно три символа, и длинное слово **обрезается молча**. `StringDType` (NumPy 2.0+) хранит строки любой длины. Функции над строками собраны в `np.strings`.

## Сравнение дробных

```python
import numpy as np

plan = np.array([100.0, 0.0, 1e9])
fact = np.array([100.0 + 1e-7, 1e-9, 1e9 + 1])
print(plan == fact)
print(np.isclose(plan, fact), np.allclose(plan, fact))
print(np.isclose(1e-9, 2e-9), np.isclose(1e-9, 2e-9, atol=0))
np.testing.assert_allclose(plan, fact, rtol=1e-6, atol=1e-6)
```

```text
[False False False]
[ True  True  True] True
True False
```

`isclose` проверяет `|a − b| <= atol + rtol * |b|`. Два подвоха: допуск `atol=1e-8` велик для крошечных чисел, поэтому `1e-9` и `2e-9` «близки»; сравнение с нулём держится только на `atol`. В тестах удобен `np.testing.assert_allclose`: он печатает различия, а его `atol` по умолчанию равен нулю.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `float32` + скаляр из `mean()` | тип и память выросли | `dtype=np.float32` у агрегата или число Python |
| строка длиннее типа | обрезка без ошибки | `StringDType` или запас ширины |
| `isclose` для чисел порядка 1e-9 | всё «равно» | задать `atol` |
| номера `uint64` вместе с `int64` | `float64` и потеря цифр | один целый тип |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)
- [Дата и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)

## Источники

- [Data type promotion in NumPy](https://numpy.org/doc/stable/reference/arrays.promotion.html)
- [Datetimes and timedeltas](https://numpy.org/doc/stable/reference/arrays.datetime.html)
- [Working with arrays of strings](https://numpy.org/doc/stable/user/basics.strings.html)
- [numpy.testing.assert_allclose](https://numpy.org/doc/stable/reference/generated/numpy.testing.assert_allclose.html)
