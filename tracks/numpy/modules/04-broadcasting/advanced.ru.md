---
title: "04 · Broadcasting: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 04-broadcasting
part: 1
tags: [numpy, broadcasting, shape, newaxis]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 04 · Broadcasting: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Таблица «каждый с каждым»

```python
import numpy as np

price = np.array([250, 90, 400])
quantity = np.array([1, 5, 10])
print(price[:, None] * quantity)
print(np.array_equal(price[:, None] * quantity, np.multiply.outer(price, quantity)))

names = np.array(["tea", "cup", "pot"])
print((names[:, None] == np.array(["pot", "tea"])).any(axis=1))
```

```text
[[ 250 1250 2500]
 [  90  450  900]
 [ 400 2000 4000]]
True
[ True False  True]
```

Столбец и строка дают все сочетания. Так же работает сравнение: каждое название проверено против каждого из списка, `any(axis=1)` отвечает «найдено ли». Для длинных списков есть `np.isin`, который не строит полную таблицу.

## Нормализация столбцов

```python
import numpy as np

features = np.array([[250.0, 3.0], [90.0, 12.0], [400.0, 1.0]])   # price, sales
mean = features.mean(axis=0)
std = features.std(axis=0)
scaled = (features - mean) / std
print(scaled.round(2))
print(scaled.mean(axis=0).round(10) + 0, scaled.std(axis=0))

low = features.min(axis=1, keepdims=True)
print((features - low).tolist())
```

```text
[[ 0.03 -0.49]
 [-1.24  1.39]
 [ 1.21 -0.91]]
[0. 0.] [1. 1.]
[[247.0, 0.0], [78.0, 0.0], [399.0, 0.0]]
```

Среднее по `axis=0` имеет форму `(2,)` и ложится на каждую строку без подготовки. Для итогов по строкам нужен `keepdims=True`. Так готовят признаки для [машинного обучения](../../../machine-learning/modules/03-data-preparation/overview.ru.md).

## Расстояния между двумя наборами точек

```python
import numpy as np

clients = np.array([[0, 0], [3, 4], [6, 8]])
warehouses = np.array([[0, 0], [6, 0]])

delta = clients[:, None, :] - warehouses[None, :, :]
print(delta.shape)
distance = np.sqrt((delta ** 2).sum(axis=-1))
print(distance.round(2))
print("nearest warehouse:", distance.argmin(axis=1))
```

```text
(3, 2, 2)
[[ 0.  6.]
 [ 5.  5.]
 [10.  8.]]
nearest warehouse: [0 0 1]
```

Добавленные оси разводят наборы: форма `(3, 1, 2)` против `(1, 2, 2)` даёт `(3, 2, 2)` — клиент, склад, координата. Сумма по последней оси оставляет таблицу расстояний.

## Память промежуточного результата

Сам broadcasting не копирует операнды, но **результат** имеет полный размер. Для 100 000 точек и 10 000 центров таблица разностей заняла бы 16 ГБ. Считают блоками:

```python
import numpy as np

def nearest(points, centers, block=1000):
    result = np.empty(len(points), dtype=np.int64)
    for start in range(0, len(points), block):
        part = points[start:start + block]
        delta = part[:, None, :] - centers[None, :, :]
        result[start:start + block] = (delta ** 2).sum(axis=-1).argmin(axis=1)
    return result

rng = np.random.default_rng(1)
points, centers = rng.random((5000, 2)), rng.random((50, 2))
whole = ((points[:, None, :] - centers[None, :, :]) ** 2).sum(axis=-1).argmin(axis=1)
print(np.array_equal(nearest(points, centers), whole))
print("whole delta:", 5000 * 50 * 2 * 8 / 1e6, "MB, block:", 1000 * 50 * 2 * 8 / 1e6, "MB")
```

```text
True
whole delta: 4.0 MB, block: 0.8 MB
```

Размер блока подбирают по памяти. Для расстояний есть готовые средства: `scipy.spatial.distance.cdist` и `cKDTree`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `(n,)` минус `(n, 1)` | таблица n×n вместо ряда | `ravel()` или одинаковые формы |
| `a - a.mean(axis=1)` | ошибка, а для квадратной — неверный ответ | `keepdims=True` |
| все попарные разности разом | нехватка памяти | блоки, `cdist` |
| `np.tile` перед операцией | лишняя копия | broadcasting |

## Связанные материалы

- [03 · Операции и агрегаты](../03-ufuncs-and-aggregation/overview.ru.md)
- [Подготовка данных](../../../machine-learning/modules/03-data-preparation/overview.ru.md)
- [Соединения и перестройка таблиц в pandas](../../../pandas/modules/07-joins-and-reshaping/overview.ru.md)

## Источники

- [Broadcasting](https://numpy.org/doc/stable/user/basics.broadcasting.html)
- [numpy.isin](https://numpy.org/doc/stable/reference/generated/numpy.isin.html)
- [scipy.spatial.distance.cdist](https://docs.scipy.org/doc/scipy/reference/generated/scipy.spatial.distance.cdist.html)
