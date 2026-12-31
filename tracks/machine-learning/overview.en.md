---
title: "Machine learning fundamentals"
lang: en
track: machine-learning
kind: track
doc: overview
slug: machine-learning
tags: [machine-learning, statistics, neural-networks, model-evaluation]
versions: "Python 3.13; scikit-learn 1.10"
default_level: 4
status: draft
updated: 2026-12-30
---

# Machine learning fundamentals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Machine learning fits a rule from examples instead of writing it by hand. The track explains what that work consists of: data, features, training, honest quality evaluation and operation. It is the foundation for the [LLM](../llm/overview.en.md) track, where models are used ready-made.

Examples are checked on Python 3.13, NumPy 2.6, pandas 3.1 and scikit-learn 1.10.

## How to read the track

Modules are read in order. The running example is the buyers of the Tea Shop; there is no real data, so the examples generate it with a fixed seed. `pip install numpy pandas scikit-learn` is enough to run them. Unfamiliar concepts are explained in the [glossary](glossary.en.md).

## Environment

| What | Tool |
|---|---|
| Language and runtime | Python and Jupyter |
| Tools | NumPy, pandas, scikit-learn; PyTorch in the neural network modules |
| Tests | pytest (from level 6) |
| Module code | levels 1–4 without `code/`; examples inside the documents |

## Roadmap

The default detail level of modules is **4** (theory and self-check, no `code/`), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · What machine learning is](modules/01-what-is-machine-learning/overview.en.md) — tasks, data, supervised and unsupervised learning, when ML is not needed
- [02 · The math minimum](modules/02-math-minimum/overview.en.md) — vectors, derivatives, probability, descriptive statistics
- [03 · Data preparation](modules/03-data-preparation/overview.en.md) — missing values, outliers, encoding, scaling, splitting
- [04 · Linear models](modules/04-linear-models/overview.en.md) — linear and logistic regression, gradient descent
- [05 · Model evaluation](modules/05-model-evaluation/overview.en.md) — metrics, cross-validation, overfitting, data leakage

### Part 2. Advanced topics

- [06 · Trees and ensembles](modules/06-trees-and-ensembles/overview.en.md) — decision trees, random forest, gradient boosting
- [07 · Unsupervised learning](modules/07-unsupervised-learning/overview.en.md) — clustering, dimensionality reduction, anomalies
- [08 · Features and pipelines](modules/08-feature-engineering-and-pipelines/overview.en.md) — feature construction and selection, `Pipeline`, hyperparameter search
- [09 · Neural networks](modules/09-neural-networks/overview.en.md) — layers, backpropagation, optimizers, regularization

### Part 3. Expert topics

- [10 · Convolutions and sequences](modules/10-convolutions-and-sequences/overview.en.md) — CNNs, recurrent networks, attention and transformers
- [11 · Recommendations and time series](modules/11-recommendations-and-time-series/overview.en.md) — collaborative filtering, forecasting
- [12 · ML in production](modules/12-ml-in-production/overview.en.md) — data and model versions, deployment, drift, monitoring

## Related tracks

- [LLM](../llm/overview.en.md) — large language models
- [Python](../python/overview.en.md) — the language of the examples
- [Algorithms](../algorithms/overview.en.md) — complexity and data structures
- [NumPy](../numpy/overview.en.md)

## Sources

- [scikit-learn User Guide](https://scikit-learn.org/stable/user_guide.html)
- [Google Machine Learning Crash Course](https://developers.google.com/machine-learning/crash-course)
- [PyTorch tutorials](https://docs.pytorch.org/tutorials/)
