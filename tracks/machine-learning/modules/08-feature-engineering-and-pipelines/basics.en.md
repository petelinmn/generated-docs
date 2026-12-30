---
title: "Features and pipelines: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 08-feature-engineering-and-pipelines
part: 2
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Features and pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-data-preparation/overview.en.md), [module 04](../04-linear-models/overview.en.md), [module 05](../05-model-evaluation/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop database has the date of the first order. Buyers who came at a weekend return much more often — but to a model a date is just a growing number, and it does not see this pattern.

By the end you can turn raw columns into useful features, assemble preparation and model into one pipeline and tune a setting without fooling yourself.

## The model

A pipeline is a production line: raw material enters at one end, passes the same machines in the same order and comes out as a prediction. It does not matter whether it is a training batch or a working one.

```mermaid
flowchart LR
  R["raw frame"] --> F["add features"] --> P["ColumnTransformer: scale, encode"] --> M["model"]
```

## Key concepts

**Feature engineering** is computing new columns from existing ones: the day of week from a date, the average basket from a sum and a number of orders, days since the last action.

**A pipeline** (`Pipeline`) is a list of steps; `fit` trains them in turn, `predict` runs an object through all of them.

**`ColumnTransformer`** applies different transformations to different columns.

**A hyperparameter** is a setting given before training: regularization strength, tree depth. Training does not pick it.

**Grid search** tries values with cross-validation for each. A parameter inside a pipeline is named `step__parameter`.

## A date as a feature

```python
import numpy as np
import pandas as pd
from sklearn.compose import ColumnTransformer
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import GridSearchCV, train_test_split
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import FunctionTransformer, OneHotEncoder, StandardScaler

# Buyers whose first order was at a weekend return far more often
rng = np.random.default_rng(8)
n = 3000
df = pd.DataFrame({
    "first_order": pd.Timestamp("2026-01-01") + pd.to_timedelta(rng.integers(0, 364, n), unit="D"),
    "city": rng.choice(["Riga", "Tartu", "Vilnius"], n),
    "basket": rng.uniform(5, 40, n).round(2),
})
weekend = df["first_order"].dt.day_of_week >= 5
y = (rng.random(n) < np.where(weekend, 0.8, 0.25)).astype(int)
X_tr, X_te, y_tr, y_te = train_test_split(df, y, random_state=0)

def add_parts(frame):
    date = frame["first_order"]
    return frame.assign(day_number=date.dt.day_of_year, weekday=date.dt.day_name())

def build(numeric, categories):
    return Pipeline([
        ("parts", FunctionTransformer(add_parts)),
        ("prepare", ColumnTransformer([
            ("num", StandardScaler(), numeric),
            ("cat", OneHotEncoder(handle_unknown="ignore"), categories),
        ])),
        ("model", LogisticRegression()),
    ])

raw = build(["basket", "day_number"], ["city"]).fit(X_tr, y_tr)
rich = build(["basket", "day_number"], ["city", "weekday"]).fit(X_tr, y_tr)
print(f"date as a number: {raw.score(X_te, y_te):.3f}")
print(f"with day of week: {rich.score(X_te, y_te):.3f}")

grid = {"model__alpha": [0.1, 1, 10, 100, 1000]}
search = GridSearchCV(build(["basket", "day_number"], ["city", "weekday"]), grid, cv=5)
search.fit(X_tr, y_tr)
print("best:", search.best_params_, f"cv {search.best_score_:.3f}, test {search.score(X_te, y_te):.3f}")
```

```text
date as a number: 0.597
with day of week: 0.767
best: {'model__alpha': 0.1} cv 0.764, test 0.767
```

Reading it:

- With the date as a day number — 0.597: hardly better than answering with the most frequent class. A linear model cannot express "five days of seven one thing, two another".
- With the day of week — 0.767. The same data, the same algorithm, only the representation changed.
- One cannot do better: the data holds 80% and 25% of returns, the rest is chance.
- Grid search chose `alpha` by cross-validation of the training part; test quality (0.767) agrees with it (0.764).
- The `add_parts` function is the first step of the pipeline, so in use the same raw table is fed in.

## Where to get ideas

| Source | Examples |
|---|---|
| dates | day of week, month, hours, days since an event |
| history | count, sum, average over 30 days |
| ratios | basket = sum / orders, share of returns |
| domain knowledge | holidays, the tea harvest season |
| analysing model errors | what the misses have in common |

For aggregates over history it matters to take only what happened **before** the moment of prediction.

## Tuning settings

| Way | When |
|---|---|
| `GridSearchCV` | 1–2 parameters, few values |
| `RandomizedSearchCV` | many parameters or continuous ranges |
| `HalvingGridSearchCV` | expensive training (experimental) |

Features usually give more than fine tuning.

## When to use what

A pipeline is needed whenever a model will be applied to new data. Trees need the same calendar features but no scaling. If features are needed by many models they are computed in a feature store or in [SQL](../../../sql/overview.en.md).

## Try it yourself

<details>
<summary>Add <code>weekend</code> as a separate 0/1 feature instead of the day of week.</summary>

Quality stays about 0.767: exactly this split is built into the data.

</details>

<details>
<summary>Replace the model with <code>HistGradientBoostingClassifier</code> on the day number.</summary>

A tree finds part of the thresholds on the day number, but 104 weekend days a year are hard to describe by thresholds: the result is worse than with the day of week.

</details>

<details>
<summary>Remove <code>handle_unknown</code> and feed the city "Narva".</summary>

The prediction fails with an error.

</details>

## Beginner mistakes

- ❌ Computing features outside the pipeline and repeating them by hand in use.
- ❌ Tuning settings on the test.
- ❌ Aggregates that include future events.
- ❌ Searching for a perfect grid instead of studying errors.

## Summary

- The representation of data decides what a model can see.
- A pipeline ties features, preparation and model together.
- Settings by cross-validation, the test at the end.

**Next:** can building features be left to the model itself — [module 09](../09-neural-networks/overview.en.md). Your own transformers are in [advanced theory](advanced.en.md).

## Related materials

- [SQL: window functions](../../../sql/overview.en.md)

## Sources

- [scikit-learn: Pipelines and composite estimators](https://scikit-learn.org/stable/modules/compose.html)
- [scikit-learn: Tuning hyper-parameters](https://scikit-learn.org/stable/modules/grid_search.html)
- [pandas: Time series](https://pandas.pydata.org/docs/user_guide/timeseries.html)
