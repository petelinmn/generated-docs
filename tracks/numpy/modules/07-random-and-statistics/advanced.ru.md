---
title: "07 · Случайные числа и статистика: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Случайные числа и статистика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Моделирование: сколько держать на складе

Спрос за день — число независимых покупок, его описывает **распределение Пуассона** с одним параметром: средним.

```python
import numpy as np

rng = np.random.default_rng(seed=42)
days, runs = 7, 20_000
demand = rng.poisson(lam=5, size=(runs, days)).sum(axis=1)

for stock in (35, 40, 45, 50):
    short = (demand > stock).mean()
    left = np.maximum(stock - demand, 0).mean()
    print(f"stock {stock}: runs out in {short:.1%} of weeks, left on average {left:.1f}")
```

```text
stock 35: runs out in 45.4% of weeks, left on average 2.3
stock 40: runs out in 17.6% of weeks, left on average 5.7
stock 45: runs out in 4.2% of weeks, left on average 10.1
stock 50: runs out in 0.7% of weeks, left on average 15.0
```

Ось прогонов и ось дней создаются сразу, цикла нет. Таблица показывает цену решения: больший запас реже заканчивается, но чаще лежит. Такой приём называется **методом Монте-Карло**. Его точность растёт как корень из числа прогонов: вдесятеро точнее — в сто раз дольше.

## Насколько верна медиана: бутстреп

По 200 чекам посчитана медиана. Насколько она изменилась бы на других двухстах? **Бутстреп** берёт много выборок с возвращением из имеющихся данных и смотрит на разброс результата:

```python
import numpy as np

rng = np.random.default_rng(seed=5)
receipts = rng.lognormal(mean=6, sigma=0.6, size=200)

samples = rng.choice(receipts, size=(5000, receipts.size), replace=True)
medians = np.median(samples, axis=1)
low, high = np.quantile(medians, [0.025, 0.975])
print(f"median {np.median(receipts):.0f}, 95% interval {low:.0f} .. {high:.0f}")
```

```text
median 379, 95% interval 332 .. 411
```

Интервал показывает неопределённость оценки. Массив выборок имеет размер 5000 × 200; для больших данных его считают частями.

## Гистограмма, уникальные, подсчёт по группам

```python
import numpy as np

receipts = np.array([120, 130, 90, 110, 100, 480, 310, 250])
counts, edges = np.histogram(receipts, bins=[0, 100, 200, 300, 500])
print(counts, edges)
print(np.digitize(receipts, [100, 200, 300]))

products = np.array(["tea", "cup", "tea", "pot", "tea", "cup"])
names, index, number = np.unique(products, return_inverse=True, return_counts=True)
print(names, number, index)
revenue = np.array([250, 90, 250, 400, 250, 90])
print(np.bincount(index, weights=revenue))
```

```text
[1 4 1 2] [  0 100 200 300 500]
[1 1 0 1 1 3 3 2]
['cup' 'pot' 'tea'] [2 1 3] [2 0 2 1 2 0]
[180. 400. 750.]
```

- `histogram` считает попадания в интервалы: левая граница входит, правая — нет, кроме последнего.
- `digitize` возвращает номер интервала для каждого значения.
- `unique(return_inverse=True)` заменяет названия номерами групп, `bincount(weights=…)` складывает выручку по ним. Это `groupby` для одного ключа без pandas.

## Связь двух величин

```python
import numpy as np

discount = np.array([0, 5, 10, 15, 20])
sold = np.array([10, 12, 17, 18, 25])
print(np.corrcoef(discount, sold).round(3))
slope, intercept = np.polyfit(discount, sold, deg=1)
print(f"each 1% of discount adds {slope:.2f} sales")
```

```text
[[1.    0.972]
 [0.972 1.   ]]
each 1% of discount adds 0.72 sales
```

`corrcoef` возвращает матрицу: на диагонали единицы, вне её — корреляция. `polyfit` подбирает прямую. Корреляция не доказывает причину и замечает только линейную связь.

## Сортировка по нескольким ключам и поиск

```python
import numpy as np

category = np.array([2, 1, 2, 1])
sold = np.array([7, 30, 12, 30])
print(np.lexsort((-sold, category)))                # by category, then by sold descending
print(np.sort(np.array([3.0, np.nan, 1.0])))
print(np.searchsorted([100, 200, 300], [50, 200, 999], side="right"))
```

```text
[1 3 2 0]
[ 1.  3. nan]
[0 2 3]
```

- В `lexsort` главный ключ стоит **последним**.
- `nan` при сортировке уходит в конец.
- `searchsorted` находит место в упорядоченном массиве двоичным поиском.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| генератор с тем же `seed` в каждом процессе | одинаковые «случайные» данные | `spawn`, см. [экспертную часть](expert.ru.md) |
| `choice` без `replace=False` для призов | повторы | `replace=False` |
| десяток прогонов | случайный ответ | тысячи и оценка разброса |
| выводы по корреляции на пяти точках | совпадение | больше данных, `scipy.stats` |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)
- [Сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)

## Источники

- [numpy.quantile](https://numpy.org/doc/stable/reference/generated/numpy.quantile.html)
- [numpy.unique](https://numpy.org/doc/stable/reference/generated/numpy.unique.html)
- [numpy.histogram](https://numpy.org/doc/stable/reference/generated/numpy.histogram.html)
- [Generator.choice](https://numpy.org/doc/stable/reference/random/generated/numpy.random.Generator.choice.html)
