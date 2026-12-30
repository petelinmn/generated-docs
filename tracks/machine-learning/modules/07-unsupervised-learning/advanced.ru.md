---
title: "Обучение без учителя: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 07-unsupervised-learning
part: 2
tags: [machine-learning, clustering, k-means, pca, anomaly-detection]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Обучение без учителя: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Другие алгоритмы

| Алгоритм | Идея | Особенность |
|---|---|---|
| DBSCAN / HDBSCAN | плотные области | не задают `k`, помечают шум |
| иерархический | объединять ближайшие | дендрограмма |
| смесь гауссиан | вероятностные группы | эллипсы, мягкая принадлежность |

## Сколько компонент

`PCA(n_components=0.95)` берёт столько, сколько нужно для 95% разброса. PCA чувствителен к масштабу и ищет только линейные направления.

## Аномалии

`IsolationForest` — случайные разрезы; `LocalOutlierFactor` сравнивает плотность с соседями; `OneClassSVM` строит границу нормального. Обнаружение **выбросов** учится на загрязнённых данных, **новизны** — на чистых.

## Устойчивость

Проверяют, сохраняются ли группы на других выборках и при другом `random_state`.

## Лучшие практики

- Описывать каждый кластер понятными средними.
- Масштабировать или выбирать метрику осознанно.
- Проверять пользу действием.

## Частые ошибки

- ❌ Кластеризовать по one-hot без подумать о расстоянии.
- ❌ Считать метки кластеров постоянными между переобучениями.

## Связанные материалы

- [ML в эксплуатации](../12-ml-in-production/overview.ru.md)

## Источники

- [scikit-learn: HDBSCAN](https://scikit-learn.org/stable/modules/clustering.html#hdbscan)
- [scikit-learn: Gaussian mixtures](https://scikit-learn.org/stable/modules/mixture.html)
