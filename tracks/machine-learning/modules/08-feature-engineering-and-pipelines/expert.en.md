---
title: "Features and pipelines: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Features and pipelines: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Consistency of training and use

A difference in computing features (training–serving skew) is a common reason why a model is worse in use. The cure is one code for both paths and logging features at prediction time.

## Aggregates without leakage

For each row the aggregate is computed over events strictly before its moment (`merge_asof`, window functions with a boundary).

## How search works

`GridSearchCV` clones the pipeline for every combination and fold, then (with `refit=True`) trains the best on all training data. The number of fits is combinations × folds + 1.

## Output as a DataFrame

`set_output(transform="pandas")` keeps column names between steps.

## Gotchas

- `best_score_` is optimistic: the choice was made by it.
- The `C` parameter of logistic regression is deprecated since 1.10, use `alpha` in the grid.
- A best value at the edge of the grid means the grid must be widened.
- `FunctionTransformer` does not check that the columns are the same.
- Random folds with temporal features give leakage.

## Trade-offs

Many features raise the chance of finding a signal and of overfitting, and make maintenance costlier.

## Code review

Bad:

```python
df["avg"] = df.groupby("customer")["total"].transform("mean")
X_train, X_test = train_test_split(df)
```

Comments: the mean includes future orders and test rows.

Better:

```python
df = df.sort_values("date")
df["avg_before"] = df.groupby("customer")["total"].transform(lambda s: s.shift().expanding().mean())
```

## Code review checklist

- Is every feature available at prediction time?
- Is all preparation inside the pipeline?
- Where were settings chosen?
- Is the best value not at the edge?

## Interview questions

**1. Why a pipeline?**

<details><summary>Answer</summary>

Identical processing and no leakage.

</details>

**2. Parameter versus hyperparameter?**

<details><summary>Answer</summary>

Learned versus given in advance.

</details>

**3. How to name a step parameter?**

<details><summary>Answer</summary>

`step__param`.

</details>

**4. Grid or random search?**

<details><summary>Answer</summary>

Random is more efficient with many parameters.

</details>

**5. How to encode the hour of day?**

<details><summary>Answer</summary>

Sine and cosine or categories.

</details>

**6. What is training–serving skew?**

<details><summary>Answer</summary>

Different feature computation in training and use.

</details>

**7. Why is `best_score_` inflated?**

<details><summary>Answer</summary>

The choice was made by it.

</details>

**8. How to compute aggregates over history?**

<details><summary>Answer</summary>

Over the past only.

</details>

**9. Do neural networks and trees need features?**

<details><summary>Answer</summary>

Yes, but other transformations.

</details>

**10. Why `refit`?**

<details><summary>Answer</summary>

To train the best variant on all data.

</details>

**11. Where to look for feature ideas?**

<details><summary>Answer</summary>

In the domain and the model's errors.

</details>

## Cheat sheet

- Features → `ColumnTransformer` → `Pipeline` → `GridSearchCV`.

## Related materials

- [Data preparation](../03-data-preparation/overview.en.md)

## Sources

- [scikit-learn: set_output](https://scikit-learn.org/stable/auto_examples/miscellaneous/plot_set_output.html)
- [pandas: merge_asof](https://pandas.pydata.org/docs/reference/api/pandas.merge_asof.html)
