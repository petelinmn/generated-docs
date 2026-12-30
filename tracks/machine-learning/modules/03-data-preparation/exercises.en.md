---
title: "Exercises: Data preparation"
lang: en
track: machine-learning
kind: module
doc: exercises
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Exercises: Data preparation

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Inspection

**Task:** for a `DataFrame` print the number of gaps, the number of duplicates and the range of numeric columns.

**Expected result:** three summaries.

<details><summary>Hint</summary>

`isna`, `duplicated`, `describe`.

</details>

<details><summary>Solution</summary>

```python
import pandas as pd
df = pd.DataFrame({"age": [31, 31, None, 230], "city": ["Riga", "Riga", "Tartu", "Tartu"]})
print(df.isna().sum().to_dict())
print(int(df.duplicated().sum()))
print(df.describe().loc[["min", "max"]])
```

</details>

## 2. 🟡 A pipeline

**Task:** assemble processing of columns `age`, `basket`, `city` and a model.

**Expected result:** `fit` and `predict` work on a `DataFrame` with gaps and a new city.

<details><summary>Hint</summary>

`ColumnTransformer`.

</details>

<details><summary>Solution</summary>

```python
import numpy as np, pandas as pd
from sklearn.compose import ColumnTransformer
from sklearn.impute import SimpleImputer
from sklearn.linear_model import LogisticRegression
from sklearn.pipeline import make_pipeline
from sklearn.preprocessing import OneHotEncoder, StandardScaler

train = pd.DataFrame({"age": [31, np.nan, 45, 29], "basket": [12, 18, 9, 30], "city": ["Riga", "Tartu", "Riga", "Tartu"]})
prepare = ColumnTransformer([
    ("num", make_pipeline(SimpleImputer(strategy="median"), StandardScaler()), ["age", "basket"]),
    ("cat", OneHotEncoder(handle_unknown="ignore"), ["city"]),
])
model = make_pipeline(prepare, LogisticRegression()).fit(train, [0, 1, 0, 1])
print(model.predict(pd.DataFrame({"age": [np.nan], "basket": [25], "city": ["Narva"]})))
```

</details>

## 3. 🔴 Catch a leak

**Task:** change the feature selection example to compare the leaked and honest scores for `k` in `[5, 20, 100]`.

**Expected result:** the honest one is about 0.5 for any `k`.

<details><summary>Hint</summary>

A loop over `k`.

</details>

<details><summary>Solution</summary>

```python
for k in (5, 20, 100):
    leaked = cross_val_score(LogisticRegression(), SelectKBest(f_classif, k=k).fit_transform(X, y), y, cv=5).mean()
    honest = cross_val_score(make_pipeline(SelectKBest(f_classif, k=k), LogisticRegression()), X, y, cv=5).mean()
    print(k, round(leaked, 2), round(honest, 2))
```

</details>
