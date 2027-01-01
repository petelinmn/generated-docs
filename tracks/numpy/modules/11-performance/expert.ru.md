---
title: "11 · Производительность: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 11-performance
part: 3
tags: [numpy, performance, vectorization, profiling, numba]
versions: "NumPy 2.6; Numba 0.68 (NumPy 2.5); Python 3.13"
status: draft
updated: 2027-01-01
---

# 11 · Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1,5 ч

## Где уходит время

```python
import cProfile
import pstats

import numpy as np

def load():
    return np.random.default_rng(1).random(2_000_000)

def slow_part(values):
    return sum(v for v in values if v > 0.5)

def report():
    return slow_part(load())

profile = cProfile.Profile()
profile.runcall(report)
stats = pstats.Stats(profile).get_stats_profile().func_profiles
share = stats["slow_part"].cumtime / stats["report"].cumtime
print("share of slow_part is above 80%:", share > 0.8)
```

```text
share of slow_part is above 80%: True
```

`cProfile` показывает функции, `line_profiler` — строки, `tracemalloc` и `memray` — память, `py-spy` подключается к работающему процессу. Порядок работы: профиль → одно изменение → замер → сверка ответа.

Из чего складывается время операции NumPy: постоянная часть вызова (сотни наносекунд), проход по памяти, само вычисление. Для простых операций над большими массивами предел — скорость памяти, поэтому второе ядро помогает мало, а сокращение числа проходов — заметно.

## Numba: скомпилированный цикл

В экспоненциальном сглаживании каждый шаг использует предыдущий результат, операцией над массивом его не выразить.

```python
from time import perf_counter

import numpy as np
from numba import njit

def smooth(values, weight):
    result = np.empty_like(values)
    result[0] = values[0]
    for i in range(1, len(values)):                # each step needs the previous result
        result[i] = weight * values[i] + (1 - weight) * result[i - 1]
    return result

fast = njit(smooth)
values = np.random.default_rng(1).random(1_000_000)
times = {}
for name, function in [("python", smooth), ("first call", fast), ("second call", fast)]:
    start = perf_counter()
    result = function(values, 0.1)
    times[name] = perf_counter() - start
print("faster at least 20 times:", times["python"] > 20 * times["second call"])
print("the first call includes compilation:", times["first call"] > 5 * times["second call"])
print(np.allclose(smooth(values[:1000], 0.1), fast(values[:1000], 0.1)))
```

```text
faster at least 20 times: True
the first call includes compilation: True
True
```

`njit` переводит функцию Python в машинный код при первом вызове — под типы аргументов. Дальше работает скомпилированная версия; `cache=True` сохраняет её на диск. Поддерживаются числа, массивы и часть функций NumPy, но не pandas и не произвольные объекты. Версия Numba отстаёт от NumPy: 0.68 работает с NumPy не новее 2.5, поэтому пример выполнен в отдельном окружении.

```python
import numpy as np
from numba import njit, prange

@njit(parallel=True)
def row_norms(table):
    result = np.empty(len(table))
    for i in prange(len(table)):                   # rows are independent
        total = 0.0
        for value in table[i]:
            total += value * value
        result[i] = np.sqrt(total)
    return result

table = np.random.default_rng(1).random((1000, 50))
print(np.allclose(row_norms(table), np.linalg.norm(table, axis=1)))
```

```text
True
```

`prange` раздаёт независимые шаги потокам. Если шаги зависят друг от друга, результат будет неверным без предупреждения.

| Средство | Когда |
|---|---|
| `numexpr` | длинные формулы над большими массивами |
| Numba | циклы с зависимостями, много условий |
| Cython, pybind11, Rust (PyO3) | библиотека для других, свои структуры данных |
| `scipy.signal`, `scipy.ndimage` | готовые фильтры: сглаживание уже есть в `lfilter` |
| CuPy, JAX, PyTorch | GPU, автоматические производные |

