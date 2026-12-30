---
title: "Trees and ensembles"
lang: en
track: machine-learning
kind: module
doc: overview
slug: 06-trees-and-ensembles
part: 2
levels: [1, 2, 3, 4]
tags: [machine-learning, decision-tree, random-forest, gradient-boosting, feature-importance]
versions: "Python 3.13; scikit-learn 1.10"
status: draft
updated: 2026-12-30
---

# Trees and ensembles

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A decision tree is a chain of questions "above or below a threshold". One tree is understandable but unstable; ensembles of hundreds of trees — random forest and gradient boosting — are usually the best choice for tabular data.

## Key ideas

- A tree finds thresholds and interactions itself.
- Without a depth limit it memorises the sample.
- A forest averages independent trees and reduces variance.
- Boosting adds trees that correct the errors of previous ones.
- Feature importance is measured by permutation.

## Minimal example

```python
from sklearn.ensemble import HistGradientBoostingClassifier
model = HistGradientBoostingClassifier().fit(X_train, y_train)
```

## When you need it

- ✅ Tabular data with thresholds and interactions.
- ❌ Pictures, sound, free text; extrapolating a trend.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a decision tree, overfitting, forest and boosting, feature importance |
| [2. Advanced](advanced.en.md) | ensemble settings, categories and gaps, explaining predictions |
| [3. Expert](expert.en.md) | how splits are built, external libraries, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn machine-learning 06-trees-and-ensembles level 5` |
| 6. Tests | not generated yet — `/learn machine-learning 06-trees-and-ensembles level 6` |

## Related materials

- Before: [05 · Model evaluation](../05-model-evaluation/overview.en.md)
- Next: [07 · Unsupervised learning](../07-unsupervised-learning/overview.en.md)
