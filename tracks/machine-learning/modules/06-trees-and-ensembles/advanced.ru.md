---
title: "Деревья и ансамбли: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Деревья и ансамбли: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Настройки

| Параметр | Дерево и лес | Бустинг |
|---|---|---|
| глубина | `max_depth` | `max_depth`, `max_leaf_nodes` |
| размер листа | `min_samples_leaf` | `min_samples_leaf` |
| число деревьев | `n_estimators` | `max_iter` |
| темп | — | `learning_rate` |
| доля признаков | `max_features` | `max_features` |

## Ранняя остановка

Бустинг следит за отложенной частью и прекращает добавлять деревья, когда улучшения нет (`early_stopping`; у `HistGradientBoosting` по умолчанию включается при более чем 10 000 строк).

## Пропуски и категории

`HistGradientBoosting` принимает `NaN` без заполнения, а категории — через `categorical_features`.

## Монотонность

`monotonic_cst` требует, чтобы предсказание не убывало (или не росло) по признаку: полезно, когда это следует из смысла.

## Объяснения

`PartialDependenceDisplay` показывает среднее влияние признака; SHAP (отдельная библиотека) раскладывает конкретное предсказание по признакам.

## Лучшие практики

- Начинать с бустинга по умолчанию и леса.
- Подбирать `learning_rate` вместе с числом деревьев.

## Частые ошибки

- ❌ Подбирать десятки настроек на малой выборке.
- ❌ Считать частичную зависимость причинным эффектом.

## Связанные материалы

- [Признаки и конвейеры](../08-feature-engineering-and-pipelines/overview.ru.md)

## Источники

- [scikit-learn: HistGradientBoostingClassifier](https://scikit-learn.org/stable/modules/generated/sklearn.ensemble.HistGradientBoostingClassifier.html)
- [scikit-learn: Partial dependence](https://scikit-learn.org/stable/modules/partial_dependence.html)
