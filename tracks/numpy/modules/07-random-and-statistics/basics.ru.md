---
title: "07 · Случайные числа и статистика: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 07-random-and-statistics
part: 2
tags: [numpy, random, generator, sorting, quantiles]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 07 · Случайные числа и статистика: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md), [индексация](../02-indexing/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Магазин продаёт в среднем пять чайников в день. Сколько привезти на неделю? Тридцать пять — среднее, но почти в половине недель их не хватит. Ответ требует двух умений: описывать разброс чисел и создавать правдоподобные случайные данные. После модуля читатель умеет:

- получать случайные числа, которые можно повторить;
- делать выборки и перемешивать;
- сортировать и находить лучших;
- описывать данные медианой и квантилями.

## Модель: колода с номером

**Генератор случайных чисел** похож на огромную колоду карт, которую перетасовали заранее. **Seed** (зерно) — номер колоды. Взяв колоду с тем же номером, получают те же карты в том же порядке. Для зрителя они случайны, а результат можно повторить и проверить.

```mermaid
flowchart LR
  S["seed = 1"] --> G["генератор"] --> N1["0.512"] --> N2["0.95"] --> N3["…"]
  S2["seed = 1"] --> G2["другой генератор"] --> M1["0.512"] --> M2["0.95"] --> M3["…"]
```

## Случайные числа

```python
import numpy as np

rng = np.random.default_rng(seed=1)
print(rng.random(3).round(3))                     # fractions from 0 to 1
print(rng.integers(1, 7, size=5))                 # a die: 1..6
print(rng.normal(loc=100, scale=15, size=3).round(1))

again = np.random.default_rng(seed=1)
print(again.random(3).round(3))                   # the same seed, the same numbers
```

```text
[0.512 0.95  0.144]
[5 6 2 2 6]
[ 91.9 108.7 105.5]
[0.512 0.95  0.144]
```

- `random` — дроби от 0 (включительно) до 1 (не включая).
- `integers(1, 7)` — целые; правая граница не входит, как в `range`.
- `normal(loc, scale)` — **нормальное распределение**: большинство значений рядом с центром `loc`, разброс задаёт `scale`.
- Второй генератор с тем же `seed` повторил те же дроби.

Без `seed` числа каждый раз новые. Для учебных примеров, тестов и исследований `seed` указывают.

## Выборка и перемешивание

```python
import numpy as np

rng = np.random.default_rng(seed=3)
clients = np.array(["Ann", "Bob", "Cat", "Dan", "Eve"])
print(rng.choice(clients, size=3, replace=False))           # a prize for three
print(rng.choice(["tea", "cup"], size=10, p=[0.7, 0.3]))     # with probabilities
print(rng.permutation(5))                                   # a random order
```

```text
['Ann' 'Eve' 'Cat']
['tea' 'tea' 'tea' 'tea' 'tea' 'cup' 'tea' 'tea' 'tea' 'tea']
[4 0 3 2 1]
```

- `replace=False` — без возвращения: один клиент не получит два приза.
- `p` задаёт вероятности; их сумма равна 1.
- `permutation(5)` даёт номера 0…4 в случайном порядке.

## Сортировка и рейтинг

```python
import numpy as np

names = np.array(["tea", "cup", "pot", "spoon"])
sold = np.array([30, 12, 7, 45])
print(np.sort(sold), sold)
order = np.argsort(sold)[::-1]
print(names[order])
print("best two:", names[order[:2]])
```

```text
[ 7 12 30 45] [30 12  7 45]
['spoon' 'tea' 'cup' 'pot']
best two: ['spoon' 'tea']
```

`np.sort` возвращает новый упорядоченный массив, исходный не меняется. `np.argsort` возвращает не значения, а **номера** в порядке возрастания. Ими переставляют любой связанный массив: имена выстроились по продажам.

## Среднее обманывает

Пять обычных чеков и один оптовый:

```python
import numpy as np

receipts = np.array([120, 130, 90, 110, 100, 5000])
print("mean:  ", receipts.mean().round(1))
print("median:", np.median(receipts))
print("quartiles:", np.quantile(receipts, [0.25, 0.5, 0.75]))
print("std:   ", receipts.std().round(1))
```

```text
mean:   925.0
median: 115.0
quartiles: [102.5 115.  127.5]
std:    1822.4
```

- Среднее 925 не похоже ни на один чек: его утянул выброс.
- **Медиана** — середина упорядоченного ряда; одна крупная покупка её почти не сдвинула.
- **Квантиль** 0,25 — значение, ниже которого лежит четверть данных. Между квантилями 0,25 и 0,75 находится средняя половина чеков.

Вернёмся к запасу. В примере обзора создана тысяча возможных недель, `quantile(week, 0.95)` ответил, сколько нужно, чтобы хватило в 95 % из них. Число получено не из формулы, а из наблюдения за моделью.

## Когда использовать

**Подходит:** моделирование спроса и очередей, случайные разбиения для машинного обучения, тестовые данные, описание наблюдений.

**Не подходит, лучше взять другое:**

- пароли и токены → модуль `secrets`: последовательность NumPy можно предсказать;
- проверка гипотез и точные распределения → `scipy.stats`;
- одно случайное число в обычной программе → стандартный `random`.

| | `random` | `numpy.random` | `secrets` |
|---|---|---|---|
| Миллион чисел | медленно | быстро | не для этого |
| Повторяемость | `seed` | `seed` | нет, намеренно |
| Распределения | основные | десятки | нет |
| Безопасность | нет | нет | да |

## Попробуйте сами

<details>
<summary>Бросьте две кости 100 000 раз. Как часто выпадает 7, а как часто 2?</summary>


```python
import numpy as np

rng = np.random.default_rng(seed=0)
dice = rng.integers(1, 7, size=(100_000, 2)).sum(axis=1)
print((dice == 7).mean().round(2), (dice == 2).mean().round(2))
```

```text
0.17 0.03
```

По формуле 6/36 ≈ 0,17 и 1/36 ≈ 0,03. Среднее маски — доля истинных.


</details>

<details>
<summary>Уберите `seed` и запустите пример с `default_rng()` дважды. Что изменится?</summary>


Числа будут разными при каждом запуске: зерно берётся из операционной системы.


</details>

<details>
<summary>Что вернёт `np.median([1, 2, 3, 100])`?</summary>


`2.5`: при чётном количестве берётся среднее двух средних значений.


</details>

## Ошибки новичка

- ❌ `np.random.seed(0)` и `np.random.rand()` → ✅ `rng = np.random.default_rng(0)`: старый способ меняет общее состояние программы.
- ❌ Создавать генератор внутри функции с постоянным `seed` → ✅ передавать `rng` аргументом.
- ❌ `rng.integers(1, 6)` для кости → ✅ `rng.integers(1, 7)`.
- ❌ Описывать зарплаты и чеки одним средним → ✅ добавить медиану и квантили.

## Итоги

- `default_rng(seed)` — воспроизводимая случайность.
- `choice` и `permutation` делают выборки и перемешивают.
- `argsort` даёт порядок для связанных массивов.
- Медиана и квантили устойчивы к выбросам.

**Дальше:** связь нескольких величин — дело матриц: [модуль 08](../08-linear-algebra/overview.ru.md).

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)
- [Сортировки](../../../algorithms/modules/05-sorting/overview.ru.md)

## Источники

- [Random sampling](https://numpy.org/doc/stable/reference/random/index.html)
- [Random Generator](https://numpy.org/doc/stable/reference/random/generator.html)
- [Sorting, searching, and counting](https://numpy.org/doc/stable/reference/routines.sort.html)