## Потоки

```python
from concurrent.futures import ThreadPoolExecutor

import numpy as np

data = np.random.default_rng(1).random(4_000_000)
parts = np.array_split(data, 4)
with ThreadPoolExecutor(4) as pool:
    total = sum(pool.map(lambda part: np.sqrt(part).sum(), parts))
print(np.isclose(total, np.sqrt(data).sum()))
```

```text
True
```

Во время долгих операций NumPy отпускает GIL, поэтому потоки действительно работают параллельно и не копируют данные. Выигрыш есть там, где считает процессор (`sqrt`, `exp`, генератор случайных чисел), и мал там, где упирается память. Матричные произведения уже [многопоточны](../08-linear-algebra/overview.ru.md): потоки поверх них только мешают.

## Подвохи

```python
from timeit import repeat

import numpy as np

x = np.random.default_rng(1).random(1_000_000)
def best(function):
    return min(repeat(function, number=1, repeat=7))

print("x**3 is slower than x*x*x:", best(lambda: x**3) > best(lambda: x * x * x))
vectorized = np.vectorize(lambda v: v * 2)
print("vectorize is slower at least 20 times:", best(lambda: vectorized(x)) > 20 * best(lambda: x * 2))
print("builtin sum is slower at least 20 times:", best(lambda: sum(x)) > 20 * best(lambda: x.sum()))

counts = np.zeros(3, dtype=np.int64)
counts[[0, 0, 2]] += 1                             # a repeated index is counted once
print(counts, np.bincount([0, 0, 2], minlength=3))
```

```text
x**3 is slower than x*x*x: True
vectorize is slower at least 20 times: True
builtin sum is slower at least 20 times: True
[1 0 1] [2 0 1]
```

- Степень 2 NumPy сводит к умножению, степень 3 — уже общий `pow`.
- `np.vectorize` вызывает функцию Python для каждого элемента.
- Повторяющийся индекс в `+=` срабатывает один раз.

## Примеры code review

### Выручка по товарам

```python
import numpy as np

def revenue_by_product(product, count, price):
    result = np.array([])
    for p in np.unique(product):
        total = 0
        for i in range(len(product)):
            if product[i] == p:
                total = total + count[i] * price[i]
        result = np.append(result, total)
    return result

product = np.array([10, 20, 10, 30])
print(revenue_by_product(product, np.array([1, 2, 3, 4]), np.array([5.0, 6.0, 7.0, 8.0])))
```

```text
[26. 12. 32.]
```

Замечания ревьюера:

- **Важно.** Для каждого товара заново обходятся все продажи: при 1000 товаров и миллионе строк это миллиард шагов Python.
- **Важно.** `np.append` копирует массив на каждом шаге.
- **Средне.** Возвращаются суммы без номеров товаров: вызывающий должен догадаться о порядке.

```python
import numpy as np

def revenue_by_product(product, count, price):
    """Return the product ids and the revenue of each."""
    ids, position = np.unique(product, return_inverse=True)
    return ids, np.bincount(position, weights=count * price)

product = np.array([10, 20, 10, 30])
print(revenue_by_product(product, np.array([1, 2, 3, 4]), np.array([5.0, 6.0, 7.0, 8.0])))
```

```text
(array([10, 20, 30]), array([26., 12., 32.]))
```

`return_inverse` превращает номера в позиции 0…k−1, а `bincount` складывает за один проход.

### Нормализация таблицы

```python
import numpy as np

def normalize(table):
    for j in range(table.shape[1]):
        table[:, j] -= table[:, j].mean()
        table[:, j] /= table[:, j].std()
    return table

sales = np.array([[1.0, 5.0], [3.0, 5.0]])
with np.errstate(invalid="ignore"):
    print(normalize(sales).tolist())
print(sales.tolist())
```

```text
[[-1.0, nan], [1.0, nan]]
[[-1.0, nan], [1.0, nan]]
```

