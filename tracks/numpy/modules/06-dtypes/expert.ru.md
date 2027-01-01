---
title: "06 · Типы данных: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 06-dtypes
part: 2
tags: [numpy, dtype, overflow, floating-point, datetime64]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 06 · Типы данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Справочник типов

| Группа | Типы | Код |
|---|---|---|
| логический | `bool` | `?` |
| целые со знаком | `int8`, `int16`, `int32`, `int64` | `i1`…`i8` |
| без знака | `uint8`, `uint16`, `uint32`, `uint64` | `u1`…`u8` |
| дробные | `float16`, `float32`, `float64`, `longdouble` | `f2`…`f8` |
| комплексные | `complex64`, `complex128` | `c8`, `c16` |
| время | `datetime64[unit]`, `timedelta64[unit]` | `M8`, `m8` |
| текст и байты | `str_` (`U`), `bytes_` (`S`), `StringDType` | `U10`, `S10`, `T` |
| прочее | `object_`, структурированный, `void` | `O`, `V` |

```python
import numpy as np

print(np.dtype("int32") == np.int32, np.dtype("i4") == np.int32, np.dtype(float), np.dtype(int))
print(np.issubdtype(np.int16, np.integer), np.issubdtype(np.float32, np.number))
print(np.array([1, 2]).dtype.kind, np.array([1.0]).dtype.char, np.dtype("M8[s]"))
```

```text
True True float64 int64
True True
i d datetime64[s]
```

`int` Python означает `int64` на 64-битных системах. До NumPy 2 в Windows это был `int32` — частый источник расхождений между машинами. Размер `longdouble` зависит от платформы.

| Функция | Ответ |
|---|---|
| `iinfo`, `finfo` | границы и точность |
| `result_type`, `promote_types` | тип результата |
| `can_cast(from, to, casting)` | разрешено ли приведение |
| `min_scalar_type(x)` | наименьший тип для значения |
| `issubdtype(t, np.integer)` | принадлежность к группе |

Режимы `casting`: `no`, `equiv`, `safe`, `same_kind`, `unsafe`. `astype` по умолчанию использует `unsafe`, ufunc — `same_kind`.

## Структурированные типы

```python
import numpy as np

fields = [("id", np.int32), ("price", np.float64), ("name", "U10")]
order = np.dtype(fields)
orders = np.array([(1, 250.0, "tea"), (2, 90.0, "cup")], dtype=order)
print(orders["price"].mean(), orders[1])
print(orders[orders["price"] > 100]["name"])
print(order.itemsize, np.dtype(fields, align=True).itemsize, order.fields["price"])
```

```text
170.0 (2, 90.0, 'cup')
['tea']
52 56 (dtype('float64'), 4)
```

Элемент массива — запись с именованными полями. Без выравнивания запись занимает 52 байта, с `align=True` — 56: поля сдвигаются, как в структуре C. Такие типы нужны для двоичных форматов и обмена с C. Для анализа таблиц удобнее pandas: там столбцы хранятся раздельно, и расчёт по одному столбцу не читает остальные.

## Порядок байтов и `view`

```python
import numpy as np

raw = bytes([0, 0, 1, 44, 0, 0, 0, 7])
print(np.frombuffer(raw, dtype=">i4"), np.frombuffer(raw, dtype="<i4"))
native = np.frombuffer(raw, dtype=">i4").astype(np.int32)
print(native, native.dtype)
print(np.array([1, 256], dtype=np.int16).view(np.uint8))
```

```text
[300   7] [738263040 117440512]
[300   7] int32
[1 0 0 1]
```

- `>i4` — старший байт первым (big-endian), так передают данные сетевые протоколы. Неверно указанный порядок даёт другие числа, а не ошибку.
- `astype` к обычному типу переставляет байты.
- `view(dtype)` читает те же байты как другой тип, ничего не преобразуя.

## Подвохи

