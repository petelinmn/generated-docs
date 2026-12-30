---
title: "Features and pipelines: advanced"
lang: en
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

# Features and pipelines: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Your own transformer

Without state — `FunctionTransformer`. With learned state — a class:

```python
class ClipOutliers(TransformerMixin, BaseEstimator):
    def fit(self, X, y=None):
        self.upper_ = np.quantile(X, 0.99, axis=0)
        return self

    def transform(self, X):
        return np.minimum(X, self.upper_)
```

## Feature selection

| Kind | Example |
|---|---|
| filter | `SelectKBest` |
| wrapper | `RFE`, `SequentialFeatureSelector` |
| embedded | lasso, `SelectFromModel` |

## Periodic features

```python
frame["hour_sin"] = np.sin(2 * np.pi * frame["hour"] / 24)
frame["hour_cos"] = np.cos(2 * np.pi * frame["hour"] / 24)
```

## Caching steps

`Pipeline(..., memory="cache")` does not recompute expensive preparation during a search.

## Best practices

- One input — the raw table.
- Check column names at the input.
- Record the results of every experiment.

## Common mistakes

- ❌ A transformer changing the passed `DataFrame` in place.
- ❌ A lambda in `FunctionTransformer`: the model cannot be saved with `pickle`.

## Related materials

- [ML in production](../12-ml-in-production/overview.en.md)

## Sources

- [scikit-learn: Developing estimators](https://scikit-learn.org/stable/developers/develop.html)
- [scikit-learn: Feature selection](https://scikit-learn.org/stable/modules/feature_selection.html)
