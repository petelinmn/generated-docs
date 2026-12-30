---
title: "Recommendations and time series: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Recommendations and time series: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-math-minimum/overview.en.md), [module 05](../05-model-evaluation/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop wants to show "you may also like" and to know in advance how many orders to pack on Saturday. The usual scheme "row — features — answer" needs changes here: in the first case the data is a table of who bought what, in the second the rows are linked in time.

By the end you can build simple recommendations and a forecast and check them honestly.

## The model

A recommendation by similarity is a seller who remembers: "those who take sencha often take matcha". Forecasting a series is a baker: "on Saturdays they buy more, and demand slowly grows".

```mermaid
flowchart LR
  H["purchase matrix"] --> S["item similarity"] --> R["recommend unseen"]
  T["daily series"] --> L["lags, calendar"] --> F["forecast"]
```

## Key concepts

**An interaction matrix** has buyers as rows, items as columns, and the fact of purchase or a rating in the cell. It is usually almost empty.

**Collaborative filtering** recommends from the behaviour of many people, without item descriptions.

**Cosine similarity** is the angle between columns: 1 means the same people buy them.

**The cold start** is a new item or person without history.

**A time series** is values ordered by time.

**Trend and seasonality** are the long direction and the repeating pattern.

**A lag** is the value of the series some time ago used as a feature.

**MAE** is the mean absolute error in the same units.

## Recommendations

```python
import numpy as np

teas = ["sencha", "matcha", "assam", "earl grey", "mint"]
# Rows are buyers, 1 means "bought"
R = np.array([
    [1, 1, 0, 0, 0],
    [1, 1, 0, 0, 1],
    [1, 0, 0, 0, 1],
    [0, 0, 1, 1, 0],
    [0, 0, 1, 1, 1],
    [1, 1, 0, 0, 0],
], dtype=float)

norm = R / np.linalg.norm(R, axis=0)
similarity = norm.T @ norm
print("similar to sencha:", {teas[i]: round(float(similarity[0, i]), 2) for i in np.argsort(-similarity[0])[1:4]})

def recommend(bought, top=2):
    scores = similarity @ bought
    scores[bought > 0] = -np.inf
    return [teas[i] for i in np.argsort(-scores)[:top]]

print("for a sencha buyer:", recommend(np.array([1.0, 0, 0, 0, 0])))
print("popular:", [teas[i] for i in np.argsort(-R.sum(axis=0))[:2]])
```

```text
similar to sencha: {'matcha': 0.87, 'mint': 0.58, 'assam': 0.0}
for a sencha buyer: ['matcha', 'mint']
popular: ['sencha', 'matcha']
```

Reading it:

- Sencha is bought together with matcha (0.87) and mint (0.58); it has no common buyers with assam (0).
- A sencha buyer is offered matcha and mint.
- "Popular" is the baseline: the same for everyone. It is also needed for newcomers without history.
- What is already bought is excluded.

## A forecast

```python
import numpy as np
from sklearn.linear_model import LinearRegression

# Daily orders: growth, a weekly pattern and noise
rng = np.random.default_rng(11)
t = np.arange(400)
week = np.array([0, -5, -3, 0, 8, 20, 12])
y = 50 + 0.1 * t + week[t % 7] + rng.normal(0, 4, len(t))

lags = [1, 7, 14]
rows = np.arange(14, len(t))
X = np.column_stack([y[rows - l] for l in lags] + [rows])
target = y[rows]
split = len(rows) - 60  # the last 60 days are the future

model = LinearRegression().fit(X[:split], target[:split])
mae = lambda p: np.mean(np.abs(p - target[split:]))
print(f"yesterday's value:   MAE {mae(X[split:, 0]):.2f}")
print(f"same day last week:  MAE {mae(X[split:, 1]):.2f}")
print(f"model on lags:       MAE {mae(model.predict(X[split:])):.2f}")
```

```text
yesterday's value:   MAE 8.70
same day last week:  MAE 3.83
model on lags:       MAE 3.82
```

Reading it:

- "As yesterday" errs by 8.7: the series has a strong weekly pattern.
- "As a week ago" — 3.83.
- The model on lags and day number — 3.82: it added almost nothing. Noise with a spread of 4 is built into the data and one cannot get below it.
- The last 60 days are held out as "the future": a random split would let neighbouring days be peeked at.

A complex model that does not beat a simple one is a frequent and useful result.

## When to use what

| Task | Start with | Then |
|---|---|---|
| little purchase data | popular, rules | item-item |
| many interactions | item-item | matrix factorization, neural networks |
| new items | item features | hybrid models |
| a short regular series | seasonal naive forecast | exponential smoothing, ARIMA |
| many series and external factors | lags and [boosting](../06-trees-and-ensembles/overview.en.md) | specialised models |

## Try it yourself

<details>
<summary>Remove the line <code>scores[bought &gt; 0] = -np.inf</code>.</summary>

The already bought sencha becomes the first recommendation.

</details>

<details>
<summary>Raise the noise of the series from 4 to 15.</summary>

All three errors grow and the differences between approaches shrink; a model averaging several lags beats the naive ones.

</details>

<details>
<summary>Replace the held-out last 60 days with random 60.</summary>

The estimate becomes more optimistic and no longer corresponds to forecasting the future.

</details>

## Beginner mistakes

- ❌ A random split of a time series.
- ❌ Not comparing with "popular" and "as a week ago".
- ❌ Judging recommendations only by clicks on the already popular.
- ❌ Using in a forecast values that will not exist at that moment.

## Summary

- Item similarity gives the first recommendations.
- The cold start is handled with popular items and features.
- A series is checked on the future.
- A naive forecast is a mandatory point of comparison.

**Next:** the model is ready — how it lives in use, [module 12](../12-ml-in-production/overview.en.md). Ranking metrics are in [advanced theory](advanced.en.md).

## Related materials

- [Redis for serving](../../../redis/overview.en.md)

## Sources

- [scikit-learn: Time-related feature engineering](https://scikit-learn.org/stable/auto_examples/applications/plot_cyclical_feature_engineering.html)
- [scikit-learn: TimeSeriesSplit](https://scikit-learn.org/stable/modules/generated/sklearn.model_selection.TimeSeriesSplit.html)
- [Google: Recommendation systems](https://developers.google.com/machine-learning/recommendation)
