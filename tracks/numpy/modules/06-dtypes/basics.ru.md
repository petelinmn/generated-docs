---
title: "06 · Типы данных: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Типы данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы](../01-arrays/overview.ru.md), [операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Остатки на складе сохранили в компактном типе, сложили два склада — и получили отрицательное количество. Ошибки не было. В Python целые числа растут сколько нужно, в NumPy у каждого типа есть граница. После модуля читатель умеет:

- выбирать тип под данные;
- узнавать последствия переполнения и округления;
- безопасно переводить один тип в другой.

## Модель: счётчик пробега

Механический счётчик на три цифры после 999 показывает 000: для тысячи нет места. Целый тип NumPy устроен так же, только его «цифры» — биты. У дробного типа похожее ограничение на число значащих цифр: большое число он хранит, но с потерей мелких разрядов.

```mermaid
flowchart LR
  A["int8: 127"] -->|"+ 1"| B["−128"]
  C["float32: 16 777 216"] -->|"+ 1"| D["16 777 216"]
```

## Какие типы бывают

```python
import numpy as np

for t in (np.int8, np.int16, np.int32, np.int64, np.uint8):
    info = np.iinfo(t)
    print(f"{t.__name__:6} {info.min} .. {info.max}")
for t in (np.float16, np.float32, np.float64):
    info = np.finfo(t)
    print(f"{t.__name__:8} digits: {info.precision:2}  max: {info.max:.3g}")
```

```text
int8   -128 .. 127
int16  -32768 .. 32767
int32  -2147483648 .. 2147483647
int64  -9223372036854775808 .. 9223372036854775807
uint8  0 .. 255
float16  digits:  3  max: 6.55e+04
float32  digits:  6  max: 3.4e+38
float64  digits: 15  max: 1.8e+308
```

| Тип | Что хранит | Когда брать |
|---|---|---|
| `int64` | целые, обычный выбор | количества, номера заказов |
| `uint8` | 0…255 | пиксели, байты |
| `float64` | дробные, обычный выбор | расчёты |
| `float32` | дробные, вдвое меньше памяти | большие модели, графика |
| `bool` | `True` и `False` | маски |
| `datetime64` | дата и время | см. [продвинутую часть](advanced.ru.md) |

`u` в начале (unsigned) значит «без знака»: отрицательных нет, зато верхняя граница вдвое дальше.

## Переполнение

```python
import numpy as np

pixels = np.array([200, 250], dtype=np.uint8)
print(pixels + 10)
print(pixels - np.array([210, 0], dtype=np.uint8))
try:
    pixels + 300
except OverflowError as error:
    print(error)
print(pixels.sum(), pixels.sum().dtype)
print(pixels.mean())
```

```text
[210   4]
[246 250]
Python integer 300 out of bounds for uint8
450 uint64
225.0
```

- 250 + 10 = 260, в `uint8` это 260 − 256 = 4. **Переполнение** (overflow) прошло без предупреждения.
- 200 − 210 дало 246: у беззнакового типа нет −10.
- Число 300 само не помещается в `uint8`, и это NumPy замечает сразу.
- `sum` и `mean` безопаснее: сумма маленьких целых копится в широком типе.

Защита проста: считать в `int64`, а маленькие типы использовать только для хранения.

## Смена типа

```python
import numpy as np

price = np.array([249.99, 90.5, -3.7])
print(price.astype(np.int64))
print(np.round(price).astype(np.int64))
print(np.array(["12", "7"]).astype(np.int64), np.array([0, 3]).astype(bool))
print(np.array([300, -1]).astype(np.uint8))
```

```text
[249  90  -3]
[250  90  -4]
[12  7] [False  True]
[ 44 255]
```

- `astype` всегда возвращает новый массив.
- При переходе к целым дробная часть **отбрасывается**: `249.99` стало 249. Если нужно округление, сначала вызывают `np.round`.
- Строки с числами превращаются в числа; ноль — `False`, остальное — `True`.
- В `uint8` 300 превратилось в 44, а −1 — в 255: `astype` границы не проверяет.

