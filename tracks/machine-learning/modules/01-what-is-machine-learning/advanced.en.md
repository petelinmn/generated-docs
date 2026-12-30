---
title: "What machine learning is: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 01-what-is-machine-learning
part: 1
tags: [machine-learning, supervised-learning, baseline, generalization]
versions: "Python 3.13; scikit-learn 1.10; NumPy 2.6"
status: draft
updated: 2026-12-30
---

# What machine learning is: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Framing the problem

"Predict churn" is incomplete. You need to define:

| Question | Example answer |
|---|---|
| what is an object | a buyer on the day of the first purchase of a month |
| what is a positive answer | an order in the next 60 days |
| when is the prediction made | on the 1st |
| what is done with it | a coupon goes to those with a low probability |
| what mistakes cost | an extra coupon €2, a lost buyer €15 |

Features, metric and decision threshold depend on this.

## Features must come from the past

Everything in `X` must be known at the moment of prediction. A violation is called **data leakage**: excellent quality on the test, poor in use. Details in [module 05](../05-model-evaluation/overview.en.md).

## Splitting by time

If the model will predict the future, the test must be a later period, not random rows: a random split lets it learn from the future.

## Kinds of learning

- supervised — there are answers;
- unsupervised — there are none;
- semi-supervised — a small part has answers;
- self-supervised — the answer is taken from the data itself (how language models are trained);
- reinforcement — an agent receives a reward for actions.

## The project cycle

```mermaid
flowchart LR
  A["frame"] --> B["collect data"] --> C["baseline"] --> D["train"] --> E["evaluate"] --> F["deploy"] --> G["monitor"]
  G --> B
```

## Best practices

- A baseline and a simple model first.
- Fix `random_state` and library versions.
- Look at concrete mistakes, not only the number.

## Common mistakes

- ❌ Tuning settings on the test set: it stops being a check.
- ❌ Changing data, features and model at once.
- ❌ Taking a predictive association for a cause: coupons given to regulars do not "make" them regulars.

## Related materials

- [Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)

## Sources

- [Google: Rules of Machine Learning](https://developers.google.com/machine-learning/guides/rules-of-ml)
- [scikit-learn: Common pitfalls](https://scikit-learn.org/stable/common_pitfalls.html)