Замечания ревьюера:

- **Критично.** Функция меняет таблицу вызывающего кода: вторая строка вывода — уже не исходные продажи.
- **Критично.** Постоянный столбец делится на ноль и превращается в `nan`.
- **Важно.** Для целого массива `-=` с дробным средним даст `UFuncTypeError`.
- **Мелочь.** Цикл по столбцам не нужен: есть `axis=0`.

```python
import numpy as np

def normalize(table):
    """Return a new table: zero mean and unit deviation in each column."""
    table = np.asarray(table, dtype=np.float64)
    centered = table - table.mean(axis=0)
    spread = table.std(axis=0)
    spread[spread == 0] = 1.0                      # a constant column becomes zeros
    return centered / spread

sales = np.array([[1, 5], [3, 5]])
print(normalize(sales).tolist(), sales.tolist())
```

```text
[[-1.0, 0.0], [1.0, 0.0]] [[1, 5], [3, 5]]
```

## Вопросы с собеседований

<details>
<summary>Почему операции NumPy быстрее цикла Python?</summary>


Один вызов на весь массив, скомпилированный цикл, числа лежат подряд, используются векторные инструкции процессора.


</details>

<details>
<summary>Почему цикл по массиву медленнее цикла по списку?</summary>


Каждое обращение `a[i]` создаёт объект-скаляр NumPy.


</details>

<details>
<summary>Ускоряет ли `np.vectorize`?</summary>


Нет, это удобная обёртка над циклом Python.


</details>

<details>
<summary>Как уменьшить память при вычислении длинной формулы?</summary>


Операции на месте, `out=`, обработка блоками, `numexpr`, узкий тип.


</details>

<details>
<summary>Когда NumPy медленнее чистого Python?</summary>


На очень маленьких массивах: постоянные расходы вызова больше самой работы.


</details>

<details>
<summary>Что делать с циклом, где шаг зависит от предыдущего?</summary>


Проверить, нет ли готовой накопительной функции (`cumsum`, `lfilter`), иначе Numba или Cython.


</details>

<details>
<summary>Помогут ли потоки ускорить NumPy?</summary>


Да, для вычислительно тяжёлых ufunc: GIL отпущен. Для простых операций предел — память.


</details>

<details>
<summary>Как сгруппировать и просуммировать без pandas?</summary>


`np.unique(..., return_inverse=True)` и `np.bincount(..., weights=...)`.


</details>

<details>
<summary>Почему первый вызов функции Numba медленный?</summary>


В него входит компиляция. В замерах первый вызов отбрасывают.


</details>

<details>
<summary>Почему обработка частями бывает быстрее целого?</summary>


Промежуточный блок помещается в кэш, нет выделения гигантской памяти.


</details>

## Чек-лист code review

- Есть замер или профиль, подтверждающий, что место горячее.
- Нет циклов по элементам, `np.append` в цикле и `np.vectorize` в горячем коде.
- Размер промежуточных массивов прикинут для рабочих данных.
- Оптимизация проверена тестом на совпадение с простым вариантом.
- Функции с операциями на месте не портят аргументы.
- `prange` стоит только у независимых шагов.
- Сложный приём объяснён комментарием.

## Связанные материалы

- [03 · Функции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [10 · Устройство массива](../10-memory-model/overview.ru.md)
- [Производительность pandas](../../../pandas/modules/10-performance-and-memory/overview.ru.md)
- [Производительность Python](../../../python/modules/18-performance/overview.ru.md)

## Источники

- [Numba: A 5 minute guide](https://numba.readthedocs.io/en/stable/user/5minguide.html)
- [Numba: Automatic parallelization](https://numba.readthedocs.io/en/stable/user/parallel.html)
- [NumPy: Thread safety](https://numpy.org/doc/stable/reference/thread_safety.html)
- [The Python profilers](https://docs.python.org/3/library/profile.html)
