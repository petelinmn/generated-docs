---
title: "Упражнения: Оценка моделей"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Упражнения: Оценка моделей

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Метрики руками

**Задача:** для `y = [1,1,1,0,0,0,0,0]` и `pred = [1,0,0,1,0,0,0,0]` посчитать precision и recall.

**Ожидаемый результат:** 0.5 и 0.33.

<details><summary>Подсказка</summary>

Сначала TP, FP, FN.

</details>

<details><summary>Решение</summary>

```python
y, pred = [1,1,1,0,0,0,0,0], [1,0,0,1,0,0,0,0]
tp = sum(a and b for a, b in zip(y, pred))
print(tp / sum(pred), round(tp / sum(y), 2))
```

</details>

## 2. 🟡 Лучший порог

**Задача:** перебрать пороги от 0,01 до 0,5 и найти самый дешёвый.

**Ожидаемый результат:** порог ниже 0,5.

<details><summary>Подсказка</summary>

`np.arange`.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
costs = {t: 20 * ((proba < t) & (y_te == 1)).sum() + ((proba >= t) & (y_te == 0)).sum()
         for t in np.arange(0.01, 0.51, 0.01).round(2)}
print(min(costs, key=costs.get), min(costs.values()))
```

Здесь порог подбирается на `X_te` ради упражнения; в работе для этого нужна отдельная проверочная часть.

</details>

## 3. 🔴 Интервал для метрики

**Задача:** оценить 95%-й интервал ROC AUC бутстрепом.

**Ожидаемый результат:** два числа вокруг 0,825.

<details><summary>Подсказка</summary>

Выбирать индексы с возвращением.

</details>

<details><summary>Решение</summary>

```python
import numpy as np
from sklearn.metrics import roc_auc_score
rng = np.random.default_rng(0)
values = []
for _ in range(500):
    i = rng.integers(0, len(y_te), len(y_te))
    values.append(roc_auc_score(y_te[i], proba[i]))
print(np.percentile(values, [2.5, 97.5]).round(3))
```

</details>
