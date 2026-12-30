---
title: "Linear models: advanced"
lang: en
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

# Linear models: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Non-linearity through features

A model is linear in its weights, not in the original quantities. Squares, products and thresholds are added as features:

```python
make_pipeline(PolynomialFeatures(degree=2, include_bias=False), StandardScaler(), Ridge())
```

## Regularization strength

| Model | Parameter | A stronger penalty |
|---|---|---|
| `Ridge`, `Lasso`, `ElasticNet` | `alpha` | larger |
| `LogisticRegression` | `alpha` (formerly `C`) | larger |

Since scikit-learn 1.10 the `C` parameter of `LogisticRegression` is deprecated and will be removed in 1.14: `alpha = 1/C` is set instead.

The value is chosen by cross-validation (`RidgeCV`, `LogisticRegressionCV`).

## Several classes

`LogisticRegression` uses softmax: a set of weights per class, probabilities sum to 1.

## Transforming the target

For sums with a long tail it helps to predict the logarithm (`TransformedTargetRegressor`).

## Diagnostics

A plot of residuals against predictions should show no pattern: an arc means missed non-linearity, a widening fan a growing spread.

## Best practices

- Scale before regularizing.
- Compare with `DummyRegressor`.
- Report MAE in the units of the task next to R².

## Common mistakes

- ❌ Regularizing unscaled features: the penalty falls on them unequally.
- ❌ Reading probabilities with unbalanced `class_weight` as real shares.

## Related materials

- [Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)

## Sources

- [scikit-learn: PolynomialFeatures](https://scikit-learn.org/stable/modules/generated/sklearn.preprocessing.PolynomialFeatures.html)
- [scikit-learn: TransformedTargetRegressor](https://scikit-learn.org/stable/modules/generated/sklearn.compose.TransformedTargetRegressor.html)
