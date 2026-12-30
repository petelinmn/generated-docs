---
title: "Упражнения: Рекомендации и временные ряды"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Упражнения: Рекомендации и временные ряды

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сходство мяты

**Задача:** вывести два самых похожих на мяту чая.

**Ожидаемый результат:** среди них сенча.

<details><summary>Подсказка</summary>

Индекс 4.

</details>

<details><summary>Решение</summary>

```python
print([teas[i] for i in np.argsort(-similarity[4])[1:3]])
```

</details>

## 2. 🟡 Скользящая проверка

**Задача:** посчитать MAE модели на пяти последовательных отрезках.

**Ожидаемый результат:** значения около 4.

<details><summary>Подсказка</summary>

`TimeSeriesSplit`.

</details>

<details><summary>Решение</summary>

```python
from sklearn.model_selection import TimeSeriesSplit, cross_val_score
scores = -cross_val_score(LinearRegression(), X, target, cv=TimeSeriesSplit(n_splits=5, test_size=30),
                          scoring="neg_mean_absolute_error")
print(scores.round(2))
```

</details>

## 3. 🔴 День недели

**Задача:** добавить в модель ряда one-hot дня недели.

**Ожидаемый результат:** ошибка не хуже 3,82.

<details><summary>Подсказка</summary>

`np.eye(7)[rows % 7]`.

</details>

<details><summary>Решение</summary>

```python
X2 = np.column_stack([X, np.eye(7)[rows % 7]])
m = LinearRegression().fit(X2[:split], target[:split])
print(round(float(mae(m.predict(X2[split:]))), 2))
```

</details>
