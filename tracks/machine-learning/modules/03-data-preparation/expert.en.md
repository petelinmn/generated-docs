---
title: "Data preparation: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Data preparation: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Kinds of leakage

| Kind | Example |
|---|---|
| preparation over all data | scaling, feature selection |
| a feature from the future | "account closing date" |
| a consequence of the target | "discount for churn" |
| duplicates | one object in both parts |
| time | training on later data |

Signs of leakage: implausibly high quality and one feature with a huge weight.

## High cardinality

`OneHotEncoder(min_frequency=…)` merges rare values. `FeatureHasher` limits the number of columns at the price of collisions. `TargetEncoder` uses internal cross-fitting in `fit_transform`.

## Sparse matrices

One-hot returns a sparse matrix by default; not every step accepts it, and centring would destroy sparsity.

## Gotchas

- `fit_transform` on the test is a silent error.
- `LabelEncoder` is meant for the target.
- A numeric column with one string is read as strings.
- The comparison `df["x"] == np.nan` is always false.
- Column order at prediction matters if a `DataFrame` is not passed.

## Trade-offs

Deleting rows is simpler, filling keeps data; tree models such as `HistGradientBoosting` accept gaps without filling.

## Code review

Bad:

```python
df = df.dropna()
X = StandardScaler().fit_transform(df.drop(columns="y"))
X_train, X_test, y_train, y_test = train_test_split(X, df["y"])
```

Comments: rows are lost; scaling over all data; the transformation cannot be repeated at prediction.

Better:

```python
X_train, X_test, y_train, y_test = train_test_split(df.drop(columns="y"), df["y"], random_state=0)
model = make_pipeline(SimpleImputer(strategy="median"), StandardScaler(), LogisticRegression())
model.fit(X_train, y_train)
```

## Code review checklist

- Is every `fit` on training only?
- No features from the future?
- What happens to a new category and a gap?
- Is preparation the same in training and use?

## Interview questions

**1. What is leakage?**

<details><summary>Answer</summary>

Information unavailable at prediction got into training.

</details>

**2. How to fill gaps?**

<details><summary>Answer</summary>

It depends on the cause; median and a flag are a reasonable start.

</details>

**3. One-hot versus ordinal numbers?**

<details><summary>Answer</summary>

Numbers introduce a false order.

</details>

**4. When is scaling not needed?**

<details><summary>Answer</summary>

For trees.

</details>

**5. What do `fit` and `transform` do?**

<details><summary>Answer</summary>

Remember parameters; apply them.

</details>

**6. What to do with an outlier?**

<details><summary>Answer</summary>

Find out whether it is an error; then fix, cap or keep it.

</details>

**7. What is MNAR?**

<details><summary>Answer</summary>

The gap depends on the value itself.

</details>

**8. How to encode a thousand cities?**

<details><summary>Answer</summary>

Merge rare ones, hashing or target encoding.

</details>

**9. Why a pipeline?**

<details><summary>Answer</summary>

Identical preparation and protection from leakage.

</details>

**10. How to suspect leakage?**

<details><summary>Answer</summary>

Quality too good, one dominating feature.

</details>

**11. How to handle a new category?**

<details><summary>Answer</summary>

`handle_unknown`.

</details>

## Cheat sheet

- Inspect → split → pipeline → `fit` on train.

## Related materials

- [Model evaluation](../05-model-evaluation/overview.en.md)

## Sources

- [scikit-learn: OneHotEncoder](https://scikit-learn.org/stable/modules/generated/sklearn.preprocessing.OneHotEncoder.html)
- [pandas: Missing data](https://pandas.pydata.org/docs/user_guide/missing_data.html)
