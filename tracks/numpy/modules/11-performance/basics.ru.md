---
title: "11 · Производительность: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Производительность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [функции по элементам](../03-ufuncs-and-aggregation/overview.ru.md), [устройство массива](../10-memory-model/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Отчёт по миллиону продаж считается минуту, хотя «всё на NumPy». Причина обычно одна: массив есть, а обходят его по одному числу. После модуля читатель умеет:

- измерить время фрагмента;
- заменить цикл операцией над массивом;
- понять, когда ускорять не нужно.

## Модель: одна поездка вместо миллиона

Каждое обращение из Python к NumPy — поездка на склад. Дорога занимает одинаково и за одной коробкой, и за полным грузовиком. Цикл `for i in range(n)` с `count[i]` — миллион поездок за одной коробкой. Запись `count * price` — одна поездка, а внутри склада работает быстрый скомпилированный цикл.

```mermaid
flowchart LR
  subgraph A["цикл Python"]
    direction LR
    P1["i = 0"] --> N1["NumPy"] --> P2["i = 1"] --> N2["NumPy"] --> P3["…"]
  end
  subgraph B["операция над массивом"]
    direction LR
    Q["один вызов"] --> C["цикл внутри NumPy<br/>1 000 000 чисел"]
  end
```

Замену поэлементного цикла операцией над всем массивом называют **векторизацией** (vectorization).

## Сначала измерить

```python
from timeit import repeat

import numpy as np

rng = np.random.default_rng(1)
count = rng.integers(1, 5, size=1_000_000)
price = rng.random(1_000_000) * 100

def loop():
    total = 0.0
    for i in range(len(count)):
        total += count[i] * price[i]
    return total

def array():
    return (count * price).sum()

def best(function, runs):
    return min(repeat(function, number=1, repeat=runs)) * 1000

print(f"loop  {best(loop, 3):6.0f} ms")
print(f"array {best(array, 20):6.1f} ms")
print(np.isclose(loop(), array()))
```

```text
loop     374 ms
array    3.8 ms
True
```

- `repeat` запускает функцию несколько раз. Берут наименьшее время: остальные замеры испорчены другими программами.
- Разница — около ста раз. Точные числа на другом компьютере будут другими, порядок сохранится.
- Последняя строка проверяет, что быстрый вариант считает то же самое. Порядок сложения отличается, поэтому нужен `isclose`.

В Jupyter то же делает команда `%timeit array()`.

## Цикл с условием

Условие внутри цикла тоже выражается массивом — через `np.where` или маску.

```python
import numpy as np

count = np.array([3, 12, 7, 25])
price = np.array([250.0, 90.0, 400.0, 10.0])

slow = []
for c, p in zip(count, price):
    slow.append(c * p * 0.9 if c >= 10 else c * p)

discount = np.where(count >= 10, 0.9, 1.0)
print(np.array(slow), count * price * discount)
```

```text
[ 750.  972. 2800.  225.] [ 750.  972. 2800.  225.]
```

Полезный приём: сначала посчитать ряд множителей, потом применить его. Формула остаётся читаемой, а условий может быть несколько (`np.select`).

## Маленькие массивы

```python
from timeit import timeit

import numpy as np

numbers = [1.0, 2.0, 3.0]
array = np.array(numbers)
as_list = timeit(lambda: sum(numbers), number=100_000)
as_array = timeit(lambda: array.sum(), number=100_000)
print("for 3 numbers the list is faster:", as_list < as_array)
```

```text
for 3 numbers the list is faster: True
```

Для трёх чисел дорога на склад дороже самой работы. NumPy выигрывает примерно от сотен элементов. Функция, которую вызывают миллион раз с парой чисел, быстрее на обычном Python.

## Когда использовать

**Подходит:** одинаковые действия над большими наборами чисел, расчёт, который повторяют часто.

**Не подходит, лучше взять другое:**

- время уходит на сеть, диск или базу → ускорять нужно их;
- каждый шаг зависит от предыдущего → Numba ([экспертная теория](expert.ru.md));
- группировки и соединения таблиц → [pandas, Polars](../../../pandas/modules/10-performance-and-memory/overview.ru.md).

| Способ | Ускорение | Цена |
|---|---|---|
| операция над массивом | десятки и сотни раз | почти никакой |
| Numba | как у C | зависимость, время компиляции |
| Cython, C | как у C | отдельная сборка |
| GPU | зависит от задачи | оборудование, копирование данных |

## Попробуйте сами

<details>
<summary>Замените в `loop` массивы списками (`count.tolist()`). Станет быстрее или медленнее?</summary>


Быстрее в несколько раз: `count[i]` у массива создаёт новый объект NumPy, а список отдаёт готовый объект Python. Операция над массивом всё равно намного быстрее.


</details>

<details>
<summary>Замените `(count * price).sum()` на `count @ price`. Что изменится?</summary>


Ответ тот же, временный массив не создаётся, время немного меньше.


</details>

<details>
<summary>Что будет, если вместо `array.sum()` вызвать встроенную `sum(array)`?</summary>


Ответ верный, но это снова цикл Python — в десятки раз медленнее.


</details>

## Ошибки новичка

- ❌ Ускорять наугад → ✅ сначала измерить.
- ❌ `for` по элементам массива → ✅ операция над массивом.
- ❌ `np.append` в цикле → ✅ список и один `np.array` в конце или `np.empty` нужного размера.
- ❌ `np.vectorize` ради скорости → ✅ это тот же цикл Python, только удобнее записанный.

## Итоги

- Медленно не сложение, а переход между Python и NumPy.
- Условия и суммы выражаются операциями над массивом.
- Замер делают несколько раз и сверяют ответ.

**Дальше:** как передать массив в другие библиотеки без потерь времени — [модуль 12](../12-interop/overview.ru.md).

## Связанные материалы

- [03 · Функции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Производительность pandas](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [timeit](https://docs.python.org/3/library/timeit.html)
- [What is NumPy? Why is NumPy fast?](https://numpy.org/doc/stable/user/whatisnumpy.html)
- [numpy.vectorize](https://numpy.org/doc/stable/reference/generated/numpy.vectorize.html)
