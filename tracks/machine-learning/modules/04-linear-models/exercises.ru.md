---
title: "Упражнения: Линейные модели"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Упражнения: Линейные модели

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Прямая по точкам

**Задача:** найти `w` и `b` для точек (1, 7), (2, 9), (3, 11).

**Ожидаемый результат:** 2 и 5.

<details><summary>Подсказка</summary>

`LinearRegression`.

</details>

<details><summary>Решение</summary>

```python
from sklearn.linear_model import LinearRegression
m = LinearRegression().fit([[1], [2], [3]], [7, 9, 11])
print(m.coef_.round(2), round(float(m.intercept_), 2))
```

</details>

## 2. 🟡 Порог по дням

**Задача:** по весам из примера найти день, после которого вероятность возвращения ниже 0,2.

**Ожидаемый результат:** около 70.

<details><summary>Подсказка</summary>

`w·d + b = ln(p / (1 − p))`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
print(round(float((np.log(0.2 / 0.8) - b) / w)))
```

</details>

## 3. 🔴 Подбор силы штрафа

**Задача:** выбрать `alpha` для lasso кросс-валидацией на данных из примера и вывести ненулевые веса.

**Ожидаемый результат:** два главных признака с большими весами.

<details><summary>Подсказка</summary>

`LassoCV`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
from sklearn.linear_model import LassoCV
m = LassoCV(cv=5, random_state=0).fit(X, y)
print(round(float(m.alpha_), 3), {i: round(float(w), 2) for i, w in enumerate(m.coef_) if abs(w) > 1e-8})
```

</details>
