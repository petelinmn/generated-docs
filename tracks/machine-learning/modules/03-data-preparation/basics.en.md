---
title: "Data preparation: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 03-data-preparation
part: 1
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Data preparation: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-what-is-machine-learning/overview.en.md), [module 02](../02-math-minimum/overview.en.md) · **Time:** ~3 h

## What this module is about

The export of Tea Shop buyers does not look like a textbook: some have no age, some are 230 years old, "Riga" and "riga " count as different cities. A model either refuses to work or learns rubbish.

By the end you can find problems in a table, fill missing values, encode categories, scale numbers and prevent leakage from the data used for checking.

## The model: a kitchen before cooking

Food is sorted, washed and cut the same way each time. The second point matters too: a recipe is written by tasting only what is already bought, not future deliveries.

```mermaid
flowchart LR
  R["raw table"] --> S["split train / test"]
  S --> F["fit preparation on train"]
  F --> T["transform train"]
  F --> U["transform test the same way"]
```

## Key concepts

**A missing value** means there is no value. In pandas it is `NaN`. Causes differ: not asked, refused to answer, a broken export. The cause itself may be a signal.

**Imputation** is replacing a gap with a number: the median, the most frequent value or a prediction from other columns.

**An outlier** is a value far from the rest. It may be an error (age 230) or real (a wholesale order). Errors are fixed, real rarities are not silently thrown away.

**A categorical feature** is a value from a list: a city, a variety. A model needs numbers.

**One-hot encoding** is a separate 0/1 column per value. No false order "Riga < Tallinn < Vilnius" appears.

**Scaling** brings numbers to a comparable range. Standardization subtracts the mean and divides by the standard deviation.

**A transformer** in scikit-learn is an object with two actions: `fit` remembers the needed numbers (a median, a list of cities), `transform` applies them.

**A pipeline** is a chain of transformers and a model that behaves like one model.

## Going through a table

```python
import numpy as np
import pandas as pd
from sklearn.impute import SimpleImputer
from sklearn.preprocessing import OneHotEncoder, StandardScaler

df = pd.DataFrame({
    "city": ["Riga", "Tartu", "riga ", "Vilnius", "Tartu"],
    "age": [31, np.nan, 45, 29, 230],
    "basket": [12.5, 18.0, np.nan, 14.0, 16.5],
})
print(df.isna().sum().to_dict())

df["city"] = df["city"].str.strip().str.title()
df.loc[~df["age"].between(14, 110), "age"] = np.nan  # impossible values become missing
df["age_missing"] = df["age"].isna().astype(int)

num = SimpleImputer(strategy="median").fit_transform(df[["age", "basket"]])
num = StandardScaler().fit_transform(num)
enc = OneHotEncoder(handle_unknown="ignore", sparse_output=False).fit(df[["city"]])

print(df.to_string(index=False))
print("columns:", enc.get_feature_names_out().tolist())
print("scaled mean:", np.round(num.mean(axis=0), 2), "std:", np.round(num.std(axis=0), 2))
print("unknown city:", enc.transform(pd.DataFrame({"city": ["Narva"]}))[0])
```

```text
{'city': 0, 'age': 1, 'basket': 1}
   city  age  basket  age_missing
   Riga 31.0    12.5            0
  Tartu  NaN    18.0            1
   Riga 45.0     NaN            0
Vilnius 29.0    14.0            0
  Tartu  NaN    16.5            1
columns: ['city_Riga', 'city_Tartu', 'city_Vilnius']
scaled mean: [0. 0.] std: [1. 1.]
unknown city: [0. 0. 0.]
```

What happens here and why:

- `isna().sum()` shows one gap in age and one in the basket. The age of 230 is not counted: formally there is a value.
- `str.strip().str.title()` merged `riga ` and `Riga`. Without it there would be two cities.
- The impossible age was turned into a gap, not the mean: there is no need to invent a value at once.
- The `age_missing` column keeps the fact of the gap: after filling with the median it cannot be recovered otherwise.
- After standardization the mean is 0 and the deviation 1: features are comparable.
- The unknown city "Narva" gives a row of zeros with `handle_unknown="ignore"`. Without this setting prediction would fail with an error.