## Дробные числа неточны

```python
import numpy as np

a = np.array([0.1, 0.2, 0.3])
print(a.sum() == 0.6, a[0] + a[1] == a[2])
print(np.isclose(a[0] + a[1], a[2]))
print(np.float32(0.1) == np.float64(0.1), f"{float(np.float32(0.1)):.10f}")
print(np.float32(16_777_216) + np.float32(1))
```

```text
False False
True
False 0.1000000015
1.6777216e+07
```

Компьютер хранит дроби в двоичной системе, и `0.1` в ней бесконечна, как 1/3 в десятичной. Поэтому:

- дробные не сравнивают через `==`, для этого есть `np.isclose`;
- `float32` от `float64` отличается уже в девятой цифре;
- у `float32` после 16 777 216 единица уже не видна: следующего целого в нём нет.

Подробности — в модуле [о представлении данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md).

## Когда использовать

**Обычный выбор:** `int64` и `float64`. Они безопасны почти для всех расчётов.

**Меньший тип подходит,** когда массив занимает гигабайты или формат задан извне: пиксели, звук, вход нейросети.

**Не подходит, лучше взять другое:**

- деньги в `float64` → целые копейки: сумма останется точной;
- числа больше 9·10¹⁸ → `int` Python или `dtype=object`, но без скорости;
- точные десятичные дроби → `decimal.Decimal` вне NumPy.

| | `int` Python | `int64` | `float64` | `Decimal` |
|---|---|---|---|---|
| Предел | память | ±9,2·10¹⁸ | ±1,8·10³⁰⁸, 15 цифр | задаётся |
| При превышении | растёт | заворачивается | `inf` | ошибка |
| Скорость в массиве | — | высокая | высокая | низкая |

## Попробуйте сами

<details>
<summary>Счётчик в `uint8` увеличили 260 раз. Что в нём?</summary>


```python
import numpy as np

counts = np.zeros(3, dtype=np.uint8)
for _ in range(260):
    counts += 1
print(counts)
```

```text
[4 4 4]
```

260 − 256 = 4. Счётчик посещений в таком типе «обнулялся» бы каждые 256 посетителей.


</details>

<details>
<summary>Что вернёт `np.array([2.5, 3.5]).astype(int)`? А `np.round` от тех же чисел?</summary>


`[2 3]` — дробь отброшена. `np.round` вернёт `[2. 4.]`: половина округляется к чётному.


</details>

<details>
<summary>Почему `np.array([1, 2, 3]) / 2` не целый массив?</summary>


`/` всегда даёт `float64`. Целочисленное деление — `//`.


</details>

## Ошибки новичка

- ❌ Экономить память типом `int8` и считать в нём → ✅ перед расчётом `astype(np.int64)`.
- ❌ `astype(int)` как округление → ✅ `np.round(a).astype(int)`.
- ❌ `a == 0.3` → ✅ `np.isclose(a, 0.3)`.
- ❌ Вычитать беззнаковые → ✅ сначала перевести в знаковый тип.

## Итоги

- Тип задаёт диапазон и точность.
- Целые переполняются молча, дробные теряют младшие цифры.
- `astype` отбрасывает дробь и не проверяет границы.
- Без особых причин берут `int64` и `float64`.

**Дальше:** типы выбраны, пора описывать данные статистически и создавать случайные: [модуль 07](../07-random-and-statistics/overview.ru.md).

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)
- [Дата и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)

## Источники

- [Data types](https://numpy.org/doc/stable/user/basics.types.html)
- [numpy.ndarray.astype](https://numpy.org/doc/stable/reference/generated/numpy.ndarray.astype.html)
- [numpy.isclose](https://numpy.org/doc/stable/reference/generated/numpy.isclose.html)
