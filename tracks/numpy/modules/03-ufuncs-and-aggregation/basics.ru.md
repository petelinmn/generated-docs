---
title: "03 · Операции и агрегаты: базовая теория"
lang: ru
track: numpy
kind: module
doc: basics
slug: 03-ufuncs-and-aggregation
part: 1
tags: [numpy, ufunc, aggregation, axis, nan]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 03 · Операции и агрегаты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [массивы](../01-arrays/overview.ru.md), [индексация](../02-indexing/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Таблица продаж создана, нужные части из неё достаются. Теперь по ней считают: отклонение от плана, выручку за неделю, среднее по дням, лучший товар. После модуля читатель умеет:

- выполнять поэлементные расчёты над одним и двумя массивами;
- получать итоги по всей таблице, по строкам и по столбцам;
- не терять результат из-за пропусков и деления на ноль.

## Модель: два вида расчётов

**Поэлементный расчёт** похож на формулу, растянутую на весь столбец электронной таблицы: сколько ячеек было, столько и осталось. Функции, которые так работают, называются **универсальными** (universal function, ufunc): `np.sqrt`, `np.abs`, а также знаки `+`, `*`, `>`.

**Агрегат** похож на строку «Итого»: много чисел сворачиваются в одно.

```mermaid
flowchart LR
  A["[3 5 0 2]"] -->|"ufunc: × 250"| B["[750 1250 0 500]"]
  B -->|"агрегат: sum"| C["2500"]
```

## Поэлементные операции

План и факт продаж четырёх товаров:

```python
import numpy as np

plan = np.array([4, 5, 2, 8])
fact = np.array([3, 5, 4, 2])

print(fact - plan, fact / plan)
print(fact > plan)
print(np.maximum(plan, fact), np.abs(fact - plan))
print(np.sqrt(np.array([1, 4, 9])), np.round(np.array([2.345, 7.891]), 1))
```

```text
[-1  0  2 -6] [0.75 1.   2.   0.25]
[False False  True False]
[4 5 4 8] [1 0 2 6]
[1. 2. 3.] [2.3 7.9]
```

- `fact - plan` вычитает попарно: первый из первого, второй из второго.
- `/` всегда даёт дробные числа, даже если всё поделилось нацело.
- `np.maximum(a, b)` выбирает большее **в каждой паре**. Не путать с `np.max(a)` — наибольшим числом одного массива.

## Итоги по всему массиву

```python
import numpy as np

sold = np.array([3, 5, 0, 2, 4, 9, 7])
print(sold.sum(), sold.mean().round(2), sold.min(), sold.max())
print(sold.argmax(), np.median(sold), sold.std().round(2))
print((sold == 0).any(), (sold >= 0).all())
```

```text
30 4.29 0 9
5 4.0 2.81
True True
```

- `mean` — среднее, `median` — значение посередине отсортированного ряда: один необычно удачный день на неё почти не влияет.
- `std` — стандартное отклонение: насколько дни в среднем отличаются от среднего.
- `argmax` вернул 5 — номер дня с максимумом 9.
- `any` и `all` отвечают «хоть один» и «все».

## Итоги по осям

Для таблицы чаще нужен не один итог, а по каждому дню или товару. Ось указывает параметр `axis`:

```python
import numpy as np

sales = np.array([
    [3, 5, 0, 2],
    [1, 0, 4, 6],
    [7, 2, 2, 1],
])
print("axis=0:", sales.sum(axis=0))    # down the products: one number per day
print("axis=1:", sales.sum(axis=1))    # along the days: one number per product
print("best day of each product:", sales.argmax(axis=1))
```

```text
axis=0: [11  7  6  9]
axis=1: [10 11 12]
best day of each product: [1 3 0]
```

Запоминается так: `axis` называет ось, которая **исчезнет**. Таблица имеет форму `(3, 4)`: 3 товара, 4 дня.

| Вызов | Что исчезает | Форма итога | Смысл |
|---|---|---|---|
| `sum(axis=0)` | товары | `(4,)` | продажи каждого дня |
| `sum(axis=1)` | дни | `(3,)` | продажи каждого товара |
| `sum()` | обе оси | число | всё вместе |

## Пропуски

Датчик не прислал показание — в дробном массиве на этом месте стоит `np.nan` (not a number, «не число»). Любой расчёт с ним даёт `nan`:

```python
import numpy as np

temperature = np.array([21.5, np.nan, 19.0, 22.5])
print(temperature.mean(), np.nanmean(temperature))
print(np.isnan(temperature), np.isnan(temperature).sum())
print(np.nan == np.nan)
print(temperature[~np.isnan(temperature)])
```

```text
nan 21.0
[False  True False False] 1
False
[21.5 19.  22.5]
```

- Обычное среднее стало `nan`. Это полезно: пропуск не остался незамеченным.
- `nanmean` считает среднее по известным значениям. Есть и `nansum`, `nanmax`, `nanmedian`.
- `nan` не равен даже самому себе, поэтому пропуск ищут функцией `np.isnan`, а не сравнением.

В целом массиве `nan` хранить нельзя: значение «не число» есть только у дробных типов.

## Деление на ноль

Средний чек — выручка на число заказов. В день без заказов делить не на что:

```python
import numpy as np

revenue = np.array([500.0, 0.0, 900.0])
orders = np.array([2, 0, 3])

average = np.divide(revenue, orders, out=np.zeros_like(revenue), where=orders > 0)
print(average)
with np.errstate(divide="ignore", invalid="ignore"):
    print(revenue / orders, np.array([1.0]) / np.array([0]))
```

```text
[250.   0. 300.]
[250.  nan 300.] [inf]
```

`np.divide` с параметром `where` считает только там, где условие истинно, а в остальных местах остаётся то, что было в `out`, — нули. Простое деление дало бы `nan` для 0/0 и `inf` (бесконечность) для 1/0, а ещё предупреждение; здесь его отключил `np.errstate`.

## Когда использовать

**Подходит:** итоги таблиц чисел, нормализация, сравнение плана и факта, обработка сигналов и изображений.

**Не подходит, лучше взять другое:**

- итоги по названию категории → [pandas groupby](../../../pandas/modules/06-groupby/overview.ru.md);
- деньги с точностью до копейки → целые копейки или `Decimal`: дробные числа хранят `0.1` приближённо;
- итоги по данным в базе → `SUM … GROUP BY` в [SQL](../../../sql/overview.ru.md), чтобы не перекачивать строки.

| | Цикл Python | NumPy | pandas | SQL |
|---|---|---|---|---|
| Итог по столбцу | медленно | `sum(axis=0)` | `df.sum()` | `SUM(x)` |
| Итог по категории | словарь | номера и `bincount` | `groupby` | `GROUP BY` |
| Пропуски | вручную | `nan…`-функции | пропускаются сами | пропускаются сами |

## Попробуйте сами

<details>
<summary>В какие дни средние продажи товара больше 3? Насколько у каждого товара лучший день отличается от худшего?</summary>


```python
import numpy as np

sales = np.array([[3, 5, 0, 2], [1, 0, 4, 6], [7, 2, 2, 1]])
print(sales.mean(axis=0) > 3)
print(sales.max(axis=1) - sales.min(axis=1))
```

```text
[ True False False False]
[5 6 6]
```

Агрегат возвращает массив, поэтому с ним сразу можно считать дальше: сравнивать, вычитать.


</details>

<details>
<summary>Замените в примере с осями `axis=1` на `axis=2`. Что произойдёт?</summary>


Ошибка `AxisError: axis 2 is out of bounds for array of dimension 2`: у таблицы только оси 0 и 1.


</details>

<details>
<summary>Что вернёт `np.array([1, np.nan, 3]).max()`?</summary>


`nan`. Чтобы получить `3.0`, нужен `np.nanmax`.


</details>

## Ошибки новичка

- ❌ `sum(array)` для таблицы → ✅ `array.sum()`: встроенная функция Python складывает строки и работает медленно.
- ❌ `np.max(a, b)` → ✅ `np.maximum(a, b)`: второй аргумент `max` — это ось.
- ❌ `x == np.nan` → ✅ `np.isnan(x)`.
- ❌ `argmax` как наибольшее значение → ✅ это номер; значение — `a[a.argmax()]` или `a.max()`.
- ❌ Игнорировать `RuntimeWarning: divide by zero` → ✅ решить, что означает деление на ноль в задаче.

## Итоги

- Универсальные функции считают каждый элемент, агрегаты сворачивают.
- `axis` — ось, которая исчезает.
- `nan` распространяется на результат; `nan…`-функции его пропускают.
- Деление на ноль даёт `inf` или `nan`, а не исключение.

**Дальше:** в первом примере таблица 3×4 умножилась на столбец 3×1, хотя размеры разные. Почему это сработало и когда не сработает, объясняет [модуль 04](../04-broadcasting/overview.ru.md).

## Связанные материалы

- [02 · Индексация и срезы](../02-indexing/overview.ru.md)
- [Группировка в pandas](../../../pandas/modules/06-groupby/overview.ru.md)
- [Представление данных, IEEE 754](../../../computer-architecture/modules/01-data-representation/overview.ru.md)

## Источники

- [Universal functions basics](https://numpy.org/doc/stable/user/basics.ufuncs.html)
- [Statistics](https://numpy.org/doc/stable/reference/routines.statistics.html)
- [numpy.sum](https://numpy.org/doc/stable/reference/generated/numpy.sum.html)
