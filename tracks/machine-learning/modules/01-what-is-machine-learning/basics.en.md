---
title: "What machine learning is: basics"
lang: en
track: machine-learning
kind: module
doc: basics
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# What machine learning is: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** basic [Python](../../../python/overview.en.md) · **Time:** ~2 h

## What this module is about

The Tea Shop wants to know which buyers will return for another order, so as not to send a discount to those who would come anyway. A rule can be written by hand: "will return if the last order was less than a month ago". Or one can take the history of past buyers, where it is already known who returned, and get the rule from it.

By the end you can tell a machine learning problem from a problem for ordinary code, train a first model and honestly judge whether it beats a simple rule.

## The model

An ordinary program receives rules and data and produces answers. Learning turns this around: from data and answers comes a rule.

```mermaid
flowchart LR
  subgraph Code["ordinary program"]
    R["rules"] --> A1["answers"]
    D1["data"] --> A1
  end
  subgraph ML["machine learning"]
    D2["data"] --> M["model"]
    A2["known answers"] --> M
    M --> P["answers for new data"]
  end
```

It resembles how a trainee in the shop learns: nobody hands them a formula, they are shown hundreds of cases and start to notice who usually comes back. The difference is that a model notices only what is in the columns of the table.

## Key concepts

**An object** (or example) is one case a conclusion is made about: a buyer, an order, a letter. In a table it is a row.

**A feature** is a measurable property of an object: the number of orders, days since the last one, the average basket. These are columns. All features of an object are written as a set of numbers, and the whole table is usually called `X`.

**The target** is what has to be predicted: whether the buyer returned. It is called `y`. Answers come from the past: to know who returned you have to wait.

**A model** is a function that gives a prediction from features. Inside it has numbers called **parameters** or weights.

**Training** is picking the parameters so that predictions on the examples are as close as possible to the known answers. In scikit-learn it is the `fit` method.

**Prediction** is applying a trained model to a new object: `predict` returns an answer, `predict_proba` the probabilities of the options.

**Training and test sets** are two disjoint parts of the data. The model learns on the first and is checked on the second. Checking on the same examples is like giving an exam with problems whose answers were worked through.

**A baseline** is the simplest way to answer: always name the most frequent option or apply one obvious rule. Without it "76% correct" means nothing.

## The first model

The teaching shop has no real data, so it is created by a program: 2000 buyers with random features, and the probability of returning depends on them by a hidden formula with a share of chance. The model does not see the formula.

```python
import numpy as np
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import train_test_split

# Synthetic customers of a tea shop: orders, days since last order, average basket
rng = np.random.default_rng(42)
n = 2000
orders = rng.poisson(3, n) + 1
days = rng.integers(1, 200, n)
basket = rng.normal(20, 6, n).clip(3)
# Hidden "truth" the model does not see: more orders and a recent visit raise the chance to return
logit = 0.6 * orders - 0.03 * days + 0.02 * basket - 0.2
returned = (rng.random(n) < 1 / (1 + np.exp(-logit))).astype(int)

X = np.column_stack([orders, days, basket])
X_train, X_test, y_train, y_test = train_test_split(X, returned, test_size=0.25, random_state=0)

baseline = max(y_test.mean(), 1 - y_test.mean())
rule = ((X_test[:, 1] < 30) == y_test).mean()
model = LogisticRegression().fit(X_train, y_train)

print(f"share of returned: {returned.mean():.2f}")
print(f"always the most frequent answer: {baseline:.2f}")
print(f"hand rule 'days < 30': {rule:.2f}")
print(f"model on unseen customers: {model.score(X_test, y_test):.2f}")
print("weights (orders, days, basket):", np.round(model.coef_[0], 3))
new = [[1, 150, 20], [8, 10, 20]]
print("probability to return:", np.round(model.predict_proba(new)[:, 1], 2))
```

```text
share of returned: 0.46
always the most frequent answer: 0.57
hand rule 'days < 30': 0.65
model on unseen customers: 0.76
weights (orders, days, basket): [ 0.678 -0.034  0.027]
probability to return: [0.02 1.  ]
```

Reading the output line by line:

