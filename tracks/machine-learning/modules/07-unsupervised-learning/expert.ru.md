---
title: "Обучение без учителя: экспертная теория"
lang: ru
track: machine-learning
kind: module
doc: expert
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Обучение без учителя: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## k-means изнутри

Алгоритм Ллойда чередует назначение и пересчёт центров; каждый шаг не увеличивает инерцию, но сходится к локальному минимуму. `k-means++` выбирает начальные центры разнесёнными, `n_init` повторяет запуск.

## PCA и SVD

PCA — сингулярное разложение центрированной матрицы. Компоненты ортогональны, доля разброса — квадраты сингулярных чисел.

## Проклятие размерности

В пространствах большой размерности расстояния до ближайшего и дальнего соседа сближаются, и кластеризация по расстоянию теряет смысл без снижения размерности.

## Оценка без ответов

Силуэт, Davies–Bouldin, Calinski–Harabasz предпочитают выпуклые группы. Если есть эталонные метки для части данных — adjusted Rand index.

## Подвохи

- Номера кластеров произвольны.
- PCA вычитает среднее, но не масштабирует.
- Знак компоненты произволен.
- Категории плохо сочетаются с евклидовым расстоянием.
- DBSCAN чувствителен к `eps`.

## Компромиссы

k-means быстр и прост, но предполагает шары; плотностные методы гибче, но настраивать труднее.

## Code review

Плохо:

```python
df["segment"] = KMeans(n_clusters=4).fit_predict(df)
send_offer(df[df.segment == 2])
```

Замечания: сырые признаки и, возможно, идентификаторы; номер 2 изменится после переобучения; нет `random_state`.

Лучше: выбрать и масштабировать признаки, сохранить обученный конвейер, назначать сегменту имя по его средним.

## Чек-лист code review

- Масштабированы ли признаки?
- Как выбрано `k`?
- Не зашиты ли номера кластеров?
- Воспроизводим ли результат?

## Вопросы с собеседований

**1. Как работает k-means?**

<details><summary>Ответ</summary>

Назначение к центрам и пересчёт центров по очереди.

</details>

**2. Как выбрать `k`?**

<details><summary>Ответ</summary>

Локоть, силуэт и смысл.

</details>

**3. Зачем масштабировать?**

<details><summary>Ответ</summary>

Расстояния зависят от единиц.

</details>

**4. Что делает PCA?**

<details><summary>Ответ</summary>

Находит оси наибольшего разброса.

</details>

**5. Чем DBSCAN отличается?**

<details><summary>Ответ</summary>

Плотность, без `k`, есть шум.

</details>

**6. Как оценить кластеры без ответов?**

<details><summary>Ответ</summary>

Силуэт и проверка пользы.

</details>

**7. Идея IsolationForest?**

<details><summary>Ответ</summary>

Аномалии изолируются за меньшее число разрезов.

</details>

**8. Гарантирует ли k-means оптимум?**

<details><summary>Ответ</summary>

Нет, локальный.

</details>

**9. PCA до кластеризации — зачем?**

<details><summary>Ответ</summary>

Убрать шум и избыточность.

</details>

**10. Выбросы против новизны?**

<details><summary>Ответ</summary>

Обучение на загрязнённых или чистых данных.

</details>

**11. Можно ли сравнивать метки двух запусков?**

<details><summary>Ответ</summary>

Только инвариантными метриками.

</details>

## Шпаргалка

- Масштаб → k-means → силуэт и средние; PCA для сжатия.

## Связанные материалы

- [Рекомендации](../11-recommendations-and-time-series/overview.ru.md)

## Источники

- [scikit-learn: KMeans](https://scikit-learn.org/stable/modules/generated/sklearn.cluster.KMeans.html)
- [scikit-learn: IsolationForest](https://scikit-learn.org/stable/modules/generated/sklearn.ensemble.IsolationForest.html)
