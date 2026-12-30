---
title: "Обучение без учителя: базовая теория"
lang: ru
track: machine-learning
kind: module
doc: basics
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Обучение без учителя: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-data-preparation/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавка чая» хочет писать разным покупателям разные письма, но никто не размечал, кто к какому типу относится. В [прошлых модулях](../06-trees-and-ensembles/basics.ru.md) всегда были правильные ответы; здесь их нет.

К концу модуля читатель может разбить объекты на группы и проверить, осмысленны ли они, уменьшить число столбцов и найти необычные записи.

## Модель

Рассыпанные на столе пуговицы раскладывают по кучкам без инструкции: по тому, что лежит «рядом» по цвету и размеру. Что считать близким, решает раскладывающий — и от этого зависят кучки.

```mermaid
flowchart TB
  D["data without answers"] --> K["clustering: groups"]
  D --> P["PCA: fewer columns"]
  D --> A["anomaly detection: odd rows"]
```

## Основные понятия

**Обучение без учителя** — поиск структуры, когда целевой переменной нет.

**Кластер** — группа объектов, похожих друг на друга больше, чем на остальных.

**k-means** — алгоритм: выбрать `k` центров, отнести каждый объект к ближайшему, передвинуть центры в середину своих объектов, повторять, пока ничего не меняется.

**Инерция** — сумма квадратов расстояний до своего центра. Всегда уменьшается с ростом `k`.

**Силуэт** — насколько объект ближе к своей группе, чем к соседней: от −1 до 1, больше — лучше.

**PCA** (метод главных компонент) — находит новые оси, вдоль которых данные различаются сильнее всего. Первые несколько осей часто сохраняют почти всю информацию.

**Аномалия** — объект, непохожий на большинство.

## Сегменты покупателей

```python
import numpy as np
from sklearn.cluster import KMeans
from sklearn.metrics import silhouette_score
from sklearn.preprocessing import StandardScaler

# Three kinds of buyers: (orders per year, average basket)
rng = np.random.default_rng(6)
rare = rng.normal([2, 15], [1, 3], (200, 2))
regular = rng.normal([20, 18], [3, 3], (150, 2))
wholesale = rng.normal([6, 120], [2, 15], (30, 2))
X = np.vstack([rare, regular, wholesale])
Z = StandardScaler().fit_transform(X)

for k in (2, 3, 4, 5):
    km = KMeans(n_clusters=k, n_init=10, random_state=0).fit(Z)
    print(f"k={k}: inertia {km.inertia_:6.1f}, silhouette {silhouette_score(Z, km.labels_):.2f}")

km = KMeans(n_clusters=3, n_init=10, random_state=0).fit(Z)
for c in range(3):
    group = X[km.labels_ == c]
    print(f"cluster {c}: {len(group):3} buyers, orders {group[:, 0].mean():4.1f}, basket {group[:, 1].mean():5.1f}")
```

```text
k=2: inertia  389.5, silhouette 0.70
k=3: inertia   30.8, silhouette 0.86
k=4: inertia   22.2, silhouette 0.71
k=5: inertia   15.6, silhouette 0.69
cluster 0: 150 buyers, orders 20.1, basket  17.6
cluster 1: 200 buyers, orders  2.0, basket  15.2
cluster 2:  30 buyers, orders  6.2, basket 118.1
```

Разбор:

- Инерция резко падает до `k=3` и дальше почти не меняется — «локоть».
- Силуэт максимален тоже при 3.
- Найдены три группы: редкие с небольшим чеком, постоянные и оптовые. Названия им даёт человек, посмотрев на средние значения.
- Перед этим признаки стандартизованы, чтобы результат не зависел от единиц измерения (евро или центы).

Здесь группы созданы нарочно и хорошо разделены. На настоящих данных границы размыты, и «правильного» числа групп может не быть.

## Меньше столбцов и странные записи