```python
import numpy as np

print(np.abs(np.array([-128], dtype=np.int8)))
print(np.array([5, 3], dtype=np.uint32) - np.array([7, 1], dtype=np.uint32))
print(2 ** np.array([62, 63, 64]))
big = np.array([2**53, 2**53 + 1])
print(big, big.astype(np.float64).astype(np.int64))
print((np.array([2**63], dtype=np.uint64) + np.array([1])).dtype)
print(np.float16(2049), np.array([1e-8], dtype=np.float16))
```

```text
[-128]
[4294967294          2]
[ 4611686018427387904 -9223372036854775808                    0]
[9007199254740992 9007199254740993] [9007199254740992 9007199254740992]
float64
2.048e+03 [0.]
```

- У `int8` нет +128, поэтому модуль −128 остался отрицательным.
- Разность беззнаковых ушла за ноль и стала огромной.
- `2 ** 63` не помещается в `int64`, а `2 ** 64` превратилось в ноль.
- `float64` различает не все целые больше 2⁵³: номера заказов нельзя проводить через дробный тип.
- `float16` различает целые только до 2048.

## Вопросы с собеседований

<details>
<summary>Что произойдёт при переполнении `int32`?</summary>


В массиве — заворачивание без предупреждения. Для скаляров NumPy появится `RuntimeWarning`.


</details>

<details>
<summary>Почему `0.1 + 0.2 != 0.3`?</summary>


Эти дроби не представимы в двоичной системе точно, складываются приближения.


</details>

<details>
<summary>Чем NEP 50 изменил приведение типов?</summary>


Раньше учитывалось значение скаляра: `np.float32(3) + 3.` давало `float64`, а `uint8([1]) + 300` расширялось до `uint16`. Теперь важны только типы: число Python слабое и принимает тип массива, непомещающееся целое вызывает `OverflowError`.


</details>

<details>
<summary>`astype` и `view`: в чём разница?</summary>


`astype` переводит значения и создаёт копию. `view` иначе толкует те же байты.


</details>

<details>
<summary>Как хранить деньги?</summary>


Целыми копейками в `int64` или в `Decimal` вне массива. `float64` накапливает ошибку и требует округления на каждом шаге.


</details>

<details>
<summary>Когда `float32` достаточно?</summary>


Когда хватает 6–7 цифр: изображения, веса нейросетей. Длинные суммы копят в `float64`.


</details>

<details>
<summary>Что такое `NaT`?</summary>


Отсутствующая дата в `datetime64`; как и `nan`, не равна себе.


</details>

<details>
<summary>Чем опасен тип `U10`?</summary>


Фиксированной длиной: лишние символы отбрасываются молча; каждый символ занимает 4 байта.


</details>

<details>
<summary>Какой тип у суммы `uint8`-массива?</summary>


`uint64`: для целых уже машинного слова накопитель расширяется. Поэлементное сложение остаётся `uint8`.


</details>

<details>
<summary>Почему в Windows и Linux результаты могли отличаться?</summary>


До NumPy 2 целым по умолчанию в Windows был `int32`. С NumPy 2 — `int64` на всех 64-битных системах.


</details>

## Чек-лист code review

- Тип входных данных задан явно, а не угадан.
- Малые целые расширяются до арифметики.
- Вычитание беззнаковых исключено.
- Идентификаторы не проходят через `float64`.
- Дробные сравниваются с осмысленными `rtol` и `atol`.
- Для двоичных данных указан порядок байтов.

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
- [Временные ряды в pandas](../../../pandas/modules/08-time-series/overview.ru.md)
- [Дата и время в Python](../../../python/modules/11b-dates-and-time/overview.ru.md)

## Источники

- [Data type objects](https://numpy.org/doc/stable/reference/arrays.dtypes.html)
- [NEP 50: promotion rules](https://numpy.org/neps/nep-0050-scalar-promotion.html)
- [Structured arrays](https://numpy.org/doc/stable/user/basics.rec.html)
- [Byte-swapping](https://numpy.org/doc/stable/user/byteswapping.html)
