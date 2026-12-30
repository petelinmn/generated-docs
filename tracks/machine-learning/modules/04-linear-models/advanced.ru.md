---
title: "Линейные модели: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Линейные модели: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Нелинейность через признаки

Модель линейна по весам, а не по исходным величинам. Квадраты, произведения и пороги добавляются признаками:

```python
make_pipeline(PolynomialFeatures(degree=2, include_bias=False), StandardScaler(), Ridge())
```

## Сила регуляризации

| Модель | Параметр | Сильнее штраф |
|---|---|---|
| `Ridge`, `Lasso`, `ElasticNet` | `alpha` | больше |
| `LogisticRegression` | `alpha` (раньше `C`) | больше |

С scikit-learn 1.10 параметр `C` у `LogisticRegression` объявлен устаревшим и будет удалён в 1.14: вместо него задают `alpha = 1/C`.

Значение подбирают кросс-валидацией (`RidgeCV`, `LogisticRegressionCV`).

## Несколько классов

`LogisticRegression` использует softmax: по набору весов на класс, вероятности в сумме дают 1.

## Преобразование цели

Для сумм с длинным хвостом полезно предсказывать логарифм (`TransformedTargetRegressor`).

## Диагностика

График остатков против предсказаний не должен показывать узора: дуга означает пропущенную нелинейность, расширяющийся веер — растущий разброс.

## Лучшие практики

- Масштабировать перед регуляризацией.
- Сравнивать с `DummyRegressor`.
- Указывать MAE в единицах задачи рядом с R².

## Частые ошибки

- ❌ Регуляризовать немасштабированные признаки: штраф достаётся им неравно.
- ❌ Читать вероятности при несбалансированных `class_weight` как настоящие доли.

## Связанные материалы

- [Признаки и конвейеры](../08-feature-engineering-and-pipelines/overview.ru.md)

## Источники

- [scikit-learn: PolynomialFeatures](https://scikit-learn.org/stable/modules/generated/sklearn.preprocessing.PolynomialFeatures.html)
- [scikit-learn: TransformedTargetRegressor](https://scikit-learn.org/stable/modules/generated/sklearn.compose.TransformedTargetRegressor.html)
