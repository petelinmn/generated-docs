---
title: "Recommendations and time series"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 11-recommendations-and-time-series
part: 3
levels: [1, 2, 3, 4]
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Recommendations and time series

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Two common tasks with their own specifics. Recommendations are what to offer a particular person from the history of purchases. Time series are how much there will be tomorrow, when the order of observations matters.

## Key ideas

- Similar items are bought by the same people.
- A new item and a new buyer are a separate problem.
- A time series is checked only on the future.
- The simple forecast "as a week ago" is a strong baseline.

## Minimal example

```python
similarity = normalized.T @ normalized
```

## When you need it

- ✅ A storefront, letters, stock planning.
- ❌ A far-ahead forecast without understanding the causes of change.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | item-item recommendations, the cold start, forecasting from lags and seasonality |
| [2. Advanced](advanced.en.md) | matrix factorization, ranking metrics, rolling checks |
| [3. Expert](expert.en.md) | biases, two-stage systems, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 11-recommendations-and-time-series level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 11-recommendations-and-time-series level 6` |

## Related materials

- Before: [05 · Model evaluation](../05-model-evaluation/overview.en.md), [08 · Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)
- Next: [12 · ML in production](../12-ml-in-production/overview.en.md)
- [08 · Time series (pandas)](../../../pandas/modules/08-time-series/overview.en.md)
