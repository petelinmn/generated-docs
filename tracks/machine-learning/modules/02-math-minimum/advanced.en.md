---
title: "The math minimum: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# The math minimum: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Norms and distances

| Name | Formula | Meaning |
|---|---|---|
| L1 | sum of absolute values | "by city blocks" |
| L2 | root of the sum of squares | straight line |
| cosine similarity | `a @ b / (|a| |b|)` | the angle between vectors |

Distance depends on feature scale: income in thousands overwhelms age. So features are scaled.

## Distributions

| Distribution | What it describes |
|---|---|
| Bernoulli | yes / no |
| binomial | the number of successes in `n` |
| Poisson | the number of events in a period |
| normal | a sum of many small influences |
| exponential | time to an event |

The central limit theorem: the mean of many independent values with finite variance is distributed almost normally even if the values are not.

## Likelihood

**Likelihood** is the probability of seeing the data at hand under given parameters. Training logistic regression maximises its logarithm; with a minus sign it is the log loss: `−[y·ln p + (1−y)·ln(1−p)]`. A confident mistake is punished heavily: at `p = 0.99` and `y = 0` the term is about 4.6.

## Mini-batches

On large data the gradient is computed not over all objects but over a random portion (mini-batch): steps are noisier but far cheaper.

## Best practices

- Check your derivatives numerically.
- Scale features before descent.
- Report the spread along with a metric.

## Common mistakes

- ❌ NumPy `std` divides by `n` by default, pandas by `n−1`.
- ❌ Concluding models differ from a difference smaller than the spread.

## Related materials

- [Linear models](../04-linear-models/overview.en.md)

## Sources

- [NumPy: std](https://numpy.org/doc/stable/reference/generated/numpy.std.html)
- [pandas: DataFrame.std](https://pandas.pydata.org/docs/reference/api/pandas.DataFrame.std.html)
