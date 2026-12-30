---
title: "The math minimum: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 02-math-minimum
part: 1
tags: [machine-learning, statistics, linear-algebra, gradient-descent, probability]
versions: "Python 3.13; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# The math minimum: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-what-is-machine-learning/overview.en.md), school algebra · **Time:** ~3 h

## What this module is about

In the [previous module](../01-what-is-machine-learning/basics.en.md) a model "picked weights" and gave "probability 0.02". What is behind these words? Without a minimum of math the training settings look like spells: it is unclear why the error suddenly grows to millions and why the average basket is 62 euros although almost everyone pays about 14.

By the end you can write the scoring of objects as a matrix product, explain gradient descent and choose a step, tell the mean from the median and update a probability by Bayes' formula.

## The model

Training is walking down a mountain in fog. Height is the model's error, coordinates are its parameters. Peaks and valleys are invisible, but the slope under your feet can be felt: that is the derivative. A step down is taken and the slope measured again.

```mermaid
flowchart LR
  X["features X"] --> P["prediction = X @ w"]
  P --> L["loss: how wrong"]
  L --> G["gradient: which way is up"]
  G --> U["w = w - rate * gradient"]
  U --> P
```

## Key concepts

**A vector** is an ordered set of numbers. A buyer with three orders, ten silent days and a basket of 20 is the vector `[3, 10, 20]`. Order matters: the second position always means days.

**A matrix** is a table of numbers. Rows are objects, columns features. The size is written as (rows, columns).

**The dot product** of two vectors of equal length is the sum of products of corresponding numbers. This is how a linear model gets a score: every feature is multiplied by its weight and the results added.

**The loss function** is a number showing how wrong the model is on the examples. The smaller the better. Training looks for parameters with minimal loss.

**The derivative** is the rate of change of a function: how much the loss grows if a parameter is increased a little. Positive means decrease the parameter, negative increase it. With many parameters the set of derivatives by each is called the **gradient**.

**The learning rate** is the multiplier that sets how far to move at once.

**Probability** is a number from 0 to 1, the share of cases in which an event happens. **Conditional probability** `P(A | B)` is the share of cases with `A` among those where `B` happened.

## Vectors and matrices

```python
import numpy as np

# A customer as a vector: orders, days since last order, average basket
x = np.array([3.0, 10.0, 20.0])
w = np.array([0.6, -0.03, 0.02])
print("score = w @ x:", round(float(w @ x), 2))

X = np.array([[3, 10, 20], [1, 150, 15], [8, 5, 30]], dtype=float)
print("matrix shape:", X.shape)
print("scores for all:", np.round(X @ w, 2))

sigmoid = lambda z: 1 / (1 + np.exp(-z))
print("probabilities:", np.round(sigmoid(X @ w), 2))
```

```text
score = w @ x: 1.9
matrix shape: (3, 3)
scores for all: [ 1.9  -3.6   5.25]
probabilities: [0.87 0.03 0.99]
```

Reading it:

- `0.6·3 − 0.03·10 + 0.02·20 = 1.9`. The `@` operator does exactly this.
- Multiplying a (3, 3) matrix by a vector of three numbers gives three scores at once, without a loop. This is how models score thousands of objects.
- A score can be any number. The **sigmoid** `1 / (1 + e^(−z))` squeezes it into the interval from 0 to 1: zero maps to 0.5, large positives to almost 1. This is the "probability" of logistic regression.

## Gradient descent

The task: find a number that on average does not stray far from the observed baskets. The loss is the mean squared deviation.

```python
# Find the price estimate m that minimises the mean squared error, by walking down the slope
data = [12.0, 15.0, 11.0, 18.0, 14.0]

def loss(m):
    return sum((m - d) ** 2 for d in data) / len(data)

def gradient(m):
    return sum(2 * (m - d) for d in data) / len(data)

h = 1e-6
print("derivative, formula:", round(gradient(0.0), 4))
print("derivative, numeric:", round((loss(h) - loss(-h)) / (2 * h), 4))

for rate in (0.1, 0.9, 1.1):
    m = 0.0
    for step in range(30):
        m -= rate * gradient(m)
    print(f"rate {rate}: m = {m:.2f}, loss = {loss(m):.2f}")
print("mean of data:", sum(data) / len(data))
```

