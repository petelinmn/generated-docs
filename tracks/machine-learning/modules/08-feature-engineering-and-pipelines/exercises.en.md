---
title: "Exercises: Features and pipelines"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Exercises: Features and pipelines

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A weekend feature

**Task:** replace the day of week with a `weekend` feature.

**Expected result:** quality about 0.77.

<details><summary>Hint</summary>

`day_of_week >= 5`.

</details>

<details><summary>Solution</summary>

```python
def add_weekend(frame):
    return frame.assign(weekend=(frame["first_order"].dt.day_of_week >= 5).astype(int))

model = Pipeline([
    ("parts", FunctionTransformer(add_weekend)),
    ("prepare", ColumnTransformer([("num", StandardScaler(), ["basket", "weekend"])])),
    ("model", LogisticRegression()),
]).fit(X_tr, y_tr)
print(round(model.score(X_te, y_te), 3))
```

</details>

## 2. 🟡 Search results

**Task:** print the mean score and spread for every `alpha`.

**Expected result:** five lines.

<details><summary>Hint</summary>

`cv_results_`.

</details>

<details><summary>Solution</summary>

```python
r = search.cv_results_
for params, mean, std in zip(r["params"], r["mean_test_score"], r["std_test_score"]):
    print(params["model__alpha"], round(mean, 3), round(std, 3))
```

</details>

## 3. 🔴 An aggregate without leakage

**Task:** for each order compute the number of past orders of the same customer.

**Expected result:** 0 for the first order.

<details><summary>Hint</summary>

`cumcount` after sorting.

</details>

<details><summary>Solution</summary>

```python
orders = pd.DataFrame({"customer": [1, 2, 1, 1], "date": pd.to_datetime(["2026-03-01", "2026-03-02", "2026-03-05", "2026-04-01"])})
orders = orders.sort_values("date")
orders["previous"] = orders.groupby("customer").cumcount()
print(orders["previous"].tolist())  # [0, 0, 1, 2]
```

</details>
