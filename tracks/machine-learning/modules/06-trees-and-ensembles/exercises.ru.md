---
title: "Упражнения: Деревья и ансамбли"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Упражнения: Деревья и ансамбли

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Читаемое дерево

**Задача:** обучить дерево глубины 2 на данных примера и вывести правила.

**Ожидаемый результат:** вопросы о подписке и днях.

<details><summary>Подсказка</summary>

`export_text`.

</details>

<details><summary>Решение</summary>

```python
tree = DecisionTreeClassifier(max_depth=2, random_state=0).fit(X_tr, y_tr)
print(export_text(tree, feature_names=names))
print(round(tree.score(X_te, y_te), 3))
```

</details>

## 2. 🟡 Кривая по глубине

**Задача:** вывести качество на обучении и тесте для глубины 1–12.

**Ожидаемый результат:** тест растёт, затем падает; обучение только растёт.

<details><summary>Подсказка</summary>

Цикл по `max_depth`.

</details>

<details><summary>Решение</summary>

```python
for depth in range(1, 13):
    t = DecisionTreeClassifier(max_depth=depth, random_state=0).fit(X_tr, y_tr)
    print(depth, round(t.score(X_tr, y_tr), 3), round(t.score(X_te, y_te), 3))
```

</details>

## 3. 🔴 Бустинг своими руками

**Задача:** для регрессии строить мелкие деревья на остатках.

**Ожидаемый результат:** ошибка убывает с каждым десятком деревьев.

<details><summary>Подсказка</summary>

`residual = y - prediction`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
from sklearn.tree import DecisionTreeRegressor
rng = np.random.default_rng(0)
x = rng.uniform(-3, 3, (200, 1))
y = np.sin(x[:, 0]) + rng.normal(0, 0.1, 200)
prediction = np.full(200, y.mean())
for i in range(1, 51):
    tree = DecisionTreeRegressor(max_depth=2).fit(x, y - prediction)
    prediction += 0.1 * tree.predict(x)
    if i % 10 == 0:
        print(i, round(float(np.mean((y - prediction) ** 2)), 4))
```

</details>
