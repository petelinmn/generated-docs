---
title: "Recommendations and time series: expert"
lang: en
track: machine-learning
kind: module
doc: expert
slug: 11-recommendations-and-time-series
part: 3
tags: [machine-learning, recommender-systems, collaborative-filtering, time-series, forecasting]
versions: "Python 3.13; NumPy 2.6; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Recommendations and time series: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Two-stage systems

Candidate selection (fast, hundreds from millions) → ranking (an expensive model over features) → business rules. Nearest-vector search is approximate ([OpenSearch](../../../opensearch/overview.en.md)).

## Biases

| Bias | Essence |
|---|---|
| popularity | hits are shown more |
| position | the top of a list is clicked more |
| selection | we see reactions only to what was shown |

## Exploration

A part of impressions goes to the new (ε-greedy, bandits), otherwise the system learns nothing new.

## Stationarity

Many classical methods require a stationary series; trend and seasonality are removed by differencing or modelled explicitly. Trees do not extrapolate a trend — predict differences.

## Gotchas

- An offline metric does not guarantee an online effect.
- MAPE is undefined at zero.
- Holidays and promotions break seasonality.
- Zero demand because an item is out of stock is not demand.

## Trade-offs

Simple methods are explainable and cheap; neural ones need data and operations.

## Code review

Bad:

```python
df["mean7"] = df["orders"].rolling(7).mean()
train, test = train_test_split(df, shuffle=True)
```

Comments: the mean includes the predicted day; shuffling.

Better:

```python
df["mean7"] = df["orders"].shift(1).rolling(7).mean()
train, test = df.iloc[:-60], df.iloc[-60:]
```

## Code review checklist

- No future in features?
- A split by time?
- Is there a naive baseline?
- What does a new user get?

## Interview questions

**1. Collaborative versus content filtering?**

<details><summary>Answer</summary>

By people's behaviour versus by item properties.

</details>

**2. What is the cold start?**

<details><summary>Answer</summary>

There is no history.

</details>

**3. Why is item-item convenient?**

<details><summary>Answer</summary>

Item similarity is steadier and computed in advance.

</details>

**4. What is precision@k?**

<details><summary>Answer</summary>

The share of relevant ones among the first k.

</details>

**5. How to check a forecast?**

<details><summary>Answer</summary>

On later data.

</details>

**6. What is a seasonal naive forecast?**

<details><summary>Answer</summary>

The value of the previous period.

</details>

**7. Why do trees catch a trend poorly?**

<details><summary>Answer</summary>

They do not extrapolate.

</details>

**8. What is implicit feedback?**

<details><summary>Answer</summary>

Actions instead of ratings.

</details>

**9. How to fight popularity bias?**

<details><summary>Answer</summary>

Normalise, explore, measure diversity.

</details>

**10. Forecast horizon and lags?**

<details><summary>Answer</summary>

Lags must be known at the moment of forecasting.

</details>

**11. What is wrong with MAPE?**

<details><summary>Answer</summary>

Zero and asymmetry.

</details>

## Cheat sheet

- Recommendations: popular → item-item. Series: naive → lags → check on the future.

## Related materials

- [ML in production](../12-ml-in-production/overview.en.md)

## Sources

- [Google: Candidate generation](https://developers.google.com/machine-learning/recommendation/overview/candidate-generation)
- [scikit-learn: Lagged features](https://scikit-learn.org/stable/auto_examples/applications/plot_time_series_lagged_features.html)
