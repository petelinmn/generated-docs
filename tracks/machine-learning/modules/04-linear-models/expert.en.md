---
title: "Linear models: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 04-linear-models
part: 1
tags: [machine-learning, linear-regression, logistic-regression, regularization, gradient-descent]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# Linear models: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Solvers

| Task | Method |
|---|---|
| least squares | matrix decomposition |
| lasso, elastic net | coordinate descent |
| logistic | `lbfgs` (default), `saga`, `liblinear`, `newton-cholesky` |
| streaming data | `SGDClassifier` with `partial_fit` |

## The probabilistic meaning

MSE corresponds to normal noise, MAE to Laplace noise, log loss to a Bernoulli distribution. Ridge is a normal prior on weights, lasso a Laplace one.

## Why lasso gives zeros

A constraint on absolute values has corners on the axes, and the minimum often lands in a corner where some weights are zero.

## Assumptions

For prediction a suitable form of dependence is needed; for confidence intervals also independence and constant spread of residuals. scikit-learn gives no intervals, `statsmodels` is used for them.

## Gotchas

- Perfectly separable classes without regularization give infinite weights.
- Multicollinearity makes weights unstable.
- R² on training data grows when any feature is added.
- A `ConvergenceWarning` is usually cured by scaling.
- The intercept is usually not penalized.

## Trade-offs

Simplicity and explainability against flexibility. On tabular data with thresholds ensembles are often more accurate, but a linear model is easier to check and to port to SQL.

## Code review

Bad:

```python
model = LogisticRegression(alpha=1e-9).fit(df, y)
important = df.columns[model.coef_[0].argmax()]
```

Comments: regularization effectively switched off for no reason; "importance" by an unscaled weight, negative weights lost.

Better:

```python
model = make_pipeline(StandardScaler(), LogisticRegression()).fit(df, y)
weights = pd.Series(model[-1].coef_[0], index=df.columns).sort_values(key=abs, ascending=False)
```

## Code review checklist

- Are features scaled?
- Is regularization strength chosen not on the test?
- Are there convergence warnings?
- Are weights read correctly?

## Interview questions

**1. Why does "regression" classify?**

<details><summary>Answer</summary>

It regresses the log odds.

</details>

**2. L1 versus L2?**

<details><summary>Answer</summary>

L1 zeroes weights, L2 shrinks them.

</details>

**3. What is R²?**

<details><summary>Answer</summary>

The share of spread explained.

</details>

**4. How to read a logistic weight?**

<details><summary>Answer</summary>

`exp(w)` is the odds multiplier per unit of the feature.

</details>

**5. What is `C` in old code?**

<details><summary>Answer</summary>

The inverse regularization strength, `1/alpha`; deprecated since 1.10.

</details>

**6. What is multicollinearity?**

<details><summary>Answer</summary>

Strongly related features; unstable weights.

</details>

**7. MSE or MAE?**

<details><summary>Answer</summary>

MAE is more robust to outliers.

</details>

**8. Can R² be negative?**

<details><summary>Answer</summary>

Yes, on new data.

</details>

**9. Why an intercept?**

<details><summary>Answer</summary>

So the line need not pass through zero.

</details>

**10. The decision boundary of logistic regression?**

<details><summary>Answer</summary>

The hyperplane `w·x + b = 0`.

</details>

**11. How to model non-linearity?**

<details><summary>Answer</summary>

Add transformed features.

</details>

## Cheat sheet

- Scale → Ridge/LogisticRegression → tune `alpha` → read weights.

## Related materials

- [Neural networks](../09-neural-networks/overview.en.md)

## Sources

- [scikit-learn: LogisticRegression](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.LogisticRegression.html)
- [scikit-learn: Ridge](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.Ridge.html)
