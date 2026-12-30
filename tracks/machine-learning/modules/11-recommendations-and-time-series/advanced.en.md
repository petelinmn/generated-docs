---
title: "Recommendations and time series: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Recommendations and time series: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Matrix factorization

Each buyer and item gets a short vector; the score is their dot product. Trained on observed cells (ALS, SGD). With implicit feedback (purchases, not ratings) an empty cell is not "dislikes".

## Ranking metrics

| Metric | What |
|---|---|
| precision@k, recall@k | hits among the first k |
| MRR | the place of the first hit |
| NDCG@k | accounts for order |

## Rolling checks

`TimeSeriesSplit` trains on the past and checks on the next segment several times. The check horizon equals the horizon of use.

## Forecast horizon

For a forecast 7 days ahead lag 1 is unavailable: either lags no shorter than the horizon or a recursive forecast that accumulates error.

## Best practices

- Split by time in recommendations too.
- Forecast an interval, not only a number.
- Watch the diversity of what is shown.

## Common mistakes

- ❌ A rolling mean that includes the current day.
- ❌ Recommending only hits.

## Related materials

- [Model evaluation](../05-model-evaluation/overview.en.md)

## Sources

- [scikit-learn: NDCG](https://scikit-learn.org/stable/modules/generated/sklearn.metrics.ndcg_score.html)
- [Forecasting: Principles and Practice](https://otexts.com/fpp3/)
