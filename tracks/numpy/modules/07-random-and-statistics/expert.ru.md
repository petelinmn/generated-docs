---
title: "07 · Случайные числа и статистика: экспертная теория"
lang: ru
track: numpy
kind: module
doc: expert
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Случайные числа и статистика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Устройство генератора и независимые потоки

`Generator` состоит из двух частей. **BitGenerator** (по умолчанию PCG64) выдаёт случайные биты, а `Generator` превращает их в распределения. Зерно сначала проходит через `SeedSequence`, которая перемешивает даже похожие числа 1, 2, 3.

```python
import numpy as np

root = np.random.default_rng(seed=7)
first, second = root.spawn(2)                       # independent generators for workers
print(first.integers(0, 100, 4), second.integers(0, 100, 4))

seeds = np.random.SeedSequence(7).spawn(2)
print(np.random.default_rng(seeds[0]).integers(0, 100, 4))
print(type(root.bit_generator).__name__)
state = root.bit_generator.state
a = root.random()
root.bit_generator.state = state
print(a == root.random())
```

```text
[30 79 20  5] [68 48 39  5]
[30 79 20  5]
PCG64
True
```

- `spawn` создаёт независимые генераторы для процессов и потоков. Брать `seed + i` менее надёжно.
- `SeedSequence(7).spawn(2)` даёт те же потоки, что `default_rng(7).spawn(2)`: результат не зависит от порядка работы процессов.
- Состояние можно сохранить и восстановить.
- Один генератор, общий для потоков, не даёт повторяемости: порядок вызовов случаен.

Последовательность для одного `seed` может измениться между версиями NumPy: гарантии побитового повторения у `Generator` нет (политика NEP 19). Если важны сами числа, сохраняют данные, а не зерно.

## Справочник

| Группа | Методы `Generator` |
|---|---|
| основные | `random`, `integers`, `choice`, `bytes` |
| перестановки | `shuffle` (на месте), `permutation` (копия), `permuted` (каждую строку отдельно) |
| непрерывные | `uniform`, `normal`, `standard_normal`, `exponential`, `gamma`, `beta`, `lognormal`, `chisquare`, `standard_t`, `pareto`, `weibull`, `triangular` |
| дискретные | `poisson`, `binomial`, `geometric`, `negative_binomial`, `hypergeometric`, `zipf` |
| многомерные | `multivariate_normal`, `multinomial`, `dirichlet`, `multivariate_hypergeometric` |

| Группа | Функции |
|---|---|
| сортировка | `sort`, `argsort`, `lexsort`, `partition`, `argpartition` |
| поиск | `searchsorted`, `argmax`, `isin`, `intersect1d`, `union1d`, `setdiff1d` |
| порядок и разброс | `median`, `quantile`, `percentile`, `ptp`, `var`, `std` |
| связь | `corrcoef`, `cov`, `polyfit` |
| подсчёт | `unique`, `unique_counts`, `bincount`, `histogram`, `histogram2d`, `digitize` |

## Лучшие k без полной сортировки

```python
import numpy as np

rng = np.random.default_rng(seed=2)
sold = rng.integers(0, 1_000_000, size=100_000)
top = np.argpartition(sold, -3)[-3:]                # three largest, in any order
top = top[np.argsort(sold[top])[::-1]]
print(sold[top])
print(np.array_equal(np.sort(sold)[::-1][:3], sold[top]))
```

```text
[999976 999960 999958]
True
```

`argpartition` за линейное время ставит на место k-й элемент: больше него — справа, меньше — слева, внутри частей порядка нет. Отсортировать остаётся только k значений.

## Квантиль: тринадцать определений

```python
import numpy as np

a = np.array([1, 2, 3, 4])
for method in ("linear", "lower", "higher", "median_unbiased"):
    print(f"{method:16}", np.quantile(a, 0.4, method=method).round(3))
print(np.quantile([10, 20, 30], 0.5, weights=[1, 1, 5], method="inverted_cdf"))
```

```text
linear           2.2
lower            2
higher           3
median_unbiased  2.067
30
```

Когда нужная точка попадает между значениями, её считают по-разному: параметр `method` выбирает один из 13 способов. По умолчанию — линейная интерполяция. В SQL и других программах определение может отличаться, и отчёты разойдутся. Веса поддерживает только `method="inverted_cdf"`.