## Leakage through preparation

The most insidious mistake is when preparation sees answers or test data. Here are 100 rows, 5000 random columns and random answers: an honest quality can only be about 0.5.

```python
import numpy as np
from sklearn.feature_selection import SelectKBest, f_classif
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import cross_val_score
from sklearn.pipeline import make_pipeline

# 100 rows, 5000 random columns, random labels: an honest score must be about 0.5
rng = np.random.default_rng(0)
X = rng.normal(size=(100, 5000))
y = rng.integers(0, 2, 100)

X_leaked = SelectKBest(f_classif, k=20).fit_transform(X, y)  # sees all labels
leaked = cross_val_score(LogisticRegression(), X_leaked, y, cv=5).mean()
honest = cross_val_score(make_pipeline(SelectKBest(f_classif, k=20), LogisticRegression()), X, y, cv=5).mean()
print(f"selection before splitting: {leaked:.2f}")
print(f"selection inside the pipeline: {honest:.2f}")
```

```text
selection before splitting: 0.85
selection inside the pipeline: 0.48
```

Selecting the "best" 20 columns over the whole table picked those that happened to match the answers, including the answers of the checking rows. The score of 0.85 is pure illusion. When selection is redone inside the pipeline on every training part, an honest 0.48 comes out. `cv=5` means cross-validation — five different splits ([module 05](../05-model-evaluation/overview.en.md)).

The same applies to a median, a mean and a list of categories: `fit` only on the training part.

## What to do with what

| Situation | Technique |
|---|---|
| a few gaps in a number | median and a missing flag |
| gaps in a category | a separate value "unknown" |
| few categories | one-hot |
| thousands of categories | merge rare ones or encode by target (beware of leakage) |
| numbers with a long tail (sums) | a logarithm |
| a linear model, distances, a neural network | scaling is a must |
| trees and ensembles | scaling is not needed |

## When to use what

For a one-off look pandas is enough. Everything that must repeat at prediction time is written as transformers inside a pipeline: then exactly the same medians and lists are applied in use as in training.

## Try it yourself

<details>
<summary>Remove <code>str.strip().str.title()</code>.</summary>

An extra column `city_riga ` appears — the model treats it as a separate city.

</details>

<details>
<summary>Raise <code>k</code> in the selection from 20 to 200.</summary>

The honest score stays at guessing level (0.40 in a run) and the leaked one rises to 0.99: rubbish does not become a signal.

</details>

<details>
<summary>Replace the median with the mean while the age of 230 is present.</summary>

Filled values shift upwards: the mean is sensitive to outliers.

</details>

## Beginner mistakes

- ❌ `fit_transform` on the whole table before splitting.
- ❌ Encoding cities as 1, 2, 3 for a linear model.
- ❌ Deleting all rows with gaps without looking at who they are.
- ❌ Preparing data one way in a notebook and another way in use.

## Summary

- Inspect first: types, gaps, impossible values, duplicates.
- Keeping the fact of a gap is useful.
- Categories — one-hot, numbers — scale when needed.
- `fit` only on the training part, preferably inside a pipeline.

**Next:** the data is ready — time to see what is inside the simplest models: [module 04](../04-linear-models/overview.en.md). Dates and `ColumnTransformer` are in [advanced theory](advanced.en.md).

## Related materials

- [SQL](../../../sql/overview.en.md)

## Sources

- [scikit-learn: Preprocessing](https://scikit-learn.org/stable/modules/preprocessing.html)
- [scikit-learn: Imputation](https://scikit-learn.org/stable/modules/impute.html)
- [scikit-learn: Data leakage](https://scikit-learn.org/stable/common_pitfalls.html#data-leakage)
