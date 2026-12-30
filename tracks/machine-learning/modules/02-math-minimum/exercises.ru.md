---
title: "Упражнения: Математический минимум"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Упражнения: Математический минимум

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Оценки без цикла

**Задача:** посчитать оценки двух покупателей `[[2, 30, 10], [5, 3, 25]]` с весами `[0.6, -0.03, 0.02]`.

**Ожидаемый результат:** два числа.

<details><summary>Подсказка</summary>

`@`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
X = np.array([[2, 30, 10], [5, 3, 25]])
print(X @ np.array([0.6, -0.03, 0.02]))  # [0.5  3.41]
```

</details>

## 2. 🟡 Спуск для двух параметров

**Задача:** подобрать `a` и `b` в `y = a·x + b` для точек `x = [0, 1, 2, 3]`, `y = [1, 3, 5, 7]`.

**Ожидаемый результат:** `a ≈ 2`, `b ≈ 1`.

<details><summary>Подсказка</summary>

Две производные, один шаг для обеих.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
x, y = np.array([0, 1, 2, 3]), np.array([1, 3, 5, 7])
a = b = 0.0
for _ in range(2000):
    error = a * x + b - y
    a, b = a - 0.05 * 2 * (error * x).mean(), b - 0.05 * 2 * error.mean()
print(round(a, 3), round(b, 3))
```

</details>

## 3. 🔴 Байес моделированием

**Задача:** проверить ответ 0,39 генерацией миллиона заказов.

**Ожидаемый результат:** доля около 0,39.

<details><summary>Подсказка</summary>

Две случайные булевы колонки.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
rng = np.random.default_rng(0)
fraud = rng.random(1_000_000) < 0.02
flag = rng.random(1_000_000) < np.where(fraud, 0.95, 0.03)
print(round(fraud[flag].mean(), 2))
```

</details>