- 46% of buyers returned. So answering "will not return" to everyone guesses 57% of the test set while using nothing.
- The rule "was here less than 30 days ago" gives 65%: better, but uses one feature.
- The model scored 76% on buyers it had not seen in training.
- The weights show the direction of influence: more orders make a return likelier (plus), more silent days less likely (minus). The model recovered this from examples.
- For a buyer with one old order the probability is 0.02, for a frequent and recent one almost 1.

76% is neither the ceiling nor a failure: chance was deliberately put into the data, and a perfect prediction does not exist. Real buyers are like that too.

## A model that learned nothing

What if there is no pattern at all? Here the answers are random zeros and ones.

```python
import numpy as np
from sklearn.tree import DecisionTreeClassifier
from sklearn.model_selection import train_test_split

# Labels are pure noise: there is nothing to learn
rng = np.random.default_rng(0)
X = rng.random((500, 5))
y = rng.integers(0, 2, 500)
X_train, X_test, y_train, y_test = train_test_split(X, y, test_size=0.3, random_state=0)

tree = DecisionTreeClassifier(random_state=0).fit(X_train, y_train)
print(f"on training data: {tree.score(X_train, y_train):.2f}")
print(f"on new data: {tree.score(X_test, y_test):.2f}")
```

```text
on training data: 1.00
on new data: 0.43
```

A decision tree (a set of nested conditions, [module 06](../06-trees-and-ensembles/overview.en.md)) memorised all training examples and answered them without a mistake. On new data it guesses worse than a coin. This is **overfitting**: the model memorised accidental details of the examples instead of a general rule. Hence the main rule of the track — quality on training data says nothing about quality on new data.

## What kinds of tasks exist

| Task | What is predicted | Example in the shop |
|---|---|---|
| classification | an option from a list | will return or not |
| regression | a number | the sum of the next order |
| clustering | groups without given answers | buyer segments |
| ranking | an order | which teas to show first |
| anomaly detection | unusual objects | a suspicious order |

The first two are **supervised** learning: there are right answers. Clustering is **unsupervised**: there are none, structure is looked for in the data itself.

## When to use it

| Situation | What to take |
|---|---|
| the rule is known and fits in a few conditions | ordinary code |
| a "how many and where" summary of existing data is needed | [SQL](../../../sql/overview.en.md) and reports |
| there is a pattern too complex for hand rules, and there are examples | machine learning |
| a task about general text or pictures | a ready large model ([LLM](../../../llm/overview.en.md)) |
| a mistake is unacceptable and the decision must be explained by articles of law | rules and a human |
| there are a few dozen examples | rules; a model has nothing to learn from |

Before training anything it helps to answer three questions: what action follows the prediction; where the answers for training come from; whether the features will be known at the moment of prediction.

## Try it yourself

<details>
<summary>Replace <code>0.6 * orders</code> with <code>0 * orders</code> in the first example.</summary>

The number of orders stops affecting returning and its weight becomes close to zero: a model does not find what is not in the data.

</details>

<details>
<summary>Train the model on 40 buyers instead of 2000.</summary>

Weights and accuracy change noticeably from run to run with different `random_state`: few examples give an unstable result.

</details>

<details>
<summary>Remove the <code>days</code> column from <code>X</code>.</summary>

Accuracy drops: one of the most informative features is gone. An algorithm cannot make up for missing information.

</details>

## Beginner mistakes

- ❌ Judging a model on the data it learned from.
- ❌ Not comparing with a baseline.
- ❌ Adding to the features something that becomes known only after the event (for example the sum of the second order when predicting a return).
- ❌ Expecting the model to explain the cause: it finds associations, not causes.

## Summary

- A model gets a rule from answered examples.
- Features are the input, the target is what is predicted.
- Check only on new data and against a baseline.
- Perfect quality on training is a reason for suspicion.

**Next:** what "weight", "probability" and "picking numbers" mean — [module 02](../02-math-minimum/overview.en.md). Framing a task and the project cycle are in [advanced theory](advanced.en.md).

## Related materials

- [Algorithms](../../../algorithms/overview.en.md)

## Sources

- [scikit-learn: Getting Started](https://scikit-learn.org/stable/getting_started.html)
- [Google ML Crash Course: Framing](https://developers.google.com/machine-learning/intro-to-ml)
- [scikit-learn: LogisticRegression](https://scikit-learn.org/stable/modules/generated/sklearn.linear_model.LogisticRegression.html)