```text
derivative, formula: -28.0
derivative, numeric: -28.0
rate 0.1: m = 13.98, loss = 6.00
rate 0.9: m = 13.98, loss = 6.00
rate 1.1: m = -3309.27, loss = 11044118.81
mean of data: 14.0
```

Reading it:

- The derivative by formula and "by definition" (shift a little and look) agree. This is how one checks one's own formulas.
- At zero the derivative is −28: increasing `m` reduces the loss.
- Rate 0.1 arrives at 14, the mean of the data. Rate 0.9 too: it jumps over the minimum but each time lands closer.
- Rate 1.1 jumps further every time: the loss grows to millions. This is **divergence**; the cure is a smaller step.

The loss at the minimum is not zero but 6: one number cannot equal five different ones.

## Mean, median, spread

```python
import numpy as np

baskets = np.array([12, 15, 11, 18, 14, 13, 16, 400])  # one wholesale order
print(f"mean {baskets.mean():.1f}, median {np.median(baskets):.1f}, std {baskets.std():.1f}")

# Bayes: 2% of orders are fraud; the filter catches 95% of fraud and wrongly flags 3% of honest ones
p_fraud, p_flag_fraud, p_flag_honest = 0.02, 0.95, 0.03
p_flag = p_fraud * p_flag_fraud + (1 - p_fraud) * p_flag_honest
print(f"P(flag) = {p_flag:.4f}")
print(f"P(fraud | flag) = {p_fraud * p_flag_fraud / p_flag:.2f}")

# Spread of an average shrinks with sample size
rng = np.random.default_rng(1)
for n in (10, 100, 1000):
    means = [rng.exponential(20, n).mean() for _ in range(2000)]
    print(f"n={n}: std of the sample mean {np.std(means):.2f}")
```

```text
mean 62.4, median 14.5, std 127.6
P(flag) = 0.0484
P(fraud | flag) = 0.39
n=10: std of the sample mean 6.34
n=100: std of the sample mean 2.03
n=1000: std of the sample mean 0.64
```

- One wholesale order of 400 raised the mean to 62, the median (the middle of the sorted row) stayed 14.5.
- **Standard deviation** (std) is the typical spread around the mean; here it too is set by the outlier.
- **Bayes' formula.** 2% of orders are fraudulent, a filter catches 95% of them and wrongly flags 3% of honest ones. A flagged order is fraudulent with a probability of only 0.39: there are far more honest ones, and even a small share of false alarms gives many cases.
- The spread of a sample mean falls as the square root of the sample size: 10 times more data is about 3 times more precise. So quality on 100 examples and on 10,000 are numbers of different reliability.

## When to use what

| Need | Take | Not |
|---|---|---|
| a typical value with outliers | the median | the mean |
| a total effect (revenue) | the mean | the median |
| scores for all objects | a matrix product | a Python loop |
| the minimum of a simple quadratic task | an exact formula | descent |
| the minimum of a large model | gradient descent | an exact formula — none exists or it is costly |

## Try it yourself

<details>
<summary>Take a rate of <code>0.001</code> in the descent.</summary>

In 30 steps `m` does not reach 14: descent is too slow but stable.

</details>

<details>
<summary>Replace the share of fraud with 20%.</summary>

`P(fraud | flag)` becomes about 0.89: the same check means something quite different at another base rate.

</details>

<details>
<summary>Remove the order of 400.</summary>

Mean and median nearly coincide and the standard deviation drops to a few euros.

</details>

## Beginner mistakes

- ❌ Treating "the test is positive" as "the event happened".
- ❌ Describing skewed data with the mean.
- ❌ Increasing the step when training diverges.
- ❌ Mixing up matrix shapes: `X @ w` requires `X` to have as many columns as `w` has numbers.

## Summary

- Data is a matrix, a linear score a product.
- Descent goes against the gradient; the step decides whether it converges.
- The median is robust to outliers.
- Rare events make most alarms false.

**Next:** real data is full of gaps and strange values — [module 03](../03-data-preparation/overview.en.md). Distances and likelihood are in [advanced theory](advanced.en.md).

## Related materials

- [Algorithms](../../../algorithms/overview.en.md)

## Sources

- [NumPy: matmul](https://numpy.org/doc/stable/reference/generated/numpy.matmul.html)
- [Google ML Crash Course: Gradient descent](https://developers.google.com/machine-learning/crash-course/linear-regression/gradient-descent)
- [NumPy: Statistics](https://numpy.org/doc/stable/reference/routines.statistics.html)
