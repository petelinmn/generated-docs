---
title: "Features and pipelines"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 08-feature-engineering-and-pipelines
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, feature-engineering, pipeline, hyperparameter-tuning]
versions: "Python 3.13; scikit-learn 1.10; pandas 3.1"
status: draft
updated: 2026-12-30
---

# Features and pipelines

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A model sees only what is in the columns. Feature engineering turns knowledge about the task into new columns, and a pipeline guarantees they are computed the same way in training and in use.

## Key ideas

- A good feature is often more important than the algorithm.
- A pipeline is one model with all the preparation.
- Settings are tuned by cross-validation on the training part.
- A feature must be available at the moment of prediction.

## Minimal example

```python
GridSearchCV(pipeline, {"model__alpha": [0.1, 1, 10]}, cv=5)
```

## When you need it

- ✅ Tabular tasks, especially with dates, sums and history.
- ❌ Hundreds of features without a hypothesis and a check.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | building features, Pipeline and ColumnTransformer, tuning settings |
| [2. Advanced](advanced.en.md) | your own transformers, feature selection, randomized search |
| [3. Expert](expert.en.md) | leakage in aggregates, pipeline internals, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 08-feature-engineering-and-pipelines level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 08-feature-engineering-and-pipelines level 6` |

## Related materials

- Before: [03 · Data preparation](../03-data-preparation/overview.en.md), [05 · Model evaluation](../05-model-evaluation/overview.en.md)
- Next: [09 · Neural networks](../09-neural-networks/overview.en.md)
