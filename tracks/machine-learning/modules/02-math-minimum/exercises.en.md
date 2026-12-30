---
title: "Exercises: The math minimum"
lang: en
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

# Exercises: The math minimum

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Scores without a loop

**Task:** compute scores of two buyers `[[2, 30, 10], [5, 3, 25]]` with weights `[0.6, -0.03, 0.02]`.

**Expected result:** two numbers.

<details><summary>Hint</summary>

`@`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
X = np.array([[2, 30, 10], [5, 3, 25]])
print(X @ np.array([0.6, -0.03, 0.02]))  # [0.5  3.41]
```

</details>

## 2. 🟡 Descent for two parameters

**Task:** fit `a` and `b` in `y = a·x + b` for points `x = [0, 1, 2, 3]`, `y = [1, 3, 5, 7]`.

**Expected result:** `a ≈ 2`, `b ≈ 1`.

<details><summary>Hint</summary>

Two derivatives, one step for both.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Bayes by simulation

**Task:** check the answer 0.39 by generating a million orders.

**Expected result:** a share of about 0.39.

<details><summary>Hint</summary>

Two random boolean columns.

</details>

<details><summary>Solution</summary>

```python
import numpy as np
rng = np.random.default_rng(0)
fraud = rng.random(1_000_000) < 0.02
flag = rng.random(1_000_000) < np.where(fraud, 0.95, 0.03)
print(round(fraud[flag].mean(), 2))
```

</details>
