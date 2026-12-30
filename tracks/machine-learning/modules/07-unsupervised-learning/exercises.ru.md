---
title: "Упражнения: Обучение без учителя"
lang: ru
track: machine-learning
kind: module
doc: exercises
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Упражнения: Обучение без учителя

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Центры в исходных единицах

**Задача:** вывести центры трёх кластеров в заказах и евро.

**Ожидаемый результат:** три пары чисел.

<details><summary>Подсказка</summary>

`inverse_transform` масштабировщика.

</details>

<details><summary>Решение</summary>

```python
scaler = StandardScaler().fit(X)
print(scaler.inverse_transform(km.cluster_centers_).round(1))
```

</details>

## 2. 🟡 Единицы измерения

**Задача:** перевести чек в центы и сравнить размеры кластеров с масштабированием и без.

**Ожидаемый результат:** с масштабированием 30, 150, 200; без него 14, 16, 350.

<details><summary>Подсказка</summary>

`np.bincount`.

</details>

<details><summary>Решение</summary>

```python
cents = X * [1, 100]
for data in (StandardScaler().fit_transform(cents), cents):
    labels = KMeans(n_clusters=3, n_init=10, random_state=0).fit_predict(data)
    print(sorted(np.bincount(labels).tolist()))
```

</details>

## 3. 🔴 Новый покупатель

**Задача:** отнести нового покупателя (18 заказов, чек 20) к сегменту.

**Ожидаемый результат:** сегмент постоянных.

<details><summary>Подсказка</summary>

Один конвейер для масштаба и k-means.

</details>

<details><summary>Решение</summary>

```python
from sklearn.pipeline import make_pipeline
pipe = make_pipeline(StandardScaler(), KMeans(n_clusters=3, n_init=10, random_state=0)).fit(X)
label = pipe.predict([[18, 20]])[0]
print(label, X[pipe[-1].labels_ == label].mean(axis=0).round(1))
```

</details>
