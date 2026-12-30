---
title: "Признаки и конвейеры: продвинутая теория"
lang: ru
track: machine-learning
kind: module
doc: advanced
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Признаки и конвейеры: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Свой преобразователь

Без состояния — `FunctionTransformer`. С обучаемым состоянием — класс:

```python
class ClipOutliers(TransformerMixin, BaseEstimator):
    def fit(self, X, y=None):
        self.upper_ = np.quantile(X, 0.99, axis=0)
        return self

    def transform(self, X):
        return np.minimum(X, self.upper_)
```

## Отбор признаков

| Вид | Пример |
|---|---|
| фильтр | `SelectKBest` |
| обёртка | `RFE`, `SequentialFeatureSelector` |
| встроенный | lasso, `SelectFromModel` |

## Периодические признаки

```python
frame["hour_sin"] = np.sin(2 * np.pi * frame["hour"] / 24)
frame["hour_cos"] = np.cos(2 * np.pi * frame["hour"] / 24)
```

## Кэш шагов

`Pipeline(..., memory="cache")` не пересчитывает дорогую подготовку при поиске.

## Лучшие практики

- Один вход — сырая таблица.
- Имена столбцов проверять на входе.
- Записывать результаты каждого эксперимента.

## Частые ошибки

- ❌ Преобразователь меняет переданный `DataFrame` на месте.
- ❌ Лямбда в `FunctionTransformer`: модель не сохранится `pickle`.

## Связанные материалы

- [ML в эксплуатации](../12-ml-in-production/overview.ru.md)

## Источники

- [scikit-learn: Developing estimators](https://scikit-learn.org/stable/developers/develop.html)
- [scikit-learn: Feature selection](https://scikit-learn.org/stable/modules/feature_selection.html)
