---
title: "Data preparation"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 03-data-preparation
part: 1
levels: [1, 2, 3, 4]
tags: [machine-learning, data-preparation, missing-values, encoding, scaling, data-leakage]
versions: "Python 3.13; pandas 3.1; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Data preparation

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Models accept only numbers without holes. Data preparation turns a raw table into that form without losing meaning and without peeking into the part used for checking.

## Key ideas

- Look at the data first, then fix it.
- A missing value is information too.
- Categories are encoded as numbers without an invented order.
- Everything computed from data is computed from the training part only.

## Minimal example

```python
make_pipeline(SimpleImputer(strategy="median"), StandardScaler(), model)
```

## When you need it

- ✅ Always before training.
- ❌ "Cleaning" so that the hard cases disappear from the data.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | missing values, outliers, categories, scaling, splitting |
| [2. Advanced](advanced.en.md) | missingness mechanisms, dates and text, ColumnTransformer |
| [3. Expert](expert.en.md) | leaks, high cardinality, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 03-data-preparation level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 03-data-preparation level 6` |

## Related materials

- Before: [02 · The math minimum](../02-math-minimum/overview.en.md)
- Next: [04 · Linear models](../04-linear-models/overview.en.md)
- [The Python track](../../../python/overview.en.md)
- [12 · Reliable pipelines (pandas)](../../../pandas/modules/12-reliable-pipelines/overview.en.md)
- [12 · Working with other tools (NumPy)](../../../numpy/modules/12-interop/overview.en.md)