```python
import numpy as np
from sklearn.decomposition import PCA
from sklearn.ensemble import IsolationForest

# Five measurements that are driven by two hidden factors
rng = np.random.default_rng(7)
factors = rng.normal(size=(500, 2))
mixing = np.array([[1.0, 0.0], [0.9, 0.1], [0.0, 1.0], [0.1, 0.9], [0.5, 0.5]])
X = factors @ mixing.T + rng.normal(0, 0.1, (500, 5))

pca = PCA().fit(X)
print("explained variance:", np.round(pca.explained_variance_ratio_, 3))
print("shape after PCA(2):", PCA(n_components=2).fit_transform(X).shape)

# Anomalies: three strange orders added to ordinary ones (items, sum)
orders = np.vstack([rng.normal([3, 40], [1, 10], (300, 2)), [[40, 45], [3, 900], [30, 800]]])
forest = IsolationForest(contamination=0.01, random_state=0).fit(orders)
flagged = np.where(forest.predict(orders) == -1)[0]
print("flagged rows:", flagged.tolist())
```

```text
explained variance: [0.622 0.37  0.003 0.003 0.002]
shape after PCA(2): (500, 2)
flagged rows: [200, 300, 301, 302]
```

Разбор:

- Пять столбцов порождены двумя скрытыми факторами. Первые две компоненты объясняют 99% разброса — остальное шум.
- `IsolationForest` делит данные случайными разрезами: необычный объект отделяется за малое число шагов.
- Строки 300–302 — подложенные странные заказы. Строка 200 — обычная: параметр `contamination=0.01` требует пометить примерно 1% строк, и алгоритм добрал четвёртую. Долю аномалий задаёт человек.

## Когда что использовать

| Задача | Метод | Замена |
|---|---|---|
| округлые группы близкого размера | k-means | — |
| группы сложной формы, есть шум | DBSCAN, HDBSCAN | — |
| сжать коррелированные числа | PCA | отбор столбцов |
| картинка многомерных данных | PCA, t-SNE, UMAP | — |
| редкие необычные записи без примеров | IsolationForest | правила по порогам |
| есть примеры мошенничества | [классификация](../05-model-evaluation/overview.ru.md) | — |

Ценность кластеров проверяется делом: отличается ли поведение групп и можно ли действовать по-разному.

## Попробуйте сами

<details>
<summary>Задайте чек в центах (<code>X * [1, 100]</code>) и не масштабируйте.</summary>

Различия в чеке станут в сотни раз больше различий в числе заказов: редкие и постоянные покупатели сольются в один кластер из 350, а оптовые распадутся на два.

</details>

<details>
<summary>Задайте <code>n_clusters=6</code>.</summary>

Алгоритм послушно выдаст шесть групп, раздробив настоящие: он не сообщает, что столько групп нет.

</details>

<details>
<summary>Поставьте <code>contamination=0.05</code>.</summary>

Помеченных строк станет около 15, и среди них будет много обычных.

</details>

## Ошибки новичка

- ❌ Кластеризовать немасштабированные признаки.
- ❌ Выбирать `k` по инерции «чем меньше, тем лучше».
- ❌ Считать кластеры объективно существующими.
- ❌ Интерпретировать расстояния на t-SNE как настоящие.

## Итоги

- k-means — группы по близости; `k` задаётся заранее.
- Силуэт и «локоть» помогают, но не решают.
- PCA сжимает коррелированные данные.
- Поиск аномалий требует заданной доли и проверки человеком.

**Дальше:** сырые столбцы редко удобны модели — [модуль 08](../08-feature-engineering-and-pipelines/overview.ru.md). DBSCAN и смеси — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Алгоритмы](../../../algorithms/overview.ru.md)

## Источники

- [scikit-learn: Clustering](https://scikit-learn.org/stable/modules/clustering.html)
- [scikit-learn: PCA](https://scikit-learn.org/stable/modules/decomposition.html#pca)
- [scikit-learn: Novelty and Outlier Detection](https://scikit-learn.org/stable/modules/outlier_detection.html)
