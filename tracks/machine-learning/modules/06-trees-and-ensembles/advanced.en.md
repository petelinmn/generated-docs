---
title: "Trees and ensembles: advanced"
lang: en
track: machine-learning
kind: module
doc: advanced
slug: 06-trees-and-ensembles
part: 2
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Trees and ensembles: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Settings

| Parameter | Tree and forest | Boosting |
|---|---|---|
| depth | `max_depth` | `max_depth`, `max_leaf_nodes` |
| leaf size | `min_samples_leaf` | `min_samples_leaf` |
| number of trees | `n_estimators` | `max_iter` |
| rate | — | `learning_rate` |
| share of features | `max_features` | `max_features` |

## Early stopping

Boosting watches a held-out part and stops adding trees when there is no improvement (`early_stopping`; in `HistGradientBoosting` it turns on by default above 10,000 rows).

## Gaps and categories

`HistGradientBoosting` accepts `NaN` without filling, and categories via `categorical_features`.

## Monotonicity

`monotonic_cst` requires the prediction not to decrease (or increase) along a feature: useful when it follows from meaning.

## Explanations

`PartialDependenceDisplay` shows the average influence of a feature; SHAP (a separate library) splits a particular prediction over features.

## Best practices

- Start with default boosting and a forest.
- Tune `learning_rate` together with the number of trees.

## Common mistakes

- ❌ Tuning dozens of settings on a small sample.
- ❌ Taking partial dependence for a causal effect.

## Related materials

- [Features and pipelines](../08-feature-engineering-and-pipelines/overview.en.md)

## Sources

- [scikit-learn: HistGradientBoostingClassifier](https://scikit-learn.org/stable/modules/generated/sklearn.ensemble.HistGradientBoostingClassifier.html)
- [scikit-learn: Partial dependence](https://scikit-learn.org/stable/modules/partial_dependence.html)
