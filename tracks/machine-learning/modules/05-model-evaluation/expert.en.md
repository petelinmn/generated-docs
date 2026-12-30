---
title: "Model evaluation: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 05-model-evaluation
part: 1
tags: [machine-learning, model-evaluation, precision-recall, cross-validation, overfitting]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Model evaluation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Nested cross-validation

Tuning settings and evaluating on the same parts inflates the result. The inner loop chooses settings, the outer evaluates the whole choosing process:

```python
cross_val_score(GridSearchCV(model, grid, cv=3), X, y, cv=5)
```

## Uncertainty of a metric

For a share `p` on `n` examples the standard error is about `√(p(1−p)/n)`: at `p = 0.9`, `n = 100` it is 0.03. Intervals are obtained by bootstrapping the test set. Estimates of different cross-validation folds are dependent, and their spread underestimates uncertainty.

## Comparing models

Compare on the same splits and look at paired differences.

## Metrics and optimization

A model is trained on one function (log loss) and selected by another (business cost). That is fine as long as the choice is made on validation.

## Gotchas

- ROC AUC can be high while precision on a rare class is useless.
- AUC does not change under a monotonic transform of scores, so it says nothing about calibration.
- `cross_val_score` with an integer `cv` for a classifier uses stratification without shuffling.
- `scoring="neg_mean_squared_error"` is negative on purpose.
- Fitting to a public test set happens even without bad intent.

## Trade-offs

One metric is convenient for automatic choice, a set of metrics is more honest. Offline evaluation is cheaper, an A/B test shows the real effect.

## Code review

Bad:

```python
X_res, y_res = oversample(X, y)
scores = cross_val_score(model, X_res, y_res, scoring="accuracy")
print(scores.max())
```

Comments: copies on both sides of the split; accuracy; the best of the results picked.

Better: put oversampling inside an `imblearn` pipeline or use `class_weight`; the metric `average_precision`; report the mean and spread.

## Code review checklist

- Does the metric match the cost of mistakes?
- Does the split repeat real use?
- Did the test take no part in choosing?
- Are there a spread and a baseline?

## Interview questions

**1. Precision versus recall?**

<details><summary>Answer</summary>

The share of right alarms versus the share caught.

</details>

**2. When does accuracy deceive?**

<details><summary>Answer</summary>

With imbalanced classes.

</details>

**3. What does ROC AUC show?**

<details><summary>Answer</summary>

The quality of ordering.

</details>

**4. Why cross-validation?**

<details><summary>Answer</summary>

A steadier estimate and a visible spread.

</details>

**5. Signs of overfitting?**

<details><summary>Answer</summary>

A gap between training and check.

</details>

**6. What to do about overfitting?**

<details><summary>Answer</summary>

More data, a simpler model, regularization.

</details>

**7. How to choose a threshold?**

<details><summary>Answer</summary>

By the cost of mistakes on validation data.

</details>

**8. What is F1?**

<details><summary>Answer</summary>

The harmonic mean of precision and recall.

</details>

**9. What is calibration?**

<details><summary>Answer</summary>

Agreement of scores with real shares.

</details>

**10. Why nested cross-validation?**

<details><summary>Answer</summary>

To evaluate tuning honestly.

</details>

**11. How to check temporal data?**

<details><summary>Answer</summary>

Train on the past, check on the future.

</details>

## Cheat sheet

- Rare class → PR; threshold → by cost; choice → CV; test → once.

## Related materials

- [Trees and ensembles](../06-trees-and-ensembles/overview.en.md)

## Sources

- [scikit-learn: Nested cross-validation](https://scikit-learn.org/stable/auto_examples/model_selection/plot_nested_cross_validation_iris.html)
- [scikit-learn: Precision-Recall](https://scikit-learn.org/stable/auto_examples/model_selection/plot_precision_recall.html)