## Подвох: новый генератор на каждый вызов и старый API

```python
import numpy as np

def noise(n):
    return np.random.default_rng(0).normal(size=n)     # a new generator on every call

print(np.array_equal(noise(3), noise(3)))

np.random.seed(0)                                      # the old global state
before = np.random.rand()
np.random.seed(0)
print(before == np.random.rand(), before == np.random.default_rng(0).random())
```

```text
True
True False
```

- Функция с зашитым `seed` возвращает один и тот же «шум».
- Старый API (`np.random.seed`, `rand`, `randn`) использует общее состояние: чужая библиотека может его сдвинуть. Он сохранён ради совместимости и даёт другие числа.

## Подвох: сортировка

```python
import numpy as np

a = np.array([2, 1, 2, 1])
print(np.argsort(a, kind="stable"))
words = np.array(["b", "a", "C"])
print(np.sort(words), np.argsort(-np.array([1, 2], dtype=np.uint8)))

rng = np.random.default_rng(0)
table = np.arange(6).reshape(3, 2)
rng.shuffle(table)                                  # rows move as a whole
print(table.tolist())
print(rng.permuted(np.arange(6).reshape(2, 3), axis=1).tolist())
```

```text
[1 3 0 2]
['C' 'a' 'b'] [1 0]
[[4, 5], [0, 1], [2, 3]]
[[2, 1, 0], [5, 3, 4]]
```

- Порядок равных элементов гарантирует только `kind="stable"`.
- Строки сортируются по кодам символов: заглавные раньше строчных.
- Минус для убывания ломается на беззнаковых: −1 превращается в 255.
- `shuffle` и `permutation` переставляют строки целиком, `permuted` — внутри строк.

## Вопросы с собеседований

<details>
<summary>Зачем нужен `seed`?</summary>


Чтобы повторить результат: тесты, отладка, исследования. Он не делает числа менее случайными статистически.


</details>

<details>
<summary>Почему `default_rng` лучше `np.random.seed`?</summary>


Генератор — отдельный объект без общего состояния, алгоритм быстрее и лучше, его можно передать аргументом и размножить через `spawn`.


</details>

<details>
<summary>Подходит ли `numpy.random` для токенов?</summary>


Нет: состояние восстанавливается по выводу. Нужен `secrets`.


</details>

<details>
<summary>Как дать каждому процессу свои случайные числа?</summary>


`rng.spawn(n)` или `SeedSequence(seed).spawn(n)`.


</details>

<details>
<summary>Как взять 10 лучших из миллиона?</summary>


`argpartition(a, -10)[-10:]`, затем отсортировать десять значений. Это O(n) вместо O(n log n).


</details>

<details>
<summary>Чем медиана лучше среднего и чем хуже?</summary>


Она устойчива к выбросам, но не складывается: медиану целого нельзя получить из медиан частей.


</details>

<details>
<summary>Что такое бутстреп?</summary>


Оценка неопределённости статистики по многим выборкам с возвращением из исходных данных.


</details>

<details>
<summary>Как посчитать количество каждого значения?</summary>


`np.unique(a, return_counts=True)`; для небольших неотрицательных целых быстрее `np.bincount`.


</details>

<details>
<summary>Как перемешать признаки и ответы согласованно?</summary>


Одна перестановка на оба массива: `order = rng.permutation(n)`, затем `X[order], y[order]`.


</details>

<details>
<summary>Повторятся ли числа с тем же `seed` на другой версии NumPy?</summary>


Обычно да, но это не гарантируется для `Generator`.


</details>

## Чек-лист code review

- Генератор передаётся аргументом, глобального `np.random.*` нет.
- Зерно есть в тестах и записано в результатах исследований.
- Параллельные задачи получают генераторы через `spawn`.
- Для секретов используется `secrets`.
- Связанные массивы переставлены одним порядком.
- Средние сопровождаются медианой или квантилями там, где возможны выбросы.

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)
- [Сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)

## Источники

- [Parallel random number generation](https://numpy.org/doc/stable/reference/random/parallel.html)
- [Compatibility policy](https://numpy.org/doc/stable/reference/random/compatibility.html)
- [numpy.argpartition](https://numpy.org/doc/stable/reference/generated/numpy.argpartition.html)
- [numpy.quantile](https://numpy.org/doc/stable/reference/generated/numpy.quantile.html)
