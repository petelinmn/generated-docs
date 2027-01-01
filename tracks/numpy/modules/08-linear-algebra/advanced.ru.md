---
title: "08 · Линейная алгебра: продвинутая теория"
lang: ru
track: numpy
kind: module
doc: advanced
slug: 08-linear-algebra
part: 2
tags: [numpy, linear-algebra, matrix-multiplication, einsum]
versions: "NumPy 2.6; Python 3.13"
status: draft
updated: 2027-01-01
---

# 08 · Линейная алгебра: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1 ч

## Уравнений больше, чем неизвестных

Пять наблюдений, два неизвестных: базовые продажи и прибавка на процент скидки. Точного решения нет, ищут такое, при котором сумма квадратов ошибок наименьшая, — **метод наименьших квадратов**.

```python
import numpy as np

discount = np.array([0, 5, 10, 15, 20])
sold = np.array([10, 12, 17, 18, 25])

design = np.column_stack([np.ones(5), discount])   # sold = a + b * discount
coefficients, residual, rank, _ = np.linalg.lstsq(design, sold)
print(coefficients.round(2), rank)
print((design @ coefficients).round(1))
```

```text
[9.2  0.72] 2
[ 9.2 12.8 16.4 20.  23.6]
```

Первый столбец из единиц отвечает за постоянную часть. Вторая строка вывода — предсказания модели. `rank` меньше числа столбцов означает, что признаки повторяют друг друга.

## Пачка матриц

```python
import numpy as np

rng = np.random.default_rng(1)
matrices = rng.random((1000, 3, 3)) + np.eye(3)    # a stack of 1000 matrices
right = rng.random((1000, 3, 1))
x = np.linalg.solve(matrices, right)
print(x.shape, np.allclose(matrices @ x, right))

vectors = rng.random((1000, 3))
print((matrices @ vectors[..., None])[..., 0].shape, np.matvec(matrices, vectors).shape)
```

```text
(1000, 3, 1) True
(1000, 3) (1000, 3)
```

Функции `linalg` и `@` работают с двумя последними осями, остальные — это пачка, её совмещает broadcasting. Тысяча систем решается одним вызовом. Для «матрица на вектор» в пачке нужна ось `[..., None]` или `np.matvec` (NumPy 2.2+). Правую часть `solve` NumPy 2 считает вектором, только если она одномерна, поэтому для пачки она имеет форму `(1000, 3, 1)`.

## `einsum`: сумма по буквам

Каждой оси дают букву. Буква, которой нет после стрелки, суммируется.

```python
import numpy as np

sales = np.arange(24).reshape(2, 3, 4)             # shop x product x day
price = np.array([250, 90, 400])

print(np.einsum("spd,p->sd", sales, price))        # revenue by shop and day
print(np.einsum("spd,p->s", sales, price))         # revenue by shop
a = np.array([[1, 2], [3, 4]])
print(np.einsum("ii", a), np.einsum("ij->ji", a).tolist(), np.einsum("ij,ij->i", a, a))
```

```text
[[ 3560  4300  5040  5780]
 [12440 13180 13920 14660]]
[18680 54200]
5 [[1, 3], [2, 4]] [ 5 25]
```

| Запись | Смысл |
|---|---|
| `"ij,jk->ik"` | умножение матриц |
| `"ij->i"` | сумма по строкам |
| `"ij,ij->i"` | построчное скалярное произведение |
| `"ii"` | след: сумма диагонали |
| `"i,j->ij"` | каждый с каждым |

Для трёх и более операндов `optimize=True` подбирает порядок. Для обычного произведения `@` читается легче.

## Сходство покупателей

```python
import numpy as np

names = ["Ann", "Bob", "Cat"]
bought = np.array([[5.0, 0.0, 1.0], [4.0, 1.0, 1.0], [0.0, 6.0, 0.0]])   # client x product
unit = bought / np.linalg.norm(bought, axis=1, keepdims=True)
similarity = unit @ unit.T
print(similarity.round(2))
np.fill_diagonal(similarity, -1)
print([f"{name}: {names[i]}" for name, i in zip(names, similarity.argmax(axis=1))])
```

```text
[[1.   0.97 0.  ]
 [0.97 1.   0.24]
 [0.   0.24 1.  ]]
['Ann: Bob', 'Bob: Ann', 'Cat: Bob']
```

Строки разделены на свою длину, поэтому их произведение — косинус угла: 1 — одинаковые вкусы, 0 — ничего общего. Так ищут похожих пользователей и близкие по смыслу тексты по эмбеддингам.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `inv(a) @ b` | медленнее и менее точно | `solve(a, b)` |
| `np.dot` для трёх осей | неожиданная форма | `@` |
| косинус с нулевой строкой | деление на ноль, `nan` | исключить пустые строки |
| `lstsq` без проверки ранга | неоднозначные коэффициенты | смотреть `rank` |

## Связанные материалы

- [04 · Broadcasting](../04-broadcasting/overview.ru.md)
- [Линейные модели](../../../machine-learning/modules/04-linear-models/overview.ru.md)
- [Минимум математики для машинного обучения](../../../machine-learning/modules/02-math-minimum/overview.ru.md)

## Источники

- [numpy.linalg.lstsq](https://numpy.org/doc/stable/reference/generated/numpy.linalg.lstsq.html)
- [numpy.einsum](https://numpy.org/doc/stable/reference/generated/numpy.einsum.html)
- [numpy.matvec](https://numpy.org/doc/stable/reference/generated/numpy.matvec.html)
